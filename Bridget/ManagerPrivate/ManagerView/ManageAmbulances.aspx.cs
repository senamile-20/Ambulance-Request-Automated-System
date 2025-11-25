using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.ManagerView
{
    public partial class ManageAmbulances : System.Web.UI.Page
    {
        string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                LoadAmbulanceStats();
                UpdateAmbulanceCounts();
            }
        }

        private void BindGrid(string typeFilter = "", string statusFilter = "")
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Ambulance WHERE 1=1";

                if (!string.IsNullOrEmpty(typeFilter))
                    query += " AND ambulanceType LIKE @type";
                if (!string.IsNullOrEmpty(statusFilter))
                    query += " AND ambulanceStatus LIKE @status";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(typeFilter))
                        cmd.Parameters.AddWithValue("@type", "%" + typeFilter + "%");
                    if (!string.IsNullOrEmpty(statusFilter))
                        cmd.Parameters.AddWithValue("@status", "%" + statusFilter + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvAmbulance.DataSource = dt;
                    gvAmbulance.DataBind();
                }
            }
        }

        protected void btnSearchAmbulance_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearchType.Text.Trim(), txtSearchStatus.Text.Trim());
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchType.Text = "";
            txtSearchStatus.Text = "";
            BindGrid();
        }

        private void UpdateAmbulanceCounts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                lblAvailableCount.Text = GetAmbulanceCount(conn, "available").ToString();
                lblAssignedCount.Text = GetAmbulanceCount(conn, "on-duty").ToString();
                lblUnavailableCount.Text = GetAmbulanceCount(conn, "Unassigned").ToString();
                lblUnassignedCount.Text = GetAmbulanceCount(conn, "maintenance").ToString();
            }
        }

        private int GetAmbulanceCount(SqlConnection conn, string status)
        {
            string query = "SELECT COUNT(*) FROM Ambulance WHERE ambulanceStatus=@status";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@status", status);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        protected void btnAddAmbulance_Click(object sender, EventArgs e)
        {
            string type = ddlAmbulanceType.SelectedValue;
            string status = ddlAmbulanceStatus.SelectedValue;
            string ambID = "";
            using (SqlConnection conn = new SqlConnection(connectionString))

            {
                conn.Open();
                ambID = GenerateNewAmbulanceID(conn);
                conn.Close();

            }
            

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(status))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select both type and status.');", true);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Ambulance (ambulanceID, ambulanceType, ambulanceStatus) VALUES (@ambID, @type, @status)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@ambID", ambID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            BindGrid();
            UpdateAmbulanceCounts();
            ddlAmbulanceType.SelectedIndex = 0;
            ddlAmbulanceStatus.SelectedIndex = 0;
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Ambulance added successfully!');", true);
        }

        private string GenerateNewAmbulanceID(SqlConnection con)
        {
            string lastID = GetLastAmbulance( con);
            int nextNum = int.Parse(lastID.Substring(3)) + 1;
            return "AMB" + nextNum.ToString("D3");
        }

        private string GetLastAmbulance(SqlConnection con)
        {
            string query = @"SELECT TOP 1 ambulanceID 
                     FROM dbo.Ambulance
                     ORDER BY CAST(SUBSTRING(ambulanceID, 4, LEN(ambulanceID)) AS INT) DESC"
            ;

            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "AMB000"; // No payments yet

            return result.ToString();
        }


        private void LoadAmbulanceStats()
        {
            string query = @"
        SELECT 
            COUNT(*) AS Total,
            SUM(CASE WHEN ambulanceType='ALS' THEN 1 END) AS ALS_Total,
            SUM(CASE WHEN ambulanceType='ILS' THEN 1 END) AS ILS_Total,
            SUM(CASE WHEN ambulanceType='BLS' THEN 1 END) AS BLS_Total,

            SUM(CASE WHEN ambulanceType='ALS' AND ambulanceStatus='available' THEN 1 END) AS ALS_Available,
            SUM(CASE WHEN ambulanceType='ILS' AND ambulanceStatus='available' THEN 1 END) AS ILS_Available,
            SUM(CASE WHEN ambulanceType='BLS' AND ambulanceStatus='available' THEN 1 END) AS BLS_Available,

            SUM(CASE WHEN ambulanceType='ALS' AND ambulanceStatus='on-duty' THEN 1 END) AS ALS_OnDuty,
            SUM(CASE WHEN ambulanceType='ILS' AND ambulanceStatus='on-duty' THEN 1 END) AS ILS_OnDuty,
            SUM(CASE WHEN ambulanceType='BLS' AND ambulanceStatus='on-duty' THEN 1 END) AS BLS_OnDuty
        FROM Ambulance;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblTotalAmb.Text = $"Total Ambulances: {dr["Total"]}";
                    lblALS_Total.Text = dr["ALS_Total"].ToString();
                    lblILS_Total.Text = dr["ILS_Total"].ToString();
                    lblBLS_Total.Text = dr["BLS_Total"].ToString();

                    lblALS_Available.Text = dr["ALS_Available"].ToString();
                    lblILS_Available.Text = dr["ILS_Available"].ToString();
                    lblBLS_Available.Text = dr["BLS_Available"].ToString();

                    lblALS_OnDuty.Text = dr["ALS_OnDuty"].ToString();
                    lblILS_OnDuty.Text = dr["ILS_OnDuty"].ToString();
                    lblBLS_OnDuty.Text = dr["BLS_OnDuty"].ToString();
                }
            }
        }

        protected void gvAmbulance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Add double-click to show details
                string ambulanceID = e.Row.Cells[0].Text;
                string ambulanceType = e.Row.Cells[1].Text;
                string ambulanceStatus = e.Row.Cells[2].Text;

                e.Row.Attributes["ondblclick"] =
                    $"showDetails('{ambulanceID}', '{ambulanceType}', '{ambulanceStatus}');";
                e.Row.Style["cursor"] = "pointer";
            }
        }

        protected void gvAmbulance_SelectedIndexChanged(object sender, EventArgs e)
        {
            // fetch selected ambulance details from DB (always get fresh)
            
            
        }



        protected void gvAmbulance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ShowDetails")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvAmbulance.Rows[index];

                // Correct cell indices: ID=1, Type=2, Status=3? Check your GridView columns.
                hfAmbID.Value = row.Cells[1].Text;
                txtAmbID.Text = row.Cells[1].Text;
                txtAmbType.Text = row.Cells[2].Text;

                ListItem item = ddlAmbStatus.Items.FindByText(row.Cells[3].Text);
                if (item != null)
                    ddlAmbStatus.SelectedValue = row.Cells[3].Text;

                // Enable/disable buttons
                bool canEdit = row.Cells[3].Text == "Unassigned" || row.Cells[3].Text == "maintenance";
                bool canDelete = row.Cells[3].Text != "on-duty";

                ddlAmbStatus.Enabled = canEdit;
                btnEditToggle.Enabled = canEdit;
                btnDeleteAmb.Enabled = canDelete;

                collapseCard.Visible = true; // show collapsible card
            }
            }

        /* Don't work anymore
        protected void btnEditAmb_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Ambulance SET ambulanceStatus=@status WHERE ambulanceID=@id", conn);

                cmd.Parameters.AddWithValue("@id", hfAmbulanceID.Value);
                cmd.Parameters.AddWithValue("@status", ddlDetailStatus.SelectedValue);
                cmd.ExecuteNonQuery();
            }

            gvAmbulance.DataBind();
            LoadAmbulanceStats();
            detailsPanel.Visible = false;
            ShowAlert("Ambulance updated successfully.");
        }
        */
        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Ambulance SET ambulanceStatus=@status WHERE ambulanceID=@id", conn);

                cmd.Parameters.AddWithValue("@id", hfAmbID.Value);
                cmd.Parameters.AddWithValue("@status", ddlAmbStatus.SelectedValue);
                cmd.ExecuteNonQuery();
            }

            BindGrid(); // Use BindGrid() instead of DataBind()
            LoadAmbulanceStats();
            UpdateAmbulanceCounts();
            collapseCard.Style["display"] = "none";
            ShowAlert("Ambulance updated successfully.");
        }

        protected void btnEditToggle_Click(object sender, EventArgs e)
        {
            // Switch to edit mode
            lblAmbStatus.Style["display"] = "none";
            ddlAmbStatus.Style["display"] = "block";
            btnEditToggle.Style["display"] = "none";
            btnSaveChanges.Style["display"] = "inline-block";
            btnCancelEdit.Style["display"] = "inline-block";
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            // Switch back to view mode
            lblAmbStatus.Style["display"] = "block";
            ddlAmbStatus.Style["display"] = "none";
            btnEditToggle.Style["display"] = "inline-block";
            btnSaveChanges.Style["display"] = "none";
            btnCancelEdit.Style["display"] = "none";
        }

        // Don't work anymore
        protected void btnDeleteAmb_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Check the status of the selected ambulance
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT ambulanceStatus FROM Ambulance WHERE ambulanceID = @id", conn);
                checkCmd.Parameters.AddWithValue("@id", hfAmbID.Value);

                string status = (checkCmd.ExecuteScalar() ?? "").ToString();

                // 2. Prevent deletion for Available or Onduty
                if (status.Equals("available", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("on-duty", StringComparison.OrdinalIgnoreCase))
                {
                    ShowAlert("This ambulance cannot be deleted because it is currently " + status + ".");
                    return; // Stop the delete process
                }

                // 3. Proceed with deletion
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Ambulance WHERE ambulanceID=@id", conn);

                cmd.Parameters.AddWithValue("@id", hfAmbID.Value);
                cmd.ExecuteNonQuery();
            }

            gvAmbulance.DataBind();
            LoadAmbulanceStats();
            UpdateAmbulanceCounts();
            collapseCard.Visible = false;
            ShowAlert("Ambulance deleted successfully.");
        }


        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("managerView.aspx");
        }

        private void ShowAlert(string message)
        {
            // simple browser alert
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                $"alert('{message}');", true);
        }
    }
}
