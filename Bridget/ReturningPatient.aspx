<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReturningPatient.aspx.cs" Inherits="Bridget.ReturningPatient" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

     <style>
    /* Styling for the Update button */
    .btn-update {
        background-color: #007bff; /* Blue background */
        color: white; /* White text */
        padding: 12px 24px; /* Padding inside the button */
        font-size: 16px; /* Font size */
        border: none; /* No default border */
        border-radius: 5px; /* Rounded corners */
        cursor: pointer; /* Shows pointer on hover */
        transition: background-color 0.3s ease, transform 0.3s ease; /* Smooth transitions */
    }

    /* Hover effect for Update button */
    .btn-update:hover {
        background-color: #0056b3; /* Darker blue on hover */
        transform: scale(1.05); /* Slightly enlarge the button on hover */
    }

    /* Focus effect for better accessibility (when the button is clicked or focused) */
    .btn-update:focus {
        outline: none; /* Removes the default focus outline */
        box-shadow: 0 0 0 4px rgba(0, 123, 255, 0.5); /* Adds a blue outline when focused */
    }

    /* Active effect for when the button is clicked */
    .btn-update:active {
        background-color: #004085; /* Even darker blue when clicked */
        transform: scale(0.98); /* Shrinks the button slightly on click */
    }

    /* Container to align buttons side by side */
    .button-container {
        display: flex;
        gap: 10px; /* Space between buttons */
        justify-content: center; /* Center buttons horizontally */
        margin-top: 20px; /* Adds space above the buttons */
    }


            /* Custom blue button */
    .btn-blue {
        background-color: #007bff; /* Blue background */
        color: white; /* White text */
        padding: 10px 20px; /* Padding inside the button */
        font-size: 16px; /* Font size */
        border: none; /* No default border */
        border-radius: 5px; /* Rounded corners */
        cursor: pointer; /* Pointer on hover */
        transition: background-color 0.3s ease; /* Smooth transition on hover */
    }

    /* Hover effect */
    .btn-blue:hover {
        background-color: #0056b3; /* Darker blue on hover */
    }

    .logout-btn {
    background-color: red;
    color: white;
    padding: 6px 14px;  /* short button */
    border: none;
    border-radius: 12px; /* rounded */
    cursor: pointer;
    font-size: 14px;
    width: auto; /* prevents long stretching */
}



</style>
    <div class="container mt-5">
        <div class="card shadow-lg">
            <div class="card-header bg-danger text-white">
                <h4 class="mb-0">🚑 Patient Dashboard</h4>
            </div>
            <div class="card-body">
                <!-- Patient Information and Request Ambulance Sections - Using Bootstrap Grid System -->
                <div class="row">
                    <!-- Left Column for Patient Information -->
                    <div class="col-md-6">
                        <h5>Patient Information</h5>
                        <div class="mb-3">
                            <asp:Label ID="lblName" runat="server" CssClass="form-label" Text="Patient Name:" AssociatedControlID="txtName" />
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Text="John" ReadOnly="True" />
                        </div>
                        <div class="mb-3">
                            <asp:Label ID="lblSurname" runat="server" CssClass="form-label" Text="Patient Surname:" AssociatedControlID="txtSurname" />
                            <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" Text="Doe" ReadOnly="True" />
                        </div>
                        <div class="mb-3">
                            <asp:Label ID="lblPhone" runat="server" CssClass="form-label" Text="Phone Number:" AssociatedControlID="txtPhone" />
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" Text="0821234567" ReadOnly="True" />
                        </div>
                        <div class="mb-3">
                            <asp:Label ID="emaillbl" runat="server" CssClass="form-label" Text="Email Address:" AssociatedControlID="emailtxt" />
                            <asp:TextBox ID="emailtxt" runat="server" CssClass="form-control" Text="sena@gmail.com" ReadOnly="True" />
                            <asp:Label ID="lblupdateMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label>

                        </div>

                        <!-- Edit button to allow users to update details -->
                          <div class="mb-3 button-container">
                            <asp:Button ID="btnEditDetails" runat="server" Text="Edit Details" CssClass="btn btn-warning" OnClick="btnEditDetails_Click" />
                            <asp:Button ID="updateBtn" runat="server" OnClick="Button1_Click" Text="Update details" CssClass="btn btn-blue" />
                        </div>
                    </div>

                    <!-- Right Column for Ambulance Request -->
                    <div class="col-md-6">
                        <h5>Request Ambulance</h5>
                        <div class="mb-3">
                            <asp:Label ID="lblLocation" runat="server" CssClass="form-label" Text="Location:" AssociatedControlID="txtLocation" />
                            <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="Enter location" />
                        </div>

                        <div class="mb-3">
                            <asp:Label ID="lblEmergencyType" runat="server" CssClass="form-label" Text="Emergency Type:" />
                            <asp:TextBox ID="txtEmerg" runat="server" CssClass="form-control" placeholder="e.g. Heart attack, accident" />
                        </div>
                        <!-- Medical Aid -->
                        <div class="mb-3">
                            <asp:Label ID="lblMedAid" runat="server" CssClass="form-label" Text="Medical Aid:" AssociatedControlID="ddlMedAidProviders" />
                            <asp:DropDownList ID="ddlMedAidProviders" runat="server" CssClass="form-select" />
                        </div>

                        <!-- Submit Button for Requesting Ambulance -->
                        <div class="d-grid mt-4">
                            <asp:Button ID="btnRequestAmbulance" runat="server" Text="Request Ambulance" CssClass="btn btn-danger btn-lg" OnClientClick="return confirm('Do you want to proceed with this request?');" OnClick="btnRequestAmbulance_Click" />
                        </div>
                                   <div>
                  <asp:Label ID="NoAmbulanceMessage" runat="server" CssClass="alert alert-danger d-block" Visible="false">
                        <div class="mb-2">
                            <i class="fas fa-exclamation-triangle"></i> No ambulance is available. Please call Netcare for more help:
                        </div>
                        <div class="mb-2">
                            <strong>When real life becomes a real emergency, count on Netcare 911.</strong>
                        </div>
                        <div class="mb-1">
                            <i class="fas fa-phone"></i> Tel: +27 11 301 0000
                        </div>
                    </asp:Label>
                    </div>
                </div>
                <div class="mb-3">
                    <asp:Button ID="viewPayBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Manage Payments" OnClick="viewPayBtn_Click" />
                </div>
                <!-- Below: Previous Ambulance Requests and Pending Payments -->
                <div class="mt-4">
                    <h5>Previous Ambulance Requests</h5>
                    <asp:GridView ID="gvPreviousRequests" runat="server" CssClass="table table-striped" AutoGenerateColumns="True" />

                    <h5 class="mt-4">Pending Payments</h5>
                    <asp:GridView ID="gvPendingPayments" runat="server" CssClass="table table-striped" AutoGenerateColumns="True" />
                </div>

                    <div>
                <asp:Button 
                    ID="Button1" 
                    runat="server" 
                    Text="Log Out" 
                    OnClick="Button1_Click1" 
                    CssClass="logout-btn" />
            </div>


                <!-- Message -->
                <div class="mt-3">
                    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" CssClass="fw-bold" />
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
