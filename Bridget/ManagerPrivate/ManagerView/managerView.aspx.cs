using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace Bridget.ManagerView
{
    public partial class managerView : System.Web.UI.Page
    {
        // Put your real connection string in web.config and read from ConfigurationManager.
        // Example key in Web.config: <add name="PmbGrp1" connectionString="Data Source=...;Initial Catalog=...;User ID=...;Password=...;" />
        private readonly string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PmbGrp1"]?.ConnectionString
            ?? "Data Source=146.230.177.46;Initial Catalog=PmbGrp1;User ID=PmbGrp1;Password=h9f28;TrustServerCertificate=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDashboard();
            }
        }

        /// <summary>
        /// Populate the dashboard labels and produce JSON of active emergencies for the map.
        /// </summary>
        private void BindDashboard()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 1) Pending emergencies count for today
                    lblPending.Text = ExecuteScalarInt(conn,
                        "SELECT COUNT(*) FROM [Emergency_Service] WHERE EmergencyStatus = @EmergencyStatus ",
                        new SqlParameter("@EmergencyStatus", "pending")).ToString();

                    // 2) Ambulances available
                    lblAvailableAmb.Text = ExecuteScalarInt(conn,
                        "SELECT COUNT(*) FROM [Ambulance] WHERE ambulanceStatus = @status",
                        new SqlParameter("@status", "available")).ToString();

                    // 3) Active missions (pending with assigned ambID) today
                    lblActiveMissions.Text = ExecuteScalarInt(conn,
                        "SELECT COUNT(*) FROM [Emergency_Service] WHERE EmergencyStatus = @EmergencyStatus AND ambulanceID IS NOT NULL AND CAST([date] AS DATE) = CAST(GETDATE() AS DATE)",
                        new SqlParameter("@EmergencyStatus", "pending")).ToString();

                    // 4) Completed today
                    lblCompletedToday.Text = ExecuteScalarInt(conn,
                        "SELECT COUNT(*) FROM [Emergency_Service] WHERE EmergencyStatus = @EmergencyStatus AND CAST([date] AS DATE) = CAST(GETDATE() AS DATE)",
                        new SqlParameter("@EmergencyStatus", "Completed")).ToString();

                    // 5) Prepare list of active emergencies for the map (pending or in-progress for today)
                    var list = new List<object>();
                    using (var cmd = new SqlCommand(
                        @"SELECT TOP 200 ES.serviceID, ES.ambulanceID, ES.location, ES.EmergencyStatus
                          FROM Emergency_Service ES
                          WHERE ES.EmergencyStatus = 'pending'", conn))
                    {
                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                list.Add(new
                                {
                                    serviceID = r["serviceID"].ToString(),
                                    ambulanceID = r["ambulanceID"] == DBNull.Value ? null : r["ambulanceID"].ToString(),
                                    location = r["location"].ToString(),
                                    status = r["EmergencyStatus"].ToString()
                                });
                            }
                        }
                    }

                    // Serialize to JSON and put in Literal for JS to consume
                    var jser = new JavaScriptSerializer();
                    var json = jser.Serialize(list);
                    hdnActiveEmergencies.Value = json;
                    
                }
            }
            catch (Exception ex)
            {
                // In production, log this properly
                lblPending.Text = "Err";
                lblAvailableAmb.Text = "Err";
                lblActiveMissions.Text = "Err";
                lblCompletedToday.Text = "Err";
                hdnActiveEmergencies.Value = "[]";
                // optionally: show a message, Response.Write, or log
            }
        }

        private int ExecuteScalarInt(SqlConnection conn, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0) cmd.Parameters.AddRange(parameters);
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        }

        #region Button handlers

        // Example: StartShift - marks ambulances that are "available" to "on-duty"
        protected void btnStartShift_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Only change 'available' -> 'on-duty'. Don't touch 'maintenance'.
                    using (var cmd = new SqlCommand("UPDATE Ambulance SET ambulanceStatus = @new WHERE ambulanceStatus = @old", conn))
                    {
                        cmd.Parameters.AddWithValue("@new", "on-duty");
                        cmd.Parameters.AddWithValue("@old", "available");
                        var affected = cmd.ExecuteNonQuery();
                        // Optionally show a message (client alert or label)
                    }
                }

                // Refresh dashboard
                BindDashboard();
            }
            catch (Exception ex)
            {
                // handle/log
            }
        }

        // Example: EndShift - marks ambulances that are "on-duty" back to "available"
        protected void btnEndShift_Click(object sender, EventArgs e)
        {
            

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // ✅ Check if any ambulances are still on duty
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Ambulance WHERE ambulanceStatus = 'on-duty'", conn);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        "alert('Cannot end shift. There are still ambulances on-duty.');", true);
                    return;
                }

                // ✅ Update ambulance statuses (except maintenance)
                SqlCommand updateAmbulance = new SqlCommand(
                    "UPDATE Ambulance SET ambulanceStatus = 'Unassigned' WHERE ambulanceStatus <> 'maintenance'", conn);
                updateAmbulance.ExecuteNonQuery();

                // ✅ Update paramedic statuses
                SqlCommand updateParamedic = new SqlCommand(
                    @"UPDATE Paramedic 
              SET dutyStatus = CASE 
                  WHEN dutyStatus = 'on-duty' THEN 'off-duty'
                  WHEN dutyStatus = 'off-duty' THEN 'Unassigned'
                  ELSE dutyStatus END",
                    conn);
                updateParamedic.ExecuteNonQuery();

                conn.Close();
            }

            // ✅ Notify user in ASP.NET
            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                "alert('Shift ended successfully.');", true);

            // ✅ Rebind data to GridView if necessary
            
        }

        // Assign paramedics - here we redirect to your ManageParamedics page where you can perform assignments
        // You can also implement an inline modal to select paramedics and call a stored proc to assign them to ambulances.
        protected void btnAssign_Click(object sender, EventArgs e)
        {
            AssignParamedicsToAmbulances();
        }


        private void AssignParamedicsToAmbulances()
        {
            

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Paramedic WHERE dutyStatus = 'on-duty'", conn);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        "alert('Cannot end shift. There are still Paramedics on-duty from previous shift.');", true);
                    return;
                }

                // ✅ Get unassigned ambulances
                SqlCommand getAmbCmd = new SqlCommand(
                    "SELECT ambulanceID, ambulanceType FROM Ambulance WHERE ambulanceStatus = 'Unassigned'", conn);

                List<(string ID, string Type)> ambulances = new List<(string, string)>();

                using (SqlDataReader reader = getAmbCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ambulances.Add((reader["ambulanceID"].ToString(), reader["ambulanceType"].ToString()));
                    }
                }

                if (ambulances.Count == 0)
                {
                    ShowAlert("No available ambulances found.");
                    return;
                }

                foreach (var ambulance in ambulances)
                {
                    string ambulanceID = ambulance.ID;
                    string ambulanceType = ambulance.Type;

                    // ✅ Get 2 available paramedics matching qualification
                    SqlCommand getParamCmd = new SqlCommand(
                        @"SELECT TOP 2 paramedicID 
                  FROM Paramedic 
                  WHERE dutyStatus = 'Unassigned' 
                  AND qualification = @type 
                  ORDER BY NEWID()", conn);

                    getParamCmd.Parameters.AddWithValue("@type", ambulanceType);

                    List<string> paramedicIDs = new List<string>();

                    using (SqlDataReader paramReader = getParamCmd.ExecuteReader())
                    {
                        while (paramReader.Read())
                        {
                            paramedicIDs.Add(paramReader["paramedicID"].ToString());
                        }
                    }

                    if (paramedicIDs.Count < 2)
                    {
                        ShowAlert($"Not enough paramedics for Ambulance {ambulanceID}.");
                        continue;
                    }

                    // ✅ Update paramedics to on-duty
                    foreach (string pid in paramedicIDs)
                    {
                        SqlCommand updateParamCmd = new SqlCommand(
                            "UPDATE Paramedic SET dutyStatus = 'on-duty' WHERE paramedicID = @pid", conn);
                        updateParamCmd.Parameters.AddWithValue("@pid", pid);
                        updateParamCmd.ExecuteNonQuery();

                        // ✅ Insert assignment record
                        SqlCommand insCmd = new SqlCommand(
                            @"INSERT INTO ambulance_paramedic (ambulanceID, paramedicID, assigned_date)
                      VALUES (@aid, @pid, @date)", conn);

                        insCmd.Parameters.AddWithValue("@aid", ambulanceID);
                        insCmd.Parameters.AddWithValue("@pid", pid);
                        insCmd.Parameters.AddWithValue("@date", DateTime.Now);
                        insCmd.ExecuteNonQuery();
                    }

                    // ✅ Update ambulance status
                    SqlCommand updateAmbCmd = new SqlCommand(
                        "UPDATE Ambulance SET ambulanceStatus = 'available' WHERE ambulanceID = @aid", conn);
                    updateAmbCmd.Parameters.AddWithValue("@aid", ambulanceID);
                    updateAmbCmd.ExecuteNonQuery();

                    ShowAlert($"Assigned 2 paramedics to Ambulance {ambulanceID} successfully.");
                }

                conn.Close();
            }

            
        }

        private void ShowAlert(string msg)
        {
            ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(),
                $"alert('{msg}');", true);
        }
        #endregion
    }
}
