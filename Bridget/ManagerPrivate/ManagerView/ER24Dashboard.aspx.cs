using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.ManagerPrivate.ManagerView
{
    public partial class ER24Dashboard : System.Web.UI.Page
    {
        string connStr = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                LoadDashboardData();
            }
        }

        protected void FilterData(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

       
        protected void btnExportEmergencies_Click(object sender, EventArgs e)
        {
            ExportToExcel(gvEmergenciesByType, "EmergencyTypes.xls");
        }

        private void LoadDashboardData()
        {
            LoadEmergenciesByType();
           
            LoadMedicalAidData();
           
            LoadAmbulancePriority();
            LoadLocationData();
            UpdateSummaryCards();
        }

        private void LoadEmergenciesByType()
        {
            string query = @"
                SELECT 
                    EmergencyStatus AS EmergencyType,
                    COUNT(*) AS Count,
                    CAST(COUNT(*) * 1.0 / (SELECT COUNT(*) FROM Emergency_Service) AS DECIMAL(10,2)) AS Percentage
                FROM Emergency_Service
                WHERE EmergencyStatus IS NOT NULL
                GROUP BY EmergencyStatus
                ORDER BY Count DESC";

            BindGridView(gvEmergenciesByType, query);
        }

        

        private void LoadMedicalAidData()
        {
            string query = @"
               SELECT 
                    m.medicalAidName,
                    COUNT(es.serviceID) AS PatientCount,
                    CAST(COUNT(es.serviceID) * 1.0 / 
                         (SELECT COUNT(*) FROM Emergency_Service es2 
                          INNER JOIN Patient pt ON es2.patientID = pt.patientID 
                          WHERE pt.medicalAidID IS NOT NULL) AS DECIMAL(10,2)) AS Percentage
                FROM Emergency_Service es
                INNER JOIN Patient p ON es.patientID = p.patientID
                INNER JOIN MedicalAid m ON p.medicalAidID = m.medicalAidID
                WHERE p.medicalAidID IS NOT NULL
                GROUP BY m.medicalAidName
                ORDER BY PatientCount DESC";

            BindGridView(gvMedicalAid, query);
        }

     
        private void LoadAmbulancePriority()
        {
            string query = @"
                SELECT 
                    a.ambulanceType AS AmbulanceType,
                    es.priority AS Priority,
                    COUNT(*) AS CallCount
                FROM ambulance a
                INNER JOIN Emergency_Service es ON a.ambulanceID = es.ambulanceID
                WHERE es.priority IS NOT NULL
                GROUP BY a.ambulanceType, es.priority
                ORDER BY a.ambulanceType, es.priority";

            BindGridView(gvAmbulancePriority, query);
        }

        private void LoadLocationData()
        {
            string locationFilter = txtSearchLocation.Text;
            string whereClause = string.IsNullOrEmpty(locationFilter) ? "" : " WHERE es.Location LIKE '%' + @location + '%'";

            string query = $@"
                SELECT 
                    es.Location,
                    COUNT(*) AS RequestCount,
                    CASE 
                        WHEN (SELECT COUNT(*) FROM Emergency_Service {(string.IsNullOrEmpty(locationFilter) ? "" : "WHERE Location LIKE '%' + @location + '%'")}) > 0 
                        THEN CAST(COUNT(*) * 1.0 / (SELECT COUNT(*) FROM Emergency_Service {(string.IsNullOrEmpty(locationFilter) ? "" : "WHERE Location LIKE '%' + @location + '%'")}) AS DECIMAL(10,2))
                        ELSE 0 
                    END AS Percentage
                FROM Emergency_Service es
                {whereClause}
                GROUP BY es.Location
                ORDER BY RequestCount DESC";

            using (var con = new System.Data.SqlClient.SqlConnection(connStr))
            using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
            {
                if (!string.IsNullOrEmpty(locationFilter))
                {
                    cmd.Parameters.AddWithValue("@location", locationFilter);
                }

                var da = new System.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                gvLocations.DataSource = dt;
                gvLocations.DataBind();
            }
        }

        private void UpdateSummaryCards()
        {
            string query = @"
                SELECT 
                    COUNT(*) AS TotalEmergencies,
                    ISNULL(SUM(totalAmount), 0) AS TotalRevenue,
                    (SELECT COUNT(DISTINCT paramedicID) FROM ambulance_paramedic WHERE paramedicID IS NOT NULL) AS ActiveParamedics
                FROM Emergency_Service";

            using (var con = new System.Data.SqlClient.SqlConnection(connStr))
            using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
            {
                con.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblTotalEmergencies.Text = reader["TotalEmergencies"].ToString();

                    decimal revenue = Convert.ToDecimal(reader["TotalRevenue"]);
                    lblTotalRevenue.Text = (revenue / 1000).ToString("F2");

                    lblActiveParamedics.Text = reader["ActiveParamedics"].ToString();
                }
            }
        }

        private void BindGridView(GridView gridView, string query)
        {
            try
            {
                using (var con = new System.Data.SqlClient.SqlConnection(connStr))
                using (var cmd = new System.Data.SqlClient.SqlCommand(query, con))
                {
                    var da = new System.Data.SqlClient.SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    gridView.DataSource = dt;
                    gridView.DataBind();
                }
            }
            catch (Exception ex)
            {
                // Log error
                System.Diagnostics.Debug.WriteLine($"Error in BindGridView: {ex.Message}");
            }
        }
        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("managerView.aspx");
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
    }
}