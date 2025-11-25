using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.ManagerPrivate.ManagerView
{
    public partial class ManagePayment : Page
    {
        private string connectionString = "Server=146.230.177.46;Database=PmbGrp1;User Id=PmbGrp1;Password=h9f28;TrustServerCertificate=true";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPayments();  // Load all payments initially
            }
        }

        private void LoadPayments()
        {
            string query = "SELECT * FROM payment";
            DataTable dt = GetFilteredData(query, null);
            paymentGridView.DataSource = dt;
            paymentGridView.DataBind();
        }

        protected void unpaidBtn_Click(object sender, EventArgs e)
        {
            FilterPayments("paymentStatus", "unpaid");
        }

        protected void paidBtn_Click(object sender, EventArgs e)
        {
            FilterPayments("paymentStatus", "paid");
        }

        protected void instalBtn_Click(object sender, EventArgs e)
        {
            FilterPayments("paymentType", "installment");
        }

        protected void cashBtn_Click(object sender, EventArgs e)
        {
            FilterPayments("paymentType", "cash");
        }

        protected void medBtn_Click(object sender, EventArgs e)
        {
            FilterPayments("paymentType", "medical aid");
        }

        private void FilterPayments(string column, string value)
        {
            string query = $"SELECT * FROM payment WHERE {column} = @value";
            DataTable dt = GetFilteredData(query, new SqlParameter("@value", value));
            paymentGridView.DataSource = dt;
            paymentGridView.DataBind();
        }

        private DataTable GetFilteredData(string query, SqlParameter parameter)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameter != null)
                    {
                        cmd.Parameters.Add(parameter);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        protected void backBtn_Click(object sender, EventArgs e)
        {
            // Change URL to your actual previous or dashboard page
            Response.Redirect("managerView.aspx");
        }

        /* protected void paymentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
         {
             if (e.CommandName == "ViewDetails")
             {
                 int rowIndex = Convert.ToInt32(e.CommandArgument);
                 // Using DataKeyNames to get the paymentID
                 string paymentID = paymentGridView.DataKeys[rowIndex].Value.ToString();

                 // Redirect or show details
                 Response.Redirect($"PaymentDetails.aspx?paymentID={paymentID}");
             }
         }*/


        protected void paymentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string paymentID = paymentGridView.DataKeys[rowIndex].Value.ToString();

                LoadEmergencyAndPatientDetails(paymentID);
            }
        }

        private void LoadEmergencyAndPatientDetails(string paymentID)
        {
            string query = @"
        SELECT 
            p.patientName,
            p.PatientSurname,
            e.emergencyType,
            e.location,
            e.date AS EmergencyDate,
            pay.paymentDate
        FROM payment pay
        INNER JOIN Emergency_Service e 
            ON pay.serviceID = e.serviceID
        INNER JOIN Patient p 
            ON e.patientID = p.patientID
        WHERE pay.paymentID = @paymentID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@paymentID", paymentID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtPatientName.Text = reader["patientName"].ToString();
                        txtPatientSurname.Text = reader["PatientSurname"].ToString();
                        txtEmergencyType.Text = reader["emergencyType"].ToString();
                        txtLocation.Text = reader["location"].ToString();

                        // Emergency date from Emergency_Service
                        DateTime emDate;
                        if (DateTime.TryParse(reader["EmergencyDate"].ToString(), out emDate))
                        {
                            txtDetailPaymentDate.Text = emDate.ToString("yyyy-MM-dd");
                        }

                        // Payment date
                        DateTime payDate;
                        if (DateTime.TryParse(reader["paymentDate"].ToString(), out payDate))
                        {
                            txtDetailPaymentDate.Text = payDate.ToString("yyyy-MM-dd");
                        }
                    }
                }
            }
        }




        protected void paymentGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Example: format paymentDate
                object dateObj = DataBinder.Eval(e.Row.DataItem, "paymentDate");
                if (dateObj != null && DateTime.TryParse(dateObj.ToString(), out DateTime dateVal))
                {
                    e.Row.Cells[8].Text = dateVal.ToString("yyyy-MM-dd");
                }
            }
        }
    }
}
