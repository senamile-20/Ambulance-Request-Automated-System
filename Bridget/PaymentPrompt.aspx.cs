using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Bridget.Account;

namespace Bridget
{
    public partial class PaymentPrompt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        string connectionString = ConfigurationManager.ConnectionStrings["ER24Connection"].ConnectionString;

        protected void btnCheckEmergency_Click(object sender, EventArgs e)
        {
            string emergencyID = txtEmergencyID.Text.Trim();

            if (string.IsNullOrEmpty(emergencyID))
            {
                lblMessage.Text = "Please enter a valid Emergency ID.";
                return;
            }

            DataTable paymentsTable = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT serviceID, numberOfInstallments, paymentStatus 
                                 FROM dbo.payment 
                                 WHERE serviceID = @EmergencyID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@EmergencyID", emergencyID);

                da.Fill(paymentsTable);
            }

            if (paymentsTable.Rows.Count == 0)
            {
                lblMessage.Text = "No payments found for this Emergency ID.";
                return;
            }

            // Use LINQ on DataTable (like your Windows Forms code)
            var lastRowForService = paymentsTable.AsEnumerable()
                .Where(row => string.Equals((row.Field<string>("serviceID") ?? "").Trim(),
                                            emergencyID, StringComparison.OrdinalIgnoreCase))
                .OrderBy(row => row.Field<int>("numberOfInstallments"))
                .FirstOrDefault();

            if (lastRowForService == null ||
                !string.Equals(lastRowForService.Field<string>("paymentStatus") ?? "",
                               "unpaid", StringComparison.OrdinalIgnoreCase))
            {
                lblMessage.Text = "All installments already paid for this service ID.";
                return;
            }

            // Redirect to payment page if unpaid installment found
            Payment p = new Payment();
            p.ShowPaymentOptions = false;
            Response.Redirect($"~/Account/Payment.aspx?esID={emergencyID}&origin=prompt");

        }
    }
}