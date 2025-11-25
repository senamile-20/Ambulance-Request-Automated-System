using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Bridget.Account
{
    public partial class Map : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               



                    string patientLocation = Request.QueryString["location"];
                    string emergencyID = Request.QueryString["esID"];
                    string paramedicName = Request.QueryString["paramedicName"];
                    string paramedicSurname = Request.QueryString["paramedicSurname"];
                    string ambID = Request.QueryString["ambulanceID"];
                    string eta = Request.QueryString["eta"];

                    System.Diagnostics.Debug.WriteLine($"paramedicName2: '{paramedicName}' ambulanceID: {ambID} eta2: {eta}");

                    lblPatientLocationHidden.Text = patientLocation;
                  


                    lblEmergencyID.Text = emergencyID;
                    lblParamedicName.Text = paramedicName + " " + paramedicSurname;
                    lblAmbulanceID.Text = ambID;
                    lblETA.Text = eta + " minutes";

                    // Patient address for JS
                    lblPatientLocationHidden.Text = patientLocation;
                    
               
            }
        }

       
    }
}