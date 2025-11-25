using System;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Owin;
using Bridget.Models;
using System.Security.Claims;
using System.Data.SqlClient;

namespace Bridget.Account
{

    public partial class Login : Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            RegisterHyperLink.NavigateUrl = "Register";
            
            var returnUrl = HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
            if (!String.IsNullOrEmpty(returnUrl))
            {
                RegisterHyperLink.NavigateUrl += "?ReturnUrl=" + returnUrl;
            }
        }


        protected void LogIn(object sender, EventArgs e)
        {
            if (!IsValid)
            {
                System.Diagnostics.Debug.WriteLine("=== Form is not valid ===");
                return;
            }

            var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var signinManager = Context.GetOwinContext().GetUserManager<ApplicationSignInManager>();

            System.Diagnostics.Debug.WriteLine($"=== Login attempt: {Email.Text} ===");

            DebugAspNetUsersTable();

            ApplicationUser user = null;

            user = manager.FindByEmail(Email.Text);
            if (user != null) System.Diagnostics.Debug.WriteLine("=== Found with FindByEmail ===");

            if (user == null)
            {
                user = manager.FindByName(Email.Text);
                if (user != null) System.Diagnostics.Debug.WriteLine("=== Found with FindByName ===");
            }

            if (user == null)
            {
                user = manager.FindByEmail(Email.Text.ToLower());
                if (user != null) System.Diagnostics.Debug.WriteLine("=== Found with FindByEmail (lowercase) ===");
            }

            if (user == null)
            {
                user = FindUserByEmailDirect(Email.Text);
                if (user != null) System.Diagnostics.Debug.WriteLine("=== Found with direct SQL ===");
            }

            if (user == null)
            {
                System.Diagnostics.Debug.WriteLine("=== User not found with any method ===");
                ShowError("Invalid login attempt");
                return;
            }

            System.Diagnostics.Debug.WriteLine($"=== User found: {user.Email} ===");

            var result = signinManager.PasswordSignIn(
                user.UserName,  
                Password.Text,
                RememberMe.Checked,
                shouldLockout: false
            );

            System.Diagnostics.Debug.WriteLine($"=== PasswordSignIn result: {result} ===");

            switch (result)
            {
                case SignInStatus.Success:
                    System.Diagnostics.Debug.WriteLine($"=== Login SUCCESS ===");
                  
                    var userRoles = manager.GetRoles(user.Id);
                    System.Diagnostics.Debug.WriteLine($"=== User roles: {string.Join(", ", userRoles)} ===");


                    if (userRoles.Contains("User")) 
                    {
                        ApplicationUser aspUser = manager.FindByEmail(Email.Text);
                        if (aspUser != null)
                        {
                            string patientID = GetPatientIDFromUsersTable(Email.Text);

                            if (!string.IsNullOrEmpty(patientID))
                            {
                                Session["PatientID"] = patientID;
                                System.Diagnostics.Debug.WriteLine($"=== Session PatientID set to: {patientID} ===");

                                Response.Redirect("~/ReturningPatient.aspx");
                                return;
                            }
                            else
                            {
                                ShowError("No patient record found for this email.");
                                return;
                            }
                        }
                        else
                        {
                            ShowError("Email does not exist in the system.");
                            return;
                        }
                    }


                    string paramedicID = GetParamedicIDByEmail(Email.Text);
                    System.Diagnostics.Debug.WriteLine($"=== ParamedicID found: {paramedicID} ===");

                    if (!string.IsNullOrEmpty(paramedicID))
                    {
                        Session["ParamedicID"] = paramedicID;
                        System.Diagnostics.Debug.WriteLine($"=== Session ParamedicID set to: {paramedicID} ===");
                    }

                    RedirectByRole(userRoles);
                    break;

                case SignInStatus.LockedOut:
                    System.Diagnostics.Debug.WriteLine($"=== Account LOCKED OUT ===");
                    Response.Redirect("/Account/Lockout");
                    break;

                case SignInStatus.RequiresVerification:
                    System.Diagnostics.Debug.WriteLine($"=== Requires verification ===");
                    Response.Redirect($"/Account/TwoFactorAuthenticationSignIn?ReturnUrl={Request.QueryString["ReturnUrl"]}&RememberMe={RememberMe.Checked}", true);
                    break;

                case SignInStatus.Failure:
                default:
                    System.Diagnostics.Debug.WriteLine($"=== Login FAILURE ===");
                    ShowError("Invalid login attempt");
                    break;
            }
        }

        private string GetPatientIDFromUsersTable(string email)
        {
            string patientID = null;

            using (SqlConnection conn = new SqlConnection("Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true"))
            {
                string query = "SELECT Username FROM Users WHERE Password = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email.Trim());

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    patientID = result.ToString();
                }
            }

            return patientID;
        }


        private ApplicationUser FindUserByEmailDirect(string email)
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Id, Email, UserName FROM AspNetUsers WHERE Email = @Email";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email.Trim());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new ApplicationUser
                                {
                                    Id = reader["Id"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    UserName = reader["UserName"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== ERROR in FindUserByEmailDirect: {ex.Message} ===");
            }
            return null;
        }

        private void DebugAspNetUsersTable()
        {
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string debugQuery = "SELECT Id, Email, UserName FROM AspNetUsers";
                    using (SqlCommand debugCmd = new SqlCommand(debugQuery, conn))
                    using (SqlDataReader reader = debugCmd.ExecuteReader())
                    {
                        System.Diagnostics.Debug.WriteLine("=== ALL RECORDS IN AspNetUsers TABLE: ===");
                        while (reader.Read())
                        {
                            string id = reader["Id"]?.ToString() ?? "NULL";
                            string email = reader["Email"]?.ToString() ?? "NULL";
                            string username = reader["UserName"]?.ToString() ?? "NULL";
                            System.Diagnostics.Debug.WriteLine($"ID: {id}, Email: '{email}', UserName: '{username}'");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== ERROR reading AspNetUsers: {ex.Message} ===");
            }
        }

        private string GetParamedicIDByEmail(string email)
        {
            string paramedicID = "";
            string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    System.Diagnostics.Debug.WriteLine("=== Database connection SUCCESS ===");

                    string debugQuery = "SELECT Username, Password FROM Users";
                    using (SqlCommand debugCmd = new SqlCommand(debugQuery, conn))
                    using (SqlDataReader reader = debugCmd.ExecuteReader())
                    {
                        System.Diagnostics.Debug.WriteLine("=== ALL RECORDS IN USERS TABLE: ===");
                        while (reader.Read())
                        {
                            string username = reader["Username"]?.ToString() ?? "NULL";
                            string password = reader["Password"]?.ToString() ?? "NULL";
                            System.Diagnostics.Debug.WriteLine($"Username: {username}, Password: '{password}'");
                        }
                    }

                    string sql = "SELECT Username FROM Users WHERE Password = @Email";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email.Trim());

                        System.Diagnostics.Debug.WriteLine($"=== Searching for email: '{email.Trim()}' ===");

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            paramedicID = result.ToString();
                            System.Diagnostics.Debug.WriteLine($"=== FOUND paramedicID: {paramedicID} ===");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"=== NO MATCH found for email ===");

                            string sqlCaseInsensitive = "SELECT Username FROM Users WHERE LOWER(Password) = LOWER(@Email)";
                            using (SqlCommand cmd2 = new SqlCommand(sqlCaseInsensitive, conn))
                            {
                                cmd2.Parameters.AddWithValue("@Email", email.Trim());
                                object result2 = cmd2.ExecuteScalar();
                                if (result2 != null)
                                {
                                    paramedicID = result2.ToString();
                                    System.Diagnostics.Debug.WriteLine($"=== FOUND with case-insensitive: {paramedicID} ===");
                                }
                                else
                                {
                                    System.Diagnostics.Debug.WriteLine($"=== NO MATCH even with case-insensitive ===");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== DATABASE ERROR: {ex.Message} ===");
            }

            return paramedicID;
        }

        private void RedirectByRole(System.Collections.Generic.IList<string> roles)
        {
            if (roles.Contains("Manager"))
            {
                System.Diagnostics.Debug.WriteLine("=== Redirecting to MANAGER page ===");
                Response.Redirect("/ManagerPrivate/ManagerView/managerView.aspx");
            }
            else if (roles.Contains("Paramedic"))
            {
                System.Diagnostics.Debug.WriteLine("=== Redirecting to PARAMEDIC page ===");
                Response.Redirect("/Parameidc/Paramedic.aspx");
            }
            else if (roles.Contains("User"))
            {
                System.Diagnostics.Debug.WriteLine("=== Redirecting to USER page ===");
                Response.Redirect("/ReturningPatient.aspx");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("=== Redirecting to DEFAULT page ===");
                Response.Redirect("/Default.aspx");
            }
        }

        private void ShowError(string message)
        {
            FailureText.Text = message;
            ErrorMessage.Visible = true;
        }
   

    }
    
}
