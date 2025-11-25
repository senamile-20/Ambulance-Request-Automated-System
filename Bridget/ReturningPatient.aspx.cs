using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Bridget.Account;
using System.Drawing;
using Bridget.er24DSTableAdapters;
using System.Web.Services.Description;
using System.Text;

namespace Bridget
{
    public partial class ReturningPatient : System.Web.UI.Page
    {
        private string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        Dictionary<string, string> suburbToRegion = new Dictionary<string, string>()
{
    // City Centre
    {"Pietermaritzburg Central", "City Centre"},
    {"Scottsville", "City Centre"},
    {"Pelham", "City Centre"},
    {"Oribi Heights", "City Centre"},
    {"Short’s Retreat", "City Centre"},
    {"Epworth", "City Centre"},

    // Northdale & Surrounds
    {"Northdale", "Northdale & Surrounds"},
    {"Raisethorpe", "Northdale & Surrounds"},
    {"Newholme", "Northdale & Surrounds"},
    {"Bombay Heights", "Northdale & Surrounds"},
    {"Cinderella Park", "Northdale & Surrounds"},
    {"Orient Heights", "Northdale & Surrounds"},
    {"Woodlands", "Northdale & Surrounds"},
    {"Eastwood", "Northdale & Surrounds"},

    // Town Hill & Surroundings
    {"Town Hill", "Town Hill & Surroundings"},
    {"Montrose", "Town Hill & Surroundings"},
    {"Clarendon", "Town Hill & Surroundings"},
    {"Athlone", "Town Hill & Surroundings"},
    {"Ferncliffe", "Town Hill & Surroundings"},
    {"Upper Ferncliffe", "Town Hill & Surroundings"},
    {"Intaba Ridge", "Town Hill & Surroundings"},
    {"Town Bush Valley", "Town Hill & Surroundings"},

    // Northern Suburbs
    {"Chase Valley", "Northern Suburbs"},
    {"Chase Valley Heights", "Northern Suburbs"},
    {"Chase Valley Downs", "Northern Suburbs"},
    {"Oak Park", "Northern Suburbs"},
    {"Wembley", "Northern Suburbs"},
    {"Northern Park", "Northern Suburbs"},
    {"Lincoln Meade", "Northern Suburbs"},
    {"Kingston Park", "Northern Suburbs"},

    // Western Suburbs
    {"Prestbury", "Western Suburbs"},
    {"Blackridge", "Western Suburbs"},
    {"Boughton", "Western Suburbs"},
    {"Panorama Gardens", "Western Suburbs"},
    {"Bellevue", "Western Suburbs"},
    {"Grange", "Western Suburbs"},
    {"Signal Hill", "Western Suburbs"},

    // Southern Suburbs
    {"Hayfields", "Southern Suburbs"},
    {"Cleland", "Southern Suburbs"},
    {"Bisley", "Southern Suburbs"},
    {"Bisley Heights", "Southern Suburbs"},
    {"Bisley Crest", "Southern Suburbs"},
    {"Masons Mill", "Southern Suburbs"},
    {"Mkondeni", "Southern Suburbs"},

    // Eastern Suburbs
    {"Ashburton", "Eastern Suburbs"},
    {"Lynnfield Park", "Eastern Suburbs"},
    {"Claridge", "Eastern Suburbs"},
    {"Bishopstowe", "Eastern Suburbs"},

    // Edendale & Surroundings
    {"Edendale", "Edendale & Surroundings"},
    {"Imbali", "Edendale & Surroundings"},
    {"Slangspruit", "Edendale & Surroundings"},
    {"Dambuza", "Edendale & Surroundings"},
    {"Plessislaer", "Edendale & Surroundings"},
    {"Samanaville", "Edendale & Surroundings"},

    // Rural & Outlying Areas
    {"Copesville", "Rural & Outlying Areas"},
    {"Sweetwaters", "Rural & Outlying Areas"},
    {"Henley", "Rural & Outlying Areas"},
    {"Ottos Bluff", "Rural & Outlying Areas"},
    {"Albert Falls", "Rural & Outlying Areas"},
    {"Manderston", "Rural & Outlying Areas"},
    {"Ashdown", "Rural & Outlying Areas"},
    {"Wensleydale", "Rural & Outlying Areas"},
    {"Sobantu", "Rural & Outlying Areas"}
};
        Dictionary<string, decimal> regionCost;

        Dictionary<string, int> regionETA = new Dictionary<string, int>()
    {
    {"City Centre", 5},
    {"Northdale & Surrounds", 12},
    {"Town Hill & Surroundings", 10},
    {"Northern Suburbs", 10},
    {"Western Suburbs", 15},
    {"Southern Suburbs", 8},
    {"Eastern Suburbs", 18},
    {"Edendale & Surroundings", 20},
    {"Rural & Outlying Areas", 25},
    {"Unknown", 30}
    };

        private static readonly Dictionary<string, string> medicalAids = new Dictionary<string, string>()
           {
               { "None", null },
               { "Discovery Health", "M001" },
               { "Bonaventure Medical Aid", "M002" },
               { "Medshield", "M003" },
               { "Bestmed", "M004" },
               { "Bonitas", "M005" },
               { "Momentum Health", "M006" },
               { "KeyHealth", "M007" },
               { "CompCare Wellness", "M008" },
               { "Hosmed", "M009" },
               { "Genesis Medical Scheme", "M010" },
               { "Sizwe Hosmed", "M011" },
               { "Medimed Medical Scheme", "M012" },
               { "Health Squared", "M013" },
               { "Profmed", "M014" },
               { "Suremed Health", "M015" }
           };

        // string patientID = "PT113";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string query2 = "SELECT COUNT(*) FROM Ambulance WHERE ambulanceStatus = 'available'"; // Modify as needed

                // Checking if there are any available ambulances
                bool ambulancesAvailable = false;

                InitializeMedicalAidDropdown();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand(query2, conn);
                        int availableCount = (int)cmd.ExecuteScalar(); // Returns the number of available ambulances

                        if (availableCount > 0)
                        {
                            ambulancesAvailable = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exceptions (e.g., log error)
                        Console.WriteLine(ex.Message);
                    }
                }

                // Disable the button and show the message if no ambulances are available
                if (!ambulancesAvailable)
                {
                    // Disable the button
                    btnRequestAmbulance.Enabled = false;
                    btnRequestAmbulance.CssClass += " disabled"; // Optionally, add a "disabled" class for styling

                    // Show the message
                    NoAmbulanceMessage.Visible = true;
                }
                else
                {
                    // Enable the link if ambulances are available
                    btnRequestAmbulance.Enabled = true;
                    btnRequestAmbulance.CssClass = "btn btn-danger btn-lg px-4"; // Reset to the original CSS class
                }
                // Get PatientID from session (set on login)
                string patientId = Session["PatientID"]?.ToString();
                if (!string.IsNullOrEmpty(patientId))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        // Get the patient's email (or other info) from your Users table using patientId
                        string query = "SELECT Password FROM Users WHERE Username = @PatientID"; // Username stores patient ID
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@PatientID", patientId);

                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            emailtxt.Text = result.ToString(); // Assign the actual email to the textbox
                        }
                    }
                }
                else
                {
                    emailtxt.Text = ""; // or handle missing session
                }
                //string query = "SELECT Password FROM Users WHERE Password = @Email";
                // emailtxt.Text = query;


                if (!string.IsNullOrEmpty(patientId))
                {
                    LoadPatientInformation(patientId);
                    LoadPreviousRequests(patientId);
                    LoadPendingPayments(patientId);
                }
                else
                {
                    // Not logged in as patient, redirect to login page
                    Response.Redirect("~/Account/Login.aspx");
                }
            }
        }

        private void InitializeMedicalAidDropdown()
        {
            ddlMedAidProviders.Items.Clear();
            foreach (var medAid in medicalAids.Keys)
            {
                ddlMedAidProviders.Items.Add(medAid);
            }
            ddlMedAidProviders.SelectedIndex = 0; // Default to None  
        }

        // Method to load the patient's information
        private void LoadPatientInformation(string patientId)
        {
            // int patientId = GetPatientIdFromSession();



            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT patientName, patientSurname,  patientPhoneNumber FROM Patient WHERE patientId = @patientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientId", patientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    txtName.Text = reader["patientName"].ToString();
                    txtSurname.Text = reader["patientSurname"].ToString();
                    txtPhone.Text = reader["patientPhoneNumber"].ToString();

                }
                reader.Close();
            }
        }
        // Method to load the patient's previous ambulance requests


        // Method to load the patient's pending payments
        private void LoadPendingPayments(string patientId)
        {
            //string patientId = GetPatientIdFromSession();
            //string patientId = "PT001";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT  p.paymentID, p.paymentDate,p.outstandingBalance,p.paymentType FROM  Payment p INNER JOIN Emergency_Service es ON p.serviceID = es.serviceID WHERE es.patientID = @patientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientId", patientId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvPendingPayments.DataSource = dt;
                gvPendingPayments.DataBind();
            }
        }

        private void LoadPreviousRequests(string patientId)
        {


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT serviceID, date, EmergencyType FROM Emergency_Service WHERE patientId = @patientId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@patientId", patientId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvPreviousRequests.DataSource = dt;
                gvPreviousRequests.DataBind();
            }
        }

        // Method to handle editing the patient details
        protected void btnEditDetails_Click(object sender, EventArgs e)
        {
            txtName.ReadOnly = false;
            txtSurname.ReadOnly = false;
            txtPhone.ReadOnly = false;
            emailtxt.ReadOnly = false;
        }

        // Method to handle submitting a new ambulance request
        protected void btnRequestAmbulance_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLocation.Text.Trim()))
            {
                lblLocation.Text = "Please fill in the Location.";
                lblLocation.ForeColor = System.Drawing.Color.Red;
                return;
            }
            if (string.IsNullOrEmpty(txtEmerg.Text.Trim())) {
                lblEmergencyType.Text = "Please fill in the Emergency Type.";
                lblEmergencyType.ForeColor = System.Drawing.Color.Red;
                return;
            }
            string suburb = txtLocation.Text.Trim().Split(',').Last().Trim();

            if (!suburbToRegion.TryGetValue(suburb, out string region))
            {
                lblLocation.Text = $"Suburb '{suburb}' not found. Please enter a valid suburb.";
                lblLocation.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Get arrival time for the region
            if (!regionETA.TryGetValue(region, out int arrivalTime))
            {
                lblLocation.Text = $"Arrival time for region '{region}' not defined.";
                lblLocation.ForeColor = System.Drawing.Color.Red;
                return;
            }
            regionCost = regionETA.ToDictionary(pair => pair.Key, pair => pair.Value * 30m, StringComparer.OrdinalIgnoreCase);
            if (!regionCost.TryGetValue(region, out decimal cost))
            {
                lblLocation.Text = $"Cost for region '{region}' not defined.";
                lblLocation.ForeColor = System.Drawing.Color.Red;
                return;
            }
            using (SqlConnection con = new SqlConnection("Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"))
            {
                con.Open();
                string patientId = Session["PatientID"]?.ToString();
                string location = txtLocation.Text;
                string emergencyType = txtEmerg.Text;
                string priority = GetPriority(emergencyType);
                string ambulanceID = AssignAmbulance(priority);
               // System.Diagnostics.Debug.WriteLine($"ambulanceID value: '{ambulanceID}'");
                string paramedicName ="";
                string paramedicSurname="";
                bool isAfterHours = DateTime.Now.Hour >= 18 || DateTime.Now.Hour < 6;
                double totalAmount = CalculateAmbulanceCharge(priority, isAfterHours);
                string esID = GenerateNewServiceID(con);


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO dbo.Emergency_Service
                        (serviceID, patientID, location, serviceType, emergencyType, priority, ambulanceID, date, totalAmount, EmergencyStatus)
                        VALUES
                        (@serviceID, @patientID, @location, 'Not yet treated', @emergencyType, @priority, @ambulanceID, GETDATE(), @totalAmount, 'pending')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@serviceID", esID);
                    cmd.Parameters.AddWithValue("@patientID", patientId);
                    
                    cmd.Parameters.AddWithValue("@location", location);
                   // cmd.Parameters.AddWithValue("@ServiceType", "Not yet treated");
                    cmd.Parameters.AddWithValue("@emergencyType", emergencyType);
                    cmd.Parameters.AddWithValue("@priority", priority);
                    cmd.Parameters.AddWithValue("@ambulanceID", ambulanceID);
                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                    //cmd.Parameters.AddWithValue("@EmergencyStatus", "pending");
                    cmd.ExecuteNonQuery();
                    
                    

                    //Getting paramedics info
                    string query2 = @"
                                    SELECT TOP 2 ap.paramedicID, p.paramedicName, p.paramedicSurname
                                    FROM ambulance_paramedic ap
                                    INNER JOIN Paramedic p ON ap.paramedicID = p.paramedicID
                                    WHERE ap.ambulanceID = @AmbulanceID
                                    ORDER BY ap.assigned_date DESC"
                    ;

                    using (SqlCommand cmdd = new SqlCommand(query2, con))
                    {
                        cmdd.Parameters.AddWithValue("@AmbulanceID", ambulanceID);

                        using (SqlDataReader reader = cmdd.ExecuteReader())
                        {
                            List<(string paramedicID, string paramedicName, string paramedicSurname)> Paramedic = new List<(string paramedicID, string paramedicName, string paramedicSurname)>();

                            while (reader.Read())
                            {
                                Paramedic.Add((
                                reader["paramedicID"].ToString(),
                                reader["paramedicName"].ToString(),
                                reader["paramedicSurname"].ToString()
                                ));
                            }

                            if (Paramedic.Count == 2)
                            {

                                paramedicName = Paramedic[0].paramedicName;
                                paramedicSurname = Paramedic[0].paramedicSurname;

                            }

                        }
                    }
                    conn.Close();

                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert({EmergencyOut});", true);
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert({StaffOut});", true);

                    er24DSTableAdapters.taAmbulance_paramedic taAmbulance_paramedic = new er24DSTableAdapters.taAmbulance_paramedic();
                    var epTA = new er24DSTableAdapters.epTA();
                    er24DS.ambulance_paramedicDataTable apDT = new er24DS.ambulance_paramedicDataTable();
                    taAmbulance_paramedic.Fill(apDT);

                    var latestParamedic = apDT
                        .AsEnumerable()
                        .Where(row => row.Field<string>("ambulanceID") == ambulanceID)
                        .OrderByDescending(row => row.Field<DateTime>("assigned_date"))
                        .FirstOrDefault();

                    if (latestParamedic == null)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert('No paramedics');", true);
                        return;
                    }

                    string paramedicID = latestParamedic.Field<string>("paramedicID");

                    // Insert assignment
                    string epQuery = @"
        INSERT INTO dbo.Emergency_paramedic (serviceID, paramedicID) 
        VALUES(  @esID,  @paramedicID)"
                    ;

                    using (SqlCommand cmdd = new SqlCommand(epQuery, con))
                    {
                        cmdd.Parameters.AddWithValue("@esID", esID);
                        cmdd.Parameters.AddWithValue("@paramedicID", paramedicID);
                        cmdd.ExecuteNonQuery();
                    }
                    //epTA.InsertNew(esID, paramedicID);

                }
                Payment p = new Payment();
                p.ShowPaymentOptions = true;
                p.setAmountDue(totalAmount);
                Response.Redirect($"~/Payment/Payment.aspx?origin=request&patientID={patientId}&esID={esID}&amountDue={totalAmount}&location={location}&paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={arrivalTime}&ambulanceID={ambulanceID}");
                con.Close();
            }
            
        }
        private string GetLastServiceID(SqlConnection con)
        {
            // Extract the numeric part and get the max
            string query = @"SELECT TOP 1 serviceID 
                     FROM dbo.Emergency_Service
                     ORDER BY CAST(SUBSTRING(serviceID, 3, LEN(serviceID)) AS INT) DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "ES000"; // No payments yet

            return result.ToString();
        }
        private string GenerateNewServiceID(SqlConnection con)
        {
            string lastID = GetLastServiceID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "ES" + nextNum.ToString("D3");
        }
        private double CalculateAmbulanceCharge(string priority, bool isAfterHours)
        {
            double baseFee = 0;
            double treatmentCost = 0;

            switch (priority)
            {
                case "green":
                    treatmentCost = 200;
                    break;
                case "yellow":
                    treatmentCost = 400;
                    break;
                case "red":
                    treatmentCost = 700;
                    break;
            }

            double cost = baseFee + treatmentCost;

            if (isAfterHours)
            {
                cost *= 1.2; // add 20% if its after hours
            }

            return cost;
        }


        // Helper method to get the patient ID from session (assuming session is used for authentication)
        private int GetPatientIdFromSession()
        {
            // Replace this with your actual logic to get the logged-in patient's ID from session or authentication
            return Convert.ToInt32(Session["patientId"]);
        }

        protected void viewPayBtn_Click(object sender, EventArgs e)
        {
            // string email = User.Identity.Name; // Logged-in patient email
            // string patientId = GetPatientIDByEmail(email);
            string patientId = Session["PatientID"]?.ToString();
            Response.Redirect($"~/Payment/Payment.aspx?patientID={patientId}&origin=prompt");
        }
        private string GetPriority(string emergencyType)
        {
            string priority = "red"; // default if not found
            string filePath = Server.MapPath("~/Priority.txt"); // make sure the file is in your project

            if (!File.Exists(filePath))
                return priority;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 2 && parts[0].Trim().ToLower() == emergencyType.ToLower())
                {
                    priority = parts[1].Trim().ToLower();
                    break;
                }
            }

            return priority;
        }
        private string AssignAmbulance(string priority)
        {
            string assignedAmbulance = "";

            // Determine allowed ambulance types based on priority
            string[] allowedTypes;
            if (priority == "red")
                allowedTypes = new string[] { "ALS" };
            else if (priority == "yellow")
                allowedTypes = new string[] { "ALS", "ILS" };
            else if (priority == "green")
                allowedTypes = new string[] { "ALS", "ILS", "BLS" };
            else
                allowedTypes = new string[] { "ALS" };

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Get all available ambulances of allowed types
                string selectQuery = @"
            SELECT ambulanceID, ambulanceType 
            FROM dbo.Ambulance 
            WHERE ambulanceStatus='available'";
                List<(string id, string type)> candidates = new List<(string id, string type)>();

                using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ambID = reader["ambulanceID"].ToString();
                        string ambType = reader["ambulanceType"].ToString().ToUpper();

                        if (allowedTypes.Contains(ambType))
                            candidates.Add((ambID, ambType));
                    }
                }

                if (candidates.Count == 0)
                {
                    string message = "There is currently no suitable ambulance available for your request.";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert('{message}');", true);
                    return null; // stop execution and return
                }

                Random rnd = new Random();
                var chosen = candidates[rnd.Next(candidates.Count)];
                assignedAmbulance = chosen.id;
                //System.Diagnostics.Debug.WriteLine($"assigned value: '{assignedAmbulance}'");

                // Update ambulance status to "on-duty"
                string updateQuery = "UPDATE Ambulance SET ambulanceStatus='on-duty' WHERE ambulanceID=@AmbulanceID";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                {
                    updateCmd.Parameters.AddWithValue("@AmbulanceID", assignedAmbulance);
                    updateCmd.ExecuteNonQuery();
                }
            }
            //System.Diagnostics.Debug.WriteLine($"assigned value: '{assignedAmbulance}'");
            return assignedAmbulance;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string patientId = Session["PatientID"]?.ToString();

            if (string.IsNullOrEmpty(patientId))
            {
                lblupdateMessage.Text = "Patient ID is not available.";
                lblupdateMessage.Visible = true;
                return;
            }

            // Retrieve the values from the textboxes
            string Name = txtName.Text;
            string Surname = txtSurname.Text;
            string Number = txtPhone.Text;

            // Validate that at least one field is filled
            if (string.IsNullOrEmpty(Name) && string.IsNullOrEmpty(Surname) && string.IsNullOrEmpty(Number))
            {
                lblupdateMessage.Text = "At least one field must be filled.";
                lblupdateMessage.Visible = true;
                return;
            }

            // Build the dynamic SQL query based on the fields provided
            StringBuilder queryBuilder = new StringBuilder("UPDATE Patient SET ");

            // List to store parameters for the command
            List<SqlParameter> parameters = new List<SqlParameter>();

            bool firstSet = true;

            if (!string.IsNullOrEmpty(Name))
            {
                if (!firstSet) queryBuilder.Append(", ");
                queryBuilder.Append("patientName = @patientName");
                parameters.Add(new SqlParameter("@patientName", Name));
                firstSet = false;
            }

            if (!string.IsNullOrEmpty(Surname))
            {
                if (!firstSet) queryBuilder.Append(", ");
                queryBuilder.Append("patientSurname = @patientSurname");
                parameters.Add(new SqlParameter("@patientSurname", Surname));
                firstSet = false;
            }

            if (!string.IsNullOrEmpty(Number))
            {
                if (!firstSet) queryBuilder.Append(", ");
                queryBuilder.Append("patientPhoneNumber = @patientPhoneNumber");
                parameters.Add(new SqlParameter("@patientPhoneNumber", Number));
            }

            // Finish the SQL query with the WHERE clause
            queryBuilder.Append(" WHERE patientID = @patientID");

            // Add the patient ID parameter
            parameters.Add(new SqlParameter("@patientID", patientId));

            string query = queryBuilder.ToString();

            // Execute the query with the parameters
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add all parameters to the command
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.Add(param);
                    }

                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            lblupdateMessage.Text = "Patient details updated successfully!";
                            lblupdateMessage.ForeColor = System.Drawing.Color.Green;  // Change text color to green for success
                            lblupdateMessage.Visible = true;
                        }
                        else
                        {
                            lblupdateMessage.Text = "No patient found with the provided ID.";
                            lblupdateMessage.ForeColor = System.Drawing.Color.Red;  // Change text color to red for error
                            lblupdateMessage.Visible = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        lblupdateMessage.Text = "Error: " + ex.Message;
                        lblupdateMessage.ForeColor = System.Drawing.Color.Red;
                        lblupdateMessage.Visible = true;
                    }
                }
            }
        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }
    }
}