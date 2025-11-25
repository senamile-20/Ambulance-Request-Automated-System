using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget
{
    public partial class LogIn : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        /*  protected void btnLogin_Click(object sender, EventArgs e)
          {
              string username = txtUsername.Text.Trim();
              string password = txtPassword.Text.Trim();

              // Example: simple hard-coded login check
              if (username == "manager" && password == "er24MK")
              {
                  // Redirect to dashboard or home page
                  Session["IsLoggedIn"] = true;
                  Response.Redirect("~/ManagerView/managerView.aspx");
                  return;
              }
              string query = "SELECT * FROM Users WHERE username = @username AND password = @password";

              // Create a SqlCommand object
              using (SqlConnection conn = new SqlConnection("Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"))
              {
                  conn.Open();

                  using (SqlCommand cmd = new SqlCommand(query, conn))
                  {
                      // Add parameters to avoid SQL injection
                      cmd.Parameters.AddWithValue("@username", username);
                      cmd.Parameters.AddWithValue("@password", password);

                      // Execute the query
                      using (SqlDataReader reader = cmd.ExecuteReader())
                      {
                          if (reader.HasRows)
                          {
                              // If a row is returned, the credentials are valid
                              Session["IsLoggedIn"] = true;
                              Response.Redirect("/Account/Paramedic");
                          }
                          else
                          {
                              // Invalid credentials
                              Response.Write("Invalid username or password.");
                          }
                      }
                  }
              }



          }*/
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Check for hard-coded manager login
            if (username == "manager" && password == "er24MK")
            {
                Session["IsLoggedIn"] = true;
                Session["Role"] = "Manager";
                Response.Redirect("~/ManagerPrivate/ManagerView/managerView.aspx");
                return;
            }

            // Check Users table for paramedic login
            string query = "SELECT * FROM Users WHERE username = @username AND password = @password";

            using (SqlConnection conn = new SqlConnection("Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            // Login successful
                            Session["IsLoggedIn"] = true;
                            Session["Role"] = "Paramedic";

                            // Since username is the paramedicID, we can use it directly
                            Session["ParamedicID"] = username;

                            Response.Redirect("/Parameidc/Paramedic");
                        }
                        else
                        {
                            Response.Write("Invalid username or password.");
                        }
                    }
                }
            }
        }


    }
}