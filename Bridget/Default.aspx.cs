using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"; // Replace with your actual connection string

            // SQL query to check ambulance availability
            string query = "SELECT COUNT(*) FROM Ambulance WHERE ambulanceStatus = 'available'"; // Modify as needed

            // Checking if there are any available ambulances
            bool ambulancesAvailable = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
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
                RequestAmbulanceLink.Enabled = false;
                RequestAmbulanceLink.CssClass += " disabled"; // Optionally, add a "disabled" class for styling

                // Show the message
                NoAmbulanceMessage.Visible = true;
            }
            else
            {
                // Enable the link if ambulances are available
                RequestAmbulanceLink.Enabled = true;
                RequestAmbulanceLink.CssClass = "btn btn-danger btn-lg px-4"; // Reset to the original CSS class
            }
        }
    }
}