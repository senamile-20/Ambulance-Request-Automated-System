using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.ManagerView
{
    public partial class ManageParamedics : System.Web.UI.Page
    {
        string connStr = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadParamedics();
                // Set today's date by default for the calendar section
                SetTodayDate();
                UpdateDateDisplay();
                UpdateAssignmentCount();
            }
        }

        private void LoadParamedics(string nameFilter = "", string statusFilter = "")
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Paramedic WHERE 1=1";
                if (!string.IsNullOrEmpty(nameFilter))
                    query += " AND (paramedicName LIKE @name OR paramedicSurname LIKE @name)";
                if (!string.IsNullOrEmpty(statusFilter))
                    query += " AND dutyStatus = @status";

                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrEmpty(nameFilter))
                    cmd.Parameters.AddWithValue("@name", "%" + nameFilter + "%");
                if (!string.IsNullOrEmpty(statusFilter))
                    cmd.Parameters.AddWithValue("@status", statusFilter);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvParamedics.DataSource = dt;
                gvParamedics.DataBind();
            }

            UpdateCounts();
        }

        private string GetLastParamedicID(SqlConnection con)
        {
            string query = @"SELECT TOP 1 paramedicID 
                     FROM dbo.Paramedic
                     ORDER BY CAST(SUBSTRING(paramedicID, 3, LEN(paramedicID)) AS INT) DESC"
            ;

            SqlCommand cmd = new SqlCommand(query, con);
           
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "P000"; // No payments yet

            return result.ToString();
        }
        private string GenerateNewParamedicID(SqlConnection con)
        {
            string lastID = GetLastParamedicID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "P" + nextNum.ToString("D3");
        }
        private void UpdateCounts()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                SqlCommand cmdALS = new SqlCommand("SELECT COUNT(*) FROM Paramedic WHERE qualification='ALS' AND dutyStatus='on-duty'", con);
                SqlCommand cmdILS = new SqlCommand("SELECT COUNT(*) FROM Paramedic WHERE qualification='ILS' AND dutyStatus='on-duty'", con);
                SqlCommand cmdBLS = new SqlCommand("SELECT COUNT(*) FROM Paramedic WHERE qualification='BLS' AND dutyStatus='on-duty'", con);

                lblALSCount.Text = cmdALS.ExecuteScalar().ToString() + " Working Today";
                lblILSCount.Text = cmdILS.ExecuteScalar().ToString() + " Working Today";
                lblBLSCount.Text = cmdBLS.ExecuteScalar().ToString() + " Working Today";
            }
        }

        protected void btnSearchParamedic_Click(object sender, EventArgs e)
        {
            LoadParamedics(txtSearchParamedic.Text.Trim(), ddlStatusFilter.SelectedValue);
        }

        protected void btnAddParamedic_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()) || string.IsNullOrEmpty(txtSurname.Text.Trim()) || string.IsNullOrEmpty(ddlQualification.SelectedValue))
                return;
            string paramedicID = "";
            using (SqlConnection conn = new SqlConnection(connStr))

            {
                conn.Open();
                paramedicID = GenerateNewParamedicID(conn);
                conn.Close();


            }
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string insert = "INSERT INTO Paramedic (paramedicID, paramedicName, paramedicSurname, qualification, dutyStatus, paramedicPhoneNumber) " +
                                "VALUES (@paramedicID, @name, @surname, @qualification, @dutyStatus, @phone)";
                SqlCommand cmd = new SqlCommand(insert, con);
                cmd.Parameters.AddWithValue("@paramedicID", paramedicID);
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@surname", txtSurname.Text.Trim());
                cmd.Parameters.AddWithValue("@qualification", ddlQualification.SelectedValue);
                cmd.Parameters.AddWithValue("@dutyStatus", "off-duty");
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
                Response.Redirect($"~/Account/Register.aspx?origin=Paramedic&paramedicID={paramedicID}");
            }

            ClearForm();
            LoadParamedics();
        }

        /* protected void gvParamedics_RowDeleting(object sender, GridViewDeleteEventArgs e)
         {
            string paramedicID = gvParamedics.DataKeys[e.RowIndex].Value.ToString();
             using (SqlConnection con = new SqlConnection(connStr))
             {
                 SqlCommand cmd = new SqlCommand("DELETE FROM Paramedic WHERE paramedicID=@id", con);
                 cmd.Parameters.AddWithValue("@id", paramedicID);
                 con.Open();
                 cmd.ExecuteNonQuery();
             }

             LoadParamedics();
             ClientScript.RegisterStartupScript(
             this.GetType(),
             "deleted",
             "alert('Paramedic deleted successfully.');",
             true);
         }*/

        protected void gvParamedics_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string paramedicID = gvParamedics.DataKeys[e.RowIndex].Value.ToString();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // 1. Check duty status from the database
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT dutyStatus FROM Paramedic WHERE paramedicID=@id", con);
                checkCmd.Parameters.AddWithValue("@id", paramedicID);

                string dutyStatus = checkCmd.ExecuteScalar()?.ToString();

                if (dutyStatus == "on-duty")
                {
                    // Cannot delete if On Duty
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "cannotDelete",
                        "alert('You cannot delete a paramedic that is On Duty.');",
                        true);
                    return; // Exit the method
                }

                // 2. Delete the paramedic
                SqlCommand deleteCmd = new SqlCommand(
                    "DELETE FROM Paramedic WHERE paramedicID=@id", con);
                deleteCmd.Parameters.AddWithValue("@id", paramedicID);
                deleteCmd.ExecuteNonQuery();

                SqlCommand deleteCmd2 = new SqlCommand(
                    "DELETE FROM Users WHERE Username=@id", con);
                deleteCmd2.Parameters.AddWithValue("@id", paramedicID);
                deleteCmd2.ExecuteNonQuery();
            }

            // 3. Reload GridView
            LoadParamedics();

            // 4. Show success alert
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "deleted",
                "alert('Paramedic deleted successfully.');",
                true);
        }



        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("managerView.aspx");
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtSurname.Text = "";
            txtPhone.Text = "";
            ddlQualification.SelectedIndex = 0;
        }

        // Calendar Section Methods
        protected void txtSelectedDate_TextChanged(object sender, EventArgs e)
        {
            UpdateDateDisplay();
            FilterGridViewByDate();
            UpdateAssignmentCount();
        }

        protected void btnToday_Click(object sender, EventArgs e)
        {
            SetTodayDate();
            UpdateDateDisplay();
            FilterGridViewByDate();
            UpdateAssignmentCount();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSelectedDate.Text = string.Empty;
            UpdateDateDisplay();

            // Reset to show all data
            paramedicsDS.SelectCommand = @"SELECT Paramedic.paramedicName, Paramedic.paramedicSurname, 
                                          ambulance_paramedic.ambulanceID, ambulance_paramedic.assigned_date, 
                                          ambulance_paramedic.paramedicID, Paramedic.qualification 
                                          FROM Paramedic 
                                          INNER JOIN ambulance_paramedic ON Paramedic.paramedicID = ambulance_paramedic.paramedicID";
            gvAmbulanceParamedics.DataBind();
            UpdateAssignmentCount();
        }

        protected void gvAmbulanceParamedics_DataBound(object sender, EventArgs e)
        {
            UpdateAssignmentCount();
        }

        private void SetTodayDate()
        {
            txtSelectedDate.Text = DateTime.Today.ToString("yyyy-MM-dd"); // Match SQL format exactly
        }

        private void UpdateDateDisplay()
        {
            if (!string.IsNullOrEmpty(txtSelectedDate.Text))
            {
                // Try to parse and display in friendly format, but keep storage as yyyy-MM-dd
                if (DateTime.TryParse(txtSelectedDate.Text, out DateTime selectedDate))
                {
                    lblCurrentDate.Text = selectedDate.ToString("dddd, MMMM dd, yyyy");
                }
                else
                {
                    lblCurrentDate.Text = txtSelectedDate.Text;
                }
            }
            else
            {
                lblCurrentDate.Text = "No date selected";
            }
        }

        private void UpdateAssignmentCount()
        {
            try
            {
                int rowCount = 0;

                // Safely get row count from GridView
                if (gvAmbulanceParamedics != null && gvAmbulanceParamedics.Rows != null)
                {
                    rowCount = gvAmbulanceParamedics.Rows.Count;
                }

                lblAssignmentCount.Text = $"{rowCount} assignments";

                if (!string.IsNullOrEmpty(txtSelectedDate.Text) && DateTime.TryParse(txtSelectedDate.Text, out DateTime selectedDate))
                {
                    lblAssignmentCount.Text += $" on {selectedDate.ToString("MMM dd, yyyy")}";
                }
            }
            catch (Exception ex)
            {
                // Log error and set safe default
                lblAssignmentCount.Text = "0 assignments";
                System.Diagnostics.Debug.WriteLine($"Error in UpdateAssignmentCount: {ex.Message}");
            }
        }

        protected void ExportButton_Click(object sender, EventArgs e)
        {
            ExportToExcel(gvAmbulanceParamedics, "AmbulanceParamedics.xls");
        }

        private void ExportToExcel(GridView gridView, string filename)
        {
            try
            {
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", $"attachment;filename={filename}");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";

                System.IO.StringWriter sw = new System.IO.StringWriter();
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                gridView.RenderControl(hw);

                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Export error: {ex.Message}");
            }
        }

        
        private void FilterGridViewByDate()
        {
            try
            {
                if (!string.IsNullOrEmpty(txtSelectedDate.Text) && DateTime.TryParse(txtSelectedDate.Text, out DateTime selectedDate))
                {
                    string formattedDate = selectedDate.ToString("yyyy-MM-dd");

                    // Update the SqlDataSource with the filtered query
                    paramedicsDS.SelectCommand = @"SELECT Paramedic.paramedicName, Paramedic.paramedicSurname, 
                                                  ambulance_paramedic.ambulanceID, ambulance_paramedic.assigned_date, 
                                                  ambulance_paramedic.paramedicID, Paramedic.qualification 
                                                  FROM Paramedic 
                                                  INNER JOIN ambulance_paramedic ON Paramedic.paramedicID = ambulance_paramedic.paramedicID
                                                  WHERE ambulance_paramedic.assigned_date = @date";

                    // Clear existing parameters and add the new one
                    if (paramedicsDS.SelectParameters["date"] != null)
                    {
                        paramedicsDS.SelectParameters["date"].DefaultValue = formattedDate;
                    }
                }
                else
                {
                    // Show all data if no valid date is selected
                    paramedicsDS.SelectCommand = @"SELECT Paramedic.paramedicName, Paramedic.paramedicSurname, 
                                                  ambulance_paramedic.ambulanceID, ambulance_paramedic.assigned_date, 
                                                  ambulance_paramedic.paramedicID, Paramedic.qualification 
                                                  FROM Paramedic 
                                                  INNER JOIN ambulance_paramedic ON Paramedic.paramedicID = ambulance_paramedic.paramedicID";
                }

                gvAmbulanceParamedics.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in FilterGridViewByDate: {ex.Message}");
                // Fallback to show all data on error
                paramedicsDS.SelectCommand = @"SELECT Paramedic.paramedicName, Paramedic.paramedicSurname, 
                                              ambulance_paramedic.ambulanceID, ambulance_paramedic.assigned_date, 
                                              ambulance_paramedic.paramedicID, Paramedic.qualification 
                                              FROM Paramedic 
                                              INNER JOIN ambulance_paramedic ON Paramedic.paramedicID = ambulance_paramedic.paramemedicID";
                gvAmbulanceParamedics.DataBind();
            }
        }

        protected void gvParamedics_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}