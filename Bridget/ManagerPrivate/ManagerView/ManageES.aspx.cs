using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.ManagerView
{
    public partial class ManageES : System.Web.UI.Page
    {
        string connString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadEmergencyServices();
        }

        private void LoadEmergencyServices(string filterQuery = "")
        {
            string query = "SELECT * FROM Emergency_Service";
            if (!string.IsNullOrEmpty(filterQuery))
                query += " WHERE " + filterQuery;

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridViewES.DataSource = dt;
                    GridViewES.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "⚠️ Error loading data: " + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string conditions = "";

            if (!string.IsNullOrEmpty(ddlSearchStatus.SelectedValue.ToString()))
                conditions += $"EmergencyStatus LIKE '%{ddlSearchStatus.SelectedValue.ToString().Trim()}%'";

            if (!string.IsNullOrEmpty(txtSearchPatientID.Text))
                conditions += (conditions != "" ? " OR " : "") + $"patientID LIKE '%{txtSearchPatientID.Text.Trim()}%'";

            if (!string.IsNullOrEmpty(txtSearchAmbulanceID.Text))
                conditions += (conditions != "" ? " OR " : "") + $"ambulanceID LIKE '%{txtSearchAmbulanceID.Text.Trim()}%'";

            if (!string.IsNullOrEmpty(txtSearchServiceID.Text))
                conditions += (conditions != "" ? " OR " : "") + $"serviceID LIKE '%{txtSearchServiceID.Text.Trim()}%'";

            if (conditions != "")
                LoadEmergencyServices(conditions);
            else
                lblMessage.Text = "ℹ️ Please enter a search term.";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlSearchStatus.Text = "";
            txtSearchPatientID.Text = "";
            txtSearchAmbulanceID.Text = "";
            txtSearchServiceID.Text = "";
            lblMessage.Text = "";
            LoadEmergencyServices();
        }

        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("managerView.aspx");
        }
        protected void GridViewES_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridViewES.PageIndex = e.NewPageIndex;
            LoadEmergencyServices();
        }

       

       

        private void ShowParamedicDetails(string serviceID)
        {
            string query = @"
        SELECT p.*, u.Password as Email 
        FROM Emergency_Paramedic ep 
        INNER JOIN Paramedic p ON ep.paramedicID = p.paramedicID 
        INNER JOIN Users u ON p.paramedicID = u.Username
        WHERE ep.serviceID = @ServiceID";

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ServiceID", serviceID);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Populate the labels with paramedic data
                        lblParamedicName.Text = reader["paramedicName"] + " " + reader["paramedicSurname"];
                        //lblParamedicID.Text = reader["paramedicID"].ToString();
                        lblContactNumber.Text = reader["paramedicPhoneNumber"].ToString();
                        lblEmail.Text = reader["Email"].ToString();
                        lblEmployeeID.Text = reader["paramedicID"].ToString();
                        lblQualification.Text = reader["qualification"].ToString();
                        //lblExperience.Text = reader["yearsOfExperience"].ToString();
                        //lblCurrentStatus.Text = "On Duty";

                        pnlParamedicDetails.Visible = true;
                        lblMessage.Text = "";
                    }
                    else
                    {
                        lblMessage.Text = "⚠️ No paramedic assigned to this emergency service.";
                        pnlParamedicDetails.Visible = false;
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "⚠️ Error loading paramedic details: " + ex.Message;
                pnlParamedicDetails.Visible = false;
            }
        }

        protected void btnClosePanel_Click(object sender, EventArgs e)
        {
            pnlParamedicDetails.Visible = false;
        }

        protected void GridViewES_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (GridViewES.SelectedIndex >= 0)
            {
                string serviceID = GridViewES.SelectedDataKey.Value.ToString();
                ShowParamedicDetails(serviceID);

                // Clear the selection
                GridViewES.SelectedIndex = -1;
            }
        }
    }
}
