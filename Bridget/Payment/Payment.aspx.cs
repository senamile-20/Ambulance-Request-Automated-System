using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Bridget.Account
{
    public partial class Payment : System.Web.UI.Page
    {
        string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";
        string patientID;
        string esID;
        double amountDue = 0;
        string patientLocation;
        string paramedicName;
        string paramedicSurname;
        string ambID;
        string eta;

        public bool ShowPaymentOptions { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            patientID = Request.QueryString["patientID"];
            
            esID = Request.QueryString["esID"];
            //esID = "ES193";
            string origin = Request.QueryString["origin"];
            
            btnPayCurrent.Visible = false;
            string amount = Request.QueryString["amountDue"];
            patientLocation = Request.QueryString["location"];
            paramedicName = Request.QueryString["paramedicName"];
            paramedicSurname = Request.QueryString["paramedicSurname"];
            ambID = Request.QueryString["ambulanceID"];
            eta = Request.QueryString["eta"];

            this.amountDue = Convert.ToDouble(amount);
            if (!IsPostBack && !string.IsNullOrEmpty(patientID) )
            {
                if (origin == "request")
                {
                    paymentSelection.Visible = true; // show payment type selection if no emergencyID
                    rblPaymentType.Visible = true;
                    lblCurrentDue.Text = $"Please select the desired payment option to pay the amount of R{amountDue}";
                    lblCurrentDue.Visible = true;
                    btnPayCurrent.Visible = false;
                }
                else
                {
                    // hide options for returning users
                    paymentSelection.Visible = false;
                    installmentOptions.Visible = false;
                    cashPaymentDiv.Visible = false;
                    btnPayCurrent.Visible = true;
                    LoadPayments();
                    LoadCurrentInstallment();
                }
                LoadPayments();


            }
        }

        public void setAmountDue(double amountDue)
        {
            this.amountDue = amountDue;
           
        }
        private string GetLastPaymentID(SqlConnection con)
        {
            // Extract the numeric part and get the max
            string query = @"SELECT TOP 1 paymentID 
                     FROM dbo.payment
                     ORDER BY CAST(SUBSTRING(paymentID, 3, LEN(paymentID)) AS INT) DESC";

            SqlCommand cmd2 = new SqlCommand(query, con);
            object result2 = cmd2.ExecuteScalar();

            if (result2 == null)
                return "PM000"; // No payments yet

            return result2.ToString();
        }

        private string GenerateNewPaymentID(SqlConnection con)
        {
            string lastID = GetLastPaymentID(con);
            int nextNum = int.Parse(lastID.Substring(2)) + 1;
            return "PM" + nextNum.ToString("D3");
        }

        private void LoadCurrentInstallment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 p.numberOfInstallments
                                    FROM dbo.payment p
                                    INNER JOIN dbo.Emergency_Service es ON p.serviceID = es.serviceID
                                    WHERE es.patientID = @PatientID
                                    ORDER BY CAST(SUBSTRING(p.paymentID, 3, LEN(p.paymentID)) AS INT) DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PatientID", patientID);
                con.Open();

                object result = cmd.ExecuteScalar();
                
                int remaining = 0;
                string lblText = "";

                if (result != null)
                {
                    remaining = Convert.ToInt32(result);

                    if (remaining > 0)
                    {
                        lblCurrentDue.Text = $"Remaining installments: {remaining}";
                        lblText += $"Remaining installments: {remaining}<br/>";
                        btnPayCurrent.Visible = true;
                    }
                    else
                    {
                        lblCurrentDue.Text = "All installments completed for this Emergency ID.";
                        btnPayCurrent.Visible = false;
                    }
                }

                // 2️⃣ Get all previous payments for this emergency
                string queryHistory = @"SELECT TOP 1 paymentDate, installmentAmount, outstandingBalance
                                FROM dbo.payment p
                                    INNER JOIN dbo.Emergency_Service es ON p.serviceID = es.serviceID
                                    WHERE es.patientID = @PatientID
                                ORDER BY CAST(SUBSTRING(paymentID,3,LEN(paymentID)) AS INT) DESC";

                SqlCommand cmdHistory = new SqlCommand(queryHistory, con);
                cmdHistory.Parameters.AddWithValue("@PatientID", patientID);

                SqlDataReader reader = cmdHistory.ExecuteReader();

                if (reader.HasRows)
                {
                    lblText += "<strong>Previous Payments:</strong><br/>";
                    while (reader.Read())
                    {
                        DateTime date = Convert.ToDateTime(reader["paymentDate"]);
                        decimal installment = Convert.ToDecimal(reader["installmentAmount"]);
                        decimal balance = Convert.ToDecimal(reader["outstandingBalance"]);

                        lblText += $"Date: {date:yyyy-MM-dd}, Payment: {installment:C}, Outstanding: {balance:C}<br/>";
                    }
                }
                else
                {
                    lblText += "No previous payments found.";
                }

                reader.Close();

                // Update the label
                lblCurrentDue.Text = lblText;
                con.Close();
            }
            
        }
        private void LoadPayments()
        {
            patientID = Request.QueryString["patientID"];
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"SELECT paymentID, paymentType, installmentAmount, paymentDate, paymentStatus
                                FROM dbo.payment p
                                INNER JOIN dbo.Emergency_Service es ON p.serviceID = es.serviceID
                                WHERE es.patientID = @PatientID
                                 ORDER BY paymentDate ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PatientID", patientID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataColumn col in dt.Columns)
                {
                    System.Diagnostics.Debug.WriteLine(col.ColumnName);
                }
                con.Close();
            }

            gvPayments.DataSource = dt;
            gvPayments.DataBind();

            
        }

        protected void btnPayCash_Click(object sender, EventArgs e)
        {

             using (SqlConnection con = new SqlConnection(connectionString))
             {
                con.Open();
                string newPaymentID = GenerateNewPaymentID(con);
                string query = @"INSERT INTO dbo.payment (paymentID, serviceID, paymentType, outstandingBalance, paymentFrequency, installmentAmount, is_installment, numberOfInstallments, paymentDate, paymentStatus)
                                       VALUES (@PaymentID, @ServiceID, 'cash', 0, NULL, 0, 'False', NULL, GETDATE(), 'paid')";

                 SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PaymentID", newPaymentID);
                cmd.Parameters.AddWithValue("@ServiceID", esID); // Replace with real serviceID

                 
                 cmd.ExecuteNonQuery();
                con.Close();
             }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", $"alert('Cash payment successful!');", true);
            lblMessage.Text = "Cash payment successful!";
             LoadPayments();
            
            Response.Redirect($"~/Account/Map.aspx?paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={eta}&ambulanceID={ambID}&location={patientLocation}&esID={esID}");
            System.Diagnostics.Debug.WriteLine($"paramedicName12: '{paramedicName}' ambulanceID12: {ambID} eta12: {eta}");
            lblMessage.Text = "Cash payment successful!";
           // LoadPayments();
        }

        protected void btnConfirmInstallment_Click(object sender, EventArgs e)
        {
            // Get the selected frequency
            string frequency = ddlFrequency.SelectedValue;

            if (ddlFrequency.SelectedItem == null)
            {
                //MessageBox.Show("Please select a payment frequency.");
                return;
            }

            decimal totalAmount = Convert.ToDecimal(amountDue);
           // string frequency = cmbFrequency.SelectedItem.ToString();
            int numberOfInstallments = 0;
            // int daysBetween = 0;

            switch (frequency)
            {
                case "Weekly":
                    numberOfInstallments = 4;
                    //  daysBetween = 7;
                    break;
                case "Bi-weekly":
                    numberOfInstallments = 2;
                    //  daysBetween = 14;
                    break;
                case "Monthly":
                    numberOfInstallments = 1;
                    //  daysBetween = 30;
                    break;
            }

            decimal amountPerInstallment = totalAmount / numberOfInstallments;
            DateTime firstDueDate = DateTime.Today.AddDays(7);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();               
                string paymentID = GenerateNewPaymentID(con);
                string query = @"INSERT INTO Payment 
                                 (paymentID, serviceID, paymentType, outstandingBalance, paymentFrequency, installmentAmount, is_installment,   
                                    numberOfInstallments, paymentDate, paymentStatus)
                                 VALUES  (@paymentID, @ServiceID, 'installment',  @Outstanding, 
                                         @Frequency, @Installment, 'True', @NumInstallments, GETDATE(), 'unpaid')";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@paymentID", paymentID);
                cmd.Parameters.AddWithValue("@ServiceID", esID); 
                cmd.Parameters.AddWithValue("@Outstanding", amountDue);
                cmd.Parameters.AddWithValue("@Installment", amountPerInstallment);
                cmd.Parameters.AddWithValue("@Frequency", frequency);
                cmd.Parameters.AddWithValue("@NumInstallments", numberOfInstallments);

                
                cmd.ExecuteNonQuery();
                con.Close();
            }

            lblMessage.Text = $"Installment plan ({frequency}) created!";
            LoadPayments();
            System.Diagnostics.Debug.WriteLine($"paramedicName11: '{paramedicName}' ambulanceID11: {ambID} eta11: {eta}");
            Response.Redirect($"~/Account/Map.aspx?paramedicName={paramedicName}&paramedicSurname={paramedicSurname}&eta={eta}&ambulanceID={ambID}&location={patientLocation}&esID={esID}");
        }

        protected void btnPayPending_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnPayCurrent_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Get the latest numberOfInstallments for this service
                string selectQuery = @"SELECT TOP 1 numberOfInstallments, es.serviceID, outstandingBalance, paymentFrequency, installmentAmount 
                                        FROM dbo.payment p
                                        INNER JOIN dbo.Emergency_Service es ON p.serviceID = es.serviceID
                                        WHERE es.patientID = @PatientID
                                        ORDER BY CAST(SUBSTRING(p.paymentID,3,LEN(paymentID)) AS INT) DESC";

                SqlCommand cmdSelect = new SqlCommand(selectQuery, con);
                cmdSelect.Parameters.AddWithValue("@PatientID", patientID);

                object result = cmdSelect.ExecuteScalar();

                using (SqlDataReader reader = cmdSelect.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int remainingInstallments = Convert.ToInt32(reader["numberOfInstallments"]);
                        string latestServiceID = reader["serviceID"].ToString();
                        decimal outstanding = Convert.ToDecimal(reader["outstandingBalance"]);
                        string paymentFrequency = reader["paymentFrequency"].ToString();
                        decimal installmentAmount = Convert.ToDecimal(reader["installmentAmount"]);
                        System.Diagnostics.Debug.WriteLine($"remainingInstallments value: '{remainingInstallments}'");
                        reader.Close();
                        if (remainingInstallments > 0)
                        {
                            // Decrement for the new payment row
                            int newRemaining = remainingInstallments - 1;
                            decimal newOustanding = outstanding - installmentAmount;
                            string newPaymentID = GenerateNewPaymentID(con);
                            System.Diagnostics.Debug.WriteLine($"new remaining value: '{newRemaining}'");
                            System.Diagnostics.Debug.WriteLine($"newOustanding value: '{newOustanding}'");
                            // Insert new row using the latestServiceID
                            string insertQuery = @"INSERT INTO dbo.payment (paymentID, serviceID,paymentType,outstandingBalance,paymentFrequency,installmentAmount,is_installment ,numberOfInstallments, paymentDate,paymentStatus)
                           VALUES (@PaymentID, @ServiceID, 'installment',@outstanding,@paymentFrequency,@installmentAmount,'True',@Remaining, GETDATE(),@status)";

                            SqlCommand cmdInsert = new SqlCommand(insertQuery, con);
                            cmdInsert.Parameters.AddWithValue("@PaymentID", newPaymentID);
                            cmdInsert.Parameters.AddWithValue("@ServiceID", latestServiceID);
                            cmdInsert.Parameters.AddWithValue("@outstanding", newOustanding);
                            cmdInsert.Parameters.AddWithValue("@paymentFrequency", paymentFrequency);
                            cmdInsert.Parameters.AddWithValue("@installmentAmount", installmentAmount);
                            cmdInsert.Parameters.AddWithValue("@Remaining", newRemaining);
                            if (newRemaining > 0) {
                                cmdInsert.Parameters.AddWithValue("@status", "unpaid");
                            }
                            else {
                                cmdInsert.Parameters.AddWithValue("@status", "paid");
                            }
                                cmdInsert.ExecuteNonQuery();

                            lblMessage.Text = "Installment paid successfully!";
                        }
                        else
                        {
                            lblMessage.Text = "No remaining installments to pay.";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "No pending emergency found for this patient.";
                    }
                }
                con.Close();
            }

            LoadPayments();
            LoadCurrentInstallment();
        }


        protected void rblPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            


            string selected = rblPaymentType.SelectedValue;

            if (selected == "Cash")
            {
                cashPaymentDiv.Style["display"] = "block";
                installmentOptions.Style["display"] = "none";
                btnPayCash.Visible = true;
            }
            else if (selected == "Card Payment")
            {
                // Hide other sections
                cashPaymentDiv.Style["display"] = "none";
                installmentOptions.Style["display"] = "none";

                Response.Redirect($"~/Account/cardReader.aspx?esID={esID}&amountDue={amountDue}");
            }
            else
            {
                // Default fallback
                cashPaymentDiv.Style["display"] = "none";
                installmentOptions.Style["display"] = "block";
                btnPayCash.Visible = false;
            }
        }

        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("/ReturningPatient.aspx");
        }
    }
}