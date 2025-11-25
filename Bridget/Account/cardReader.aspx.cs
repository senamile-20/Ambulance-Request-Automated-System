using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.Account
{
    public partial class cardReader : System.Web.UI.Page
    {

       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Read the amount from the query string
                string amountDue = Request.QueryString["amountDue"];

                if (!string.IsNullOrEmpty(amountDue))
                {
                    string formattedAmount = Convert.ToDouble(amountDue).ToString("F2");

                    // Display amount on the main header
                    lblAmountDue.Text = formattedAmount;

                    // Also display the same amount in the confirmation modal
                    lblAmountConfirm.Text = formattedAmount;
                }
                else
                {
                    lblAmountDue.Text = "0.00";
                    lblAmountConfirm.Text = "0.00";
                }
            }

        }
    }
}