using Bridget.Account;
using Bridget.er24DSTableAdapters;
using Microsoft.AspNet.FriendlyUrls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebGrease.Activities;

namespace Bridget
{
    public partial class RequestAmbulance : System.Web.UI.Page
    {
        private string[] emergencies;
        string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";
        Dictionary<string, decimal> regionCost;
      
   
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
                DataTable aDT = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Ambulance";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.Fill(aDT);
                    }
                }

              
                DataTable available = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Ambulance WHERE ambulanceStatus = 'available'";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        da.Fill(available);
                    }
                }

                // If no ambulances available
                if (available.Rows.Count == 0)
                {
                    string noAmbulanceMessage = @"There are no available ambulances currently. Sorry!
                                                Please call:
                                                Netcare 911 For Help
                                                Remember When real life becomes an emergency, count on Netcare 911.
                                                Patient Service Center
                                                Tel: +27 (0)860 638 2273
                                                Fax: +27 (0)10 205 6857";

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup",
                        $"alert('{noAmbulanceMessage.Replace("'", "\\'")}');", true);

                    Response.Redirect("~/Default.aspx");
                    return;
                }

                // Initialize dropdowns and emergencies file
                InitializeMedicalAidDropdown();
                // InitializeGenderDropdown();
                // InitializeEmergencyTypeDropdown();

                string filePath = Server.MapPath("~/ManagerPrivate/ManagerView/emerg.txt");
                emergencies = File.ReadAllLines(filePath);

                string emergenciesJson = new JavaScriptSerializer().Serialize(emergencies);
                hiddenEmergencies.Value = emergenciesJson;
            }
        }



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

        Dictionary<string, string> suburbToRegion = new Dictionary<string, string>()
{
    // City Centre
    {"Pietermaritzburg Central", "City Centre"},
    {"Scottsville", "City Centre"},
    {"Pelham", "City Centre"},
    {"Oribi Heights", "City Centre"},
    {"Short’s Retreat", "City Centre"},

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


        
        private void InitializeMedicalAidDropdown()
        {
            ddlMedAidProviders.Items.Clear();
            foreach (var medAid in medicalAids.Keys)
            {
                ddlMedAidProviders.Items.Add(medAid);
            }
            ddlMedAidProviders.SelectedIndex = 0; // Default to None  
        }

        //PatientID
        private string GetLastPatientID(SqlConnection con)
        {
            // Extract the numeric part and get the max
            string query = @"SELECT TOP 1 patientID 
                     FROM dbo.Patient
                     ORDER BY CAST(SUBSTRING(patientID, 3, LEN(patientID)) AS INT) DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "PT000"; // No payments yet

            return result.ToString();
        }

        private string GenerateNewPatientID(SqlConnection con)
        {
            string lastID = GetLastPatientID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "PT" + nextNum.ToString("D3");
        }

        //ServiceID
        private string GetLastServiceID(SqlConnection con)
        {
            
            string query = @"SELECT TOP 1 serviceID 
                     FROM dbo.Emergency_Service
                     ORDER BY CAST(SUBSTRING(serviceID, 3, LEN(serviceID)) AS INT) DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "ES000"; 

            return result.ToString();
        }

        private string GenerateNewServiceID(SqlConnection con)
        {
            string lastID = GetLastServiceID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "ES" + nextNum.ToString("D3");
        }

        //Getting new paymentID
        private string GetLastPaymentID(SqlConnection con)
        {
            
            string query = @"SELECT TOP 1 paymentID 
                     FROM dbo.payment
                     ORDER BY CAST(SUBSTRING(paymentID, 3, LEN(paymentID)) AS INT) DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            object result = cmd.ExecuteScalar();

            if (result == null)
                return "PM000"; 

            return result.ToString();
        }

        private string GenerateNewPaymentID(SqlConnection con)
        {
            string lastID = GetLastPaymentID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "PM" + nextNum.ToString("D3");
        }

        //Calc total amount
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string LocationOut = "";
            string EmergencyOut = "";
            string StaffOut = "";
            double totalAmount = 0;
            string paramedicName = "";
            string paramedicSurname = "";
            string isMedAid = "false";
            //Validation 
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                lblName.ForeColor = System.Drawing.Color.Red;
                lblName.Text = "Patient Name is required!";
                return;
            }

            if (string.IsNullOrEmpty(txtName0.Text.Trim()))
            {
                lblName0.ForeColor = System.Drawing.Color.Red;
                lblName0.Text = "Patient Surname is required!";
                return;
            }

            if (string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                lblPhone.ForeColor = System.Drawing.Color.Red;
                lblPhone.Text = "Phone Number is required!";
                return;
            }

            if (string.IsNullOrEmpty(txtPhone0.Text.Trim()))
            {
                lblPhone0.ForeColor = System.Drawing.Color.Red;
                lblPhone0.Text = "Date of Birth is required!";
                return;
            }

            DateTime dob;
            if (!DateTime.TryParse(txtPhone0.Text, out dob))
            {
                lblPhone0.ForeColor = System.Drawing.Color.Red;
                lblPhone0.Text = "Invalid Date of Birth format!";
                return;
            }

            if (string.IsNullOrEmpty(ddlGender.SelectedValue))
            {
                lblGender.ForeColor = System.Drawing.Color.Red;
                lblGender.Text = "Please select gender!";
                return;
            }

            
            if (string.IsNullOrEmpty(txtLocation.Text.Trim()))
            {
                string input = txtLocation.Text.Trim();
                string[] loc = input.Split(',');
                if (loc.Length < 2)
                {
                    lblLocation.ForeColor = System.Drawing.Color.Red;
                    lblLocation.Text = "Enter your full address including suburb separated by a comma.";
                    return;
                }

                lblLocation.ForeColor = System.Drawing.Color.Red;
                lblLocation.Text = "Location is required!";
                return;
            }

            if (string.IsNullOrEmpty(txtEmerg.Text.Trim()))
            {
                lblEmergencyType.ForeColor = System.Drawing.Color.Red;
                lblEmergencyType.Text = "Emergency type is required!";
                return;
            }

            if (!txtPhone.Text.StartsWith("0"))
            {
                lblPhone.ForeColor = System.Drawing.Color.Red;
                lblPhone.Text = "Phone number must start with 0!";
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

            
            lblLocation.Text = ""; // Clear any previous error


            // --- Data Collection ---
            string patientName = txtName.Text.Trim();
            string patientSurname = txtName0.Text.Trim();
            string phoneNumber = txtPhone.Text.Trim();
            string gender = ddlGender.SelectedValue;
            string location = txtLocation.Text.Trim();
            string emergencyType = txtEmerg.Text.Trim().ToLower();
            string dobString = txtPhone0.Text.Trim();

            // Next of kin
            string nokName = nokNametxt.Text.Trim();
            string nokNumber = nokNumTxt.Text.Trim();

            // Medical Aid
            string selectedMedAid = ddlMedAidProviders.SelectedValue;
            string medAidID = "";
            medicalAids.TryGetValue(selectedMedAid, out medAidID);

            
            
            string patientID = ""; 
            string esID = "";
            string priority = GetPriority(emergencyType); 
            string ambulanceID = AssignAmbulance(priority);
            using (SqlConnection con = new SqlConnection("Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"))
            {
                con.Open();
                patientID = GenerateNewPatientID(con);
                esID = GenerateNewServiceID(con);
                string paymentID = GenerateNewPaymentID(con);
                if (string.IsNullOrEmpty(ambulanceID))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert('No available ambulances');", true);
                    return;
                }
                try
                {
                    if (selectedMedAid != "None") {
                        string insertQuery = @"
                    INSERT INTO dbo.payment 
                    (paymentID, serviceID, paymentType, outstandingBalance, paymentFrequency, installmentAmount, is_installment, numberOfInstallments, paymentDate, paymentStatus)
                    VALUES 
                    (@PaymentID, @ServiceID, 'medical aid', 0, NULL, NULL, 0, NULL, GETDATE(), 'paid')";

                        using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                            cmd.Parameters.AddWithValue("@ServiceID", esID);

                            cmd.ExecuteNonQuery();
                        }
                    }
                        
                        
                       
                }
                catch (SqlException ex)
                {
                        
                }
                
                

                //Patient details
                
                
               

                string insertpatientQuery = @"
                        INSERT INTO dbo.Patient
                        (patientID, medicalAidID, patientName, patientSurname, DOB, gender, patientPhoneNumber, next_of_kin_name, next_of_kin_cellNumber)
                        VALUES 
                        (@PatientID, @medicalID, @name, @surname, @dob, @gender, @patientNum, @nextOfKinName, @nextOfKinNum)";

                using (SqlCommand cmdPatient = new SqlCommand(insertpatientQuery, con))
                {
                    cmdPatient.Parameters.AddWithValue("@PatientID", patientID);
                    if (selectedMedAid == "None")
                    {
                        cmdPatient.Parameters.AddWithValue("@medicalID", DBNull.Value);
                    }
                    else
                    {
                        isMedAid = "true"; 
                        System.Diagnostics.Debug.WriteLine($"isMedAid value: '{isMedAid}'");
                        cmdPatient.Parameters.AddWithValue("@medicalID", medAidID);
                    }
                    cmdPatient.Parameters.AddWithValue("@name", patientName);
                    cmdPatient.Parameters.AddWithValue("@surname", patientSurname);
                    cmdPatient.Parameters.AddWithValue("@dob", dobString);
                    cmdPatient.Parameters.AddWithValue("@gender", gender);
                    cmdPatient.Parameters.AddWithValue("@patientNum", phoneNumber);
                    cmdPatient.Parameters.AddWithValue("@nextOfKinName", nokName);
                    cmdPatient.Parameters.AddWithValue("@nextOfKinNum", nokNumber);
                    cmdPatient.ExecuteNonQuery();
                }

                bool isAfterHours = DateTime.Now.Hour >= 18 || DateTime.Now.Hour < 6;
                totalAmount = CalculateAmbulanceCharge(priority, isAfterHours);
                //Emergency Details
                string insertServiceQuery = @"
                        INSERT INTO dbo.Emergency_Service
                        (serviceID, patientID, location, serviceType, emergencyType, priority, ambulanceID, date, totalAmount, EmergencyStatus)
                        VALUES 
                        (@serviceID, @patientID, @location, 'Not yet treated', @emergencyType, @priority, @ambulanceID, GETDATE(), @totalAmount, 'pending')";

                using (SqlCommand cmdPatient = new SqlCommand(insertServiceQuery, con))
                {
                    cmdPatient.Parameters.AddWithValue("@serviceID", esID);
                    cmdPatient.Parameters.AddWithValue("@patientID", patientID);
                    cmdPatient.Parameters.AddWithValue("@location", location);
                    cmdPatient.Parameters.AddWithValue("@serviceType", patientSurname);
                    cmdPatient.Parameters.AddWithValue("@emergencyType", emergencyType);
                    cmdPatient.Parameters.AddWithValue("@priority", priority);
                    cmdPatient.Parameters.AddWithValue("@ambulanceID", ambulanceID);
                    cmdPatient.Parameters.AddWithValue("@totalAmount", totalAmount);
                    cmdPatient.ExecuteNonQuery();
                }
                //Adding location info
                LocationOut += ($"Your ambulance will arrive at '{location}' in approximately {arrivalTime} minutes.");
                Session["eta"] = arrivalTime;
                //Getting paramedics info
                string query = @"
                                    SELECT TOP 2 ap.paramedicID, p.paramedicName, p.paramedicSurname
                                    FROM ambulance_paramedic ap
                                    INNER JOIN Paramedic p ON ap.paramedicID = p.paramedicID
                                    WHERE ap.ambulanceID = @AmbulanceID
                                    ORDER BY ap.assigned_date DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AmbulanceID", ambulanceID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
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
                            StaffOut += ($"Assigned Ambulance: {ambulanceID}\nParamedics:\n1. {Paramedic[0].paramedicName} {Paramedic[0].paramedicSurname} ({Paramedic[0].paramedicID})\n2. {Paramedic[1].paramedicName} {Paramedic[1].paramedicSurname} ({Paramedic[1].paramedicID})");
                            Session["ambulanceID"] = ambulanceID;
                            paramedicName = Paramedic[0].paramedicName;
                            paramedicSurname = Paramedic[0].paramedicSurname;

                        }

                    }
                }
                EmergencyOut += $"Your emergency ID is: {esID} please remember it for payments\n" + LocationOut;
               
                EmergencyOut = EmergencyOut.Replace("'", "\\'");
                StaffOut = StaffOut.Replace("'", "\\'");

                string script = $@"
    alert('{EmergencyOut}');
    alert('{StaffOut}');
    window.location.href = '/Account/Payment.aspx?esID={esID}&origin=request&amountDue={totalAmount}';
";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowMessagesAndRedirect", script, true);

              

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
        VALUES(  @esID,  @paramedicID)";

                using (SqlCommand cmd = new SqlCommand(epQuery, con))
                {
                    cmd.Parameters.AddWithValue("@esID", esID);
                    cmd.Parameters.AddWithValue("@paramedicID", paramedicID);
                    cmd.ExecuteNonQuery();
                }
                
               
            }
            Payment p = new Payment();
            p.ShowPaymentOptions = true;
            p.setAmountDue(totalAmount);
            
            Response.Redirect($"~/Account/Register.aspx?origin=request&isMedAid={isMedAid}&patientID={patientID}&esID={esID}&amountDue={totalAmount}&location={location}&paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={arrivalTime}&ambulanceID={ambulanceID}");
            
        }

        protected void txtRequestedDateTime_TextChanged(object sender, EventArgs e)
        {

        }

        //Method to get priority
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


        //Assinging ambulance method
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


                // Update ambulance status to "on-duty"
                string updateQuery = "UPDATE Ambulance SET ambulanceStatus='on-duty' WHERE ambulanceID=@AmbulanceID";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                {
                    updateCmd.Parameters.AddWithValue("@AmbulanceID", assignedAmbulance);
                    updateCmd.ExecuteNonQuery();
                }
            }

            return assignedAmbulance;
        }
        protected void eTypetxt_TextChanged(object sender, EventArgs e)
        {
            /*listBoxEmergencies.Visible = true; // Fix: Corrected syntax for setting the Visible property  
            string searchValue = txtEmerg.Text.ToLower();
            
            // Filter emergencies based on user input  
            var filteredEmergencies = emergencies.Where(emergency => emergency.ToLower().Contains(searchValue)).ToArray();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert('You typed: {filteredEmergencies[0]}');", true);
            // Display filtered emergencies in ListBox  
            listBoxEmergencies.Items.Clear();
            foreach (var emergency in filteredEmergencies)
            {
                
                listBoxEmergencies.Items.Add(new ListItem(emergency)); // Convert string to ListItem  
            }
            listBoxEmergencies.Visible = filteredEmergencies.Length > 0;
        */
            }
    }
}