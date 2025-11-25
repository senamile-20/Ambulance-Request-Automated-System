using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Owin;
using Bridget.Models;
using System.Data.SqlClient;
using Microsoft.Owin;
using Bridget.er24DSTableAdapters;
using System.Net.Mail;
using System.Net;

namespace Bridget.Account
{
    public partial class Register : Page
    {
        string connString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true;";

        string patientID = "";
        string totalAmount = "";
        string esID = "";
        string patientLocation = "";
        //string origin = "request";
        string paramedicID = "";
        string isMedAid;


        protected void CreateUser_Click(object sender, EventArgs e)
        {
            isMedAid = Request.QueryString["isMedAid"];
            string paramedicName = Request.QueryString["paramedicName"];
            string paramedicSurname = Request.QueryString["paramedicSurname"];
            string ambID = Request.QueryString["ambulanceID"];
            string eta = Request.QueryString["eta"];
            var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();
           
            String origin = Request.QueryString["origin"];

            if (string.IsNullOrEmpty(origin))
            {
                ErrorMessage.Text = "Origin parameter is missing.";
                return; // Stop execution if origin is not provided
            }

            if (origin == "Paramedic")
            {
                paramedicID = Request.QueryString["paramedicID"];

                var user = new ApplicationUser() { UserName = Email.Text, Email = Email.Text };

                IdentityResult result = manager.Create(user, Password.Text);

                if (result.Succeeded)
                {
                    // Insert into custom tables
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string query = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
                        string q2 = "INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES ((SELECT TOP 1 Id FROM AspNetUsers WHERE Email = @Email), 2)";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        SqlCommand cmd2 = new SqlCommand(q2, conn);

                        cmd.Parameters.AddWithValue("@Username", paramedicID);
                        cmd.Parameters.AddWithValue("@Password", Email.Text); // Email stored in Password column
                        cmd2.Parameters.AddWithValue("@Email", Email.Text); // Correct the parameter to use Email

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        cmd2.ExecuteNonQuery();
                        conn.Close();
                        SendEmail("Paramedic");
                    }

                    // Sign in the user
                    signInManager.SignIn(user, isPersistent: false, rememberBrowser: false);

                    Response.Redirect("~/ManagerPrivate/managerView/managerView.aspx");
                }
                else
                {
                    ErrorMessage.Text = result.Errors.FirstOrDefault();
                }
            }
            else if (origin == "request")
            {
                
                isMedAid = Request.QueryString["isMedAid"];
                patientID = Request.QueryString["patientID"];
               totalAmount = Request.QueryString["amountDue"];
               patientLocation = Request.QueryString["location"];
               esID = Request.QueryString["esID"];

               Console.WriteLine("1");
                var user2 = new ApplicationUser() { UserName = Email.Text, Email = Email.Text };
                Console.WriteLine("2");

                IdentityResult result2 = manager.Create(user2, Password.Text);
                Console.WriteLine("3");
                if (result2.Succeeded)
                {
                    // Insert into custom tables
                    Console.WriteLine("4");
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string query = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
                        string q2 = "INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES ((SELECT TOP 1 Id FROM AspNetUsers WHERE Email = @Email), 3)";
                        Console.WriteLine("5");
                        SqlCommand cmd = new SqlCommand(query, conn);
                        SqlCommand cmd2 = new SqlCommand(q2, conn);

                        cmd.Parameters.AddWithValue("@Username", patientID);
                        cmd.Parameters.AddWithValue("@Password", Email.Text); // Email stored in Password column
                        cmd2.Parameters.AddWithValue("@Email", Email.Text); // Correct the parameter to use Email

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        cmd2.ExecuteNonQuery();
                        conn.Close();
                        SendEmail("patient");
                    }
                    Console.WriteLine("6");
                    // Sign in the user
                    signInManager.SignIn(user2, isPersistent: false, rememberBrowser: false);
                    System.Diagnostics.Debug.WriteLine($"isMedAid value: '{isMedAid}'");
                    if (isMedAid == "true") {
                        System.Diagnostics.Debug.WriteLine($"paramedicName13: '{paramedicName}' ambulanceID13: {ambID} eta13: {eta}");
                        Response.Redirect($"~/Account/Map.aspx?paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={eta}&ambulanceID={ambID}&location={patientLocation}&esID={esID}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"paramedicName13: '{paramedicName}' ambulanceID13: {ambID} eta13: {eta}");
                        Response.Redirect($"~/Payment/Payment.aspx?origin=request&patientID={patientID}&esID={esID}&amountDue={totalAmount}&location={patientLocation}&paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={eta}&ambulanceID={ambID}");
                    }
                    
                }
                else
                {
                    ErrorMessage.Text = result2.Errors.FirstOrDefault();
                }
            }
            else
            {
                ErrorMessage.Text = "Invalid origin value.";
            }
        }


        protected void SendEmail(string recipient) {
            string paramedicName = Request.QueryString["paramedicName"];
            string paramedicSurname = Request.QueryString["paramedicSurname"];
            string ambID = Request.QueryString["ambulanceID"];
            string eta = Request.QueryString["eta"];
            totalAmount = Request.QueryString["amountDue"];
            patientLocation = Request.QueryString["location"];
            esID = Request.QueryString["esID"];

            string emailSubject = "";
            string emailMsg = "";
            if (recipient == "Paramedic") {
                emailSubject = "Welcome to ER24 — Your Registration is Complete";
                emailMsg = $"Hello {paramedicName},\r\n\r\nCongratulations! Your registration with ER24 has been successfully completed.\r\nWe are excited to welcome you to our network of dedicated emergency care professionals.\r\n\r\nAs part of ER24, you now have access to:\r\n\r\nUp-to-date emergency response information\r\n\r\nCommunication channels with dispatch and medical teams\r\n\r\nRelevant alerts, updates, and operational guidelines\r\n\r\nSupport from the broader ER24 medical community\r\n\r\nYour commitment to saving lives is deeply valued, and we are proud to have you as part of our team.\r\n\r\nIf you have any questions or require assistance, please feel free to contact us at any time.\r\n\r\nThank you for joining ER24 — and thank you for your continued dedication to patient care and emergency medical services.\r\n\r\n<br> Stay safe, **ER24 Team**";
            }
            else
            {
                emailSubject = "Your ER24 Ambulance Request – Response Details";
                emailMsg = $"Hello,\r\n\r\nYour emergency request has been received. An ER24 ambulance has been dispatched and is currently on the way to your location." +
                    $"\r\n\r\nResponse Details:\r\n\r\nParamedic: {paramedicName} {paramedicSurname}" +
                    $"\r\n\r\nEstimated Time of Arrival (ETA): {eta}\r\n\r\nAmbulance ID: {ambID}\r\n\r\nYour Reported Location: {patientLocation}\r\n\r\nEmergency Service Reference ID: {esID}" +
                    $"\r\n\r\nPlease remain where you are if it is safe to do so. Keep your phone nearby in case the paramedic team needs to contact you for additional information.\r\n\r\n" +
                    $"If your condition worsens or your location changes, please reply to this message or call emergency support immediately.\r\n\r\nHelp is on the way.\r\nER24 Emergency Medical Services";
            }
            string fromAddress = "nonsikelelobridget5@gmail.com";
            string fromPassword = "cznl brkv zcrf nhex"; // Use the 16-character app password that is obtained from your Google Security settings
            var smtpClient = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress, fromPassword)
            };
            using (var message = new MailMessage(fromAddress, Email.Text)
            {
                Subject = emailSubject,
                Body = emailMsg,
                IsBodyHtml = false 
            })
                try
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"Sending.....", true);
                    
                    smtpClient.Send(message);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"Email sent successfully.", true);
                    
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", ex.Message.ToString(), true); 
                }
        }
    }
}
