using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Web.Services.Description;

namespace Bridget.Account
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private string selectedServiceID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string paramedicID = Session["ParamedicID"]?.ToString();

                if (!string.IsNullOrEmpty(paramedicID))
                {
                    BindGridView(paramedicID); // Pass paramedicID to the method
                    btnComplete.Enabled = false;
                }
                else
                {
                    Response.Redirect("~/Account/Login.aspx");
                }
            }
        }


        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                selectedServiceID = e.CommandArgument.ToString();
                ViewState["SelectedServiceID"] = selectedServiceID;
                FetchPatientDetails(selectedServiceID);
                CheckExistingData(selectedServiceID);

                // Update the UpdatePanel
                UpdatePanel1.Update();
            }
        }

        private void ShowMessageBox(string message)
        {
            messageText.InnerText = message;   // Set popup text
            messageBox.Style["display"] = "block";  // Show popup
            overlay.Style["display"] = "block";     // Show overlay
        }

        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

        private void CheckExistingData(string serviceID)
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT ep.treatment, es.serviceType, es.EmergencyStatus
            FROM Emergency_paramedic ep 
            INNER JOIN Emergency_Service es ON ep.serviceID = es.serviceID 
            WHERE ep.serviceID = @serviceID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@serviceID", serviceID);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string existingTreatment = reader["treatment"]?.ToString();
                        string existingServiceType = reader["serviceType"]?.ToString();
                        string emergencyStatus = reader["EmergencyStatus"]?.ToString();

                        // Populate fields always
                        txtTreatment.Text = existingTreatment;
                        if (!string.IsNullOrEmpty(existingServiceType))
                            ddlServiceType.SelectedValue = existingServiceType;

                        // Only if emergency is completed, disable button and show message
                        if (emergencyStatus == "Completed")
                        {
                            btnComplete.Enabled = false;

                            // Show message only if treatment and service type are not empty
                            if (!string.IsNullOrEmpty(existingTreatment) &&
                                !string.IsNullOrEmpty(existingServiceType) &&
                                existingServiceType != "Select Service Type")
                            {
                                ShowMessageBox("This emergency has already been completed. Treatment and service type cannot be modified.");
                            }
                        }
                        else
                        {
                            btnComplete.Enabled = true; // Allow completion if not done yet
                        }
                    }
                }
            }
        }



        private void BindGridView(string paramedicID) // Accept paramedicID as parameter
        {
            if (!string.IsNullOrEmpty(paramedicID))
            {
                GridView1.DataSource = GetAssignedEmergencies(paramedicID);
                GridView1.DataBind();
            }
        }


        private DataTable GetAssignedEmergencies(string paramedicID)
        {
            DataTable dt = new DataTable();
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT e.serviceID, e.serviceType, e.emergencyType, e.ambulanceID, e.date, e.EmergencyStatus, ep.paramedicID, ep.treatment
                FROM Emergency_Service e
                INNER JOIN Emergency_paramedic ep ON e.serviceID = ep.serviceID
                WHERE ep.paramedicID = @paramedicID
                ORDER BY e.date DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@paramedicID", paramedicID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        private void FetchPatientDetails(string serviceID)
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                SELECT p.patientID, p.patientName, p.patientSurname, p.patientPhoneNumber, e.location, e.emergencyType
                FROM Patient p
                INNER JOIN Emergency_Service e ON p.patientID = e.patientID
                INNER JOIN Emergency_paramedic ep ON e.serviceID = ep.serviceID
                WHERE e.serviceID = @serviceID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@serviceID", serviceID);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtPatientName.Text = reader["patientName"].ToString();
                    txtPhoneNumber.Text = reader["patientPhoneNumber"].ToString();
                    txtLocation.Text = reader["location"].ToString();
                    txtEmergencyType.Text = reader["emergencyType"].ToString();
                }
                else
                {
                    ClearForm();
                    txtPatientName.Text = "No Emergency";
                }
            }
        }

        protected void btnComplete_Click(object sender, EventArgs e)
        {
            // Get serviceID from ViewState
            string serviceID = ViewState["SelectedServiceID"]?.ToString();

            if (string.IsNullOrEmpty(serviceID))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('Please select an emergency first by double-clicking a row.');", true);
                return;
            }

            // Double-check if data already exists (in case of concurrent updates)
            if (IsEmergencyCompleted(serviceID))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('This emergency has already been completed and cannot be updated again.');", true);
                btnComplete.Enabled = false;
                return;
            }

            string treatment = txtTreatment.Text.Trim();
            string serviceType = ddlServiceType.SelectedValue;

            if (string.IsNullOrEmpty(treatment) || string.IsNullOrEmpty(serviceType) || serviceType == "Select Service Type")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('Please enter a treatment and select a valid service type.');", true);
                return;
            }

            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Update treatment
                    string query1 = "UPDATE Emergency_paramedic SET treatment = @treatment WHERE serviceID = @ServiceID";
                    SqlCommand cmd1 = new SqlCommand(query1, conn);
                    cmd1.Parameters.AddWithValue("@treatment", treatment);
                    cmd1.Parameters.AddWithValue("@ServiceID", serviceID);
                    int rowsAffected1 = cmd1.ExecuteNonQuery();
                    GridView1.DataBind();
                    // Update service type and ambulance status
                    string query2 = @"
                    UPDATE Emergency_Service 
                    SET serviceType = @ServiceType, 
                        EmergencyStatus = 'Completed' 
                    WHERE serviceID = @ServiceID;

                    UPDATE Ambulance 
                    SET ambulanceStatus = 'available' 
                    WHERE ambulanceID = (
                        SELECT ambulanceID FROM Emergency_Service WHERE serviceID = @ServiceID
                    );";
                    SqlCommand cmd2 = new SqlCommand(query2, conn);
                    cmd2.Parameters.AddWithValue("@ServiceType", serviceType);
                    cmd2.Parameters.AddWithValue("@ServiceID", serviceID);
                    int rowsAffected2 = cmd2.ExecuteNonQuery();

                    if (rowsAffected1 > 0 && rowsAffected2 > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "alert('Service completed successfully!');", true);
                        GridView1.DataBind();

                        // Refresh GridView immediately
                        string paramedicID = Session["ParamedicID"]?.ToString();
                        if (!string.IsNullOrEmpty(paramedicID))
                        {
                            BindGridView(paramedicID); // Now this will work
                        }

                        // Clear all form fields
                        ClearForm();
                        ViewState["SelectedServiceID"] = null;

                        // Disable button until new row is selected
                        btnComplete.Enabled = false;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                            "alert('No records were updated. Please check the service ID.');", true);
                    }
                    GridView1.DataBind();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    $"alert('An error occurred: {ex.Message}');", true);
            }
        }

        private bool IsEmergencyCompleted(string serviceID)
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
        SELECT ep.treatment, es.serviceType, es.EmergencyStatus
        FROM Emergency_paramedic ep 
        INNER JOIN Emergency_Service es ON ep.serviceID = es.serviceID 
        WHERE ep.serviceID = @serviceID 
        AND CAST(ep.treatment AS VARCHAR(MAX)) != ''
        AND es.serviceType IS NOT NULL 
        AND es.serviceType != '' 
        AND es.serviceType != 'Select Service Type'
        AND es.EmergencyStatus = 'Completed'";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@serviceID", serviceID);

                SqlDataReader reader = cmd.ExecuteReader();
                return reader.HasRows; // Returns true if data already exists and is completed
            }
            
        }


        private void ClearForm()
        {
            txtPatientName.Text = "";
            txtPhoneNumber.Text = "";
            txtLocation.Text = "";
            txtEmergencyType.Text = "";
            txtTreatment.Text = "";
            ddlServiceType.SelectedIndex = 0; // Reset to default option
        }
    }
}
