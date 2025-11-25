<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageES.aspx.cs" Inherits="Bridget.ManagerView.ManageES" MasterPageFile="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container py-4">
        <!-- Header -->
        <div class="text-center mb-4">
            <h2 class="fw-bold text-primary">🚑 Manage Emergency Services</h2>
            <p class="text-muted">Monitor and manage ongoing, pending, and completed emergency service requests.</p>
        </div>
        <div class="mb-3">
            <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
        </div>

        <!-- Search Section -->
        <div class="card shadow-sm border-0 mb-4">
            <div class="card-body bg-light">
                <div class="row g-3 align-items-center">
                    <div class="col-md-3">
                        <asp:DropDownList ID="ddlSearchStatus" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select Status --" Value="" />
                            <asp:ListItem Text="Pending" Value="Pending" />
                            <asp:ListItem Text="Completed" Value="Completed" />
                        </asp:DropDownList>

                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtSearchPatientID" runat="server" CssClass="form-control" placeholder="Search by Patient ID" />
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtSearchAmbulanceID" runat="server" CssClass="form-control" placeholder="Search by Ambulance ID" />
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtSearchServiceID" runat="server" CssClass="form-control" placeholder="Search by Service ID" />
                    </div>
                </div>

                <div class="text-center mt-3">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary px-4 me-2" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary px-4" OnClick="btnReset_Click" />
                </div>
            </div>
        </div>

        <!-- Emergency Services Table -->
        <div class="card shadow-lg border-0">
            <div class="card-header bg-primary text-white fw-bold">
                Emergency Service Records
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="GridViewES" runat="server" AutoGenerateColumns="False"
    CssClass="table table-hover table-striped align-middle text-center"
    DataKeyNames="serviceID" AllowPaging="True" PageSize="10"
    OnPageIndexChanging="GridViewES_PageIndexChanging"
    OnSelectedIndexChanged="GridViewES_SelectedIndexChanged">
    <Columns>
        <asp:BoundField DataField="serviceID" HeaderText="Service ID" ReadOnly="True" />
        <asp:BoundField DataField="patientID" HeaderText="Patient ID" />
        <asp:BoundField DataField="location" HeaderText="Location" />
        <asp:BoundField DataField="serviceType" HeaderText="Service Type" />
        <asp:BoundField DataField="emergencyType" HeaderText="Emergency Type" />
        <asp:BoundField DataField="priority" HeaderText="Priority" />
        <asp:BoundField DataField="ambulanceID" HeaderText="Ambulance ID" />
        <asp:BoundField DataField="date" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
        <asp:BoundField DataField="totalAmount" HeaderText="Total (R)" DataFormatString="{0:C}" />
        <asp:BoundField DataField="EmergencyStatus" HeaderText="Status" />
        <asp:CommandField ShowSelectButton="True" ButtonType="Button" SelectText="👨‍⚕️ View Paramedic" 
            ControlStyle-CssClass="btn btn-sm btn-success" />
    </Columns>
    <HeaderStyle CssClass="table-primary" />
    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Center" />
</asp:GridView>
            </div>
        </div>
        <!-- Paramedic Details Panel -->
        <asp:Panel ID="pnlParamedicDetails" runat="server" CssClass="card shadow-lg border-0 mt-4" Visible="false">
            <div class="card-header bg-success text-white fw-bold d-flex justify-content-between align-items-center">
                <span>👨‍⚕️ Paramedic Details</span>
                <asp:Button ID="btnClosePanel" runat="server" Text="✕ Close" 
                    CssClass="btn btn-sm btn-outline-light" OnClick="btnClosePanel_Click" />
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <h5 class="text-primary">Personal Information</h5>
                        <div class="mb-3">
                            <label class="fw-bold">Name:</label>
                            <asp:Label ID="lblParamedicName" runat="server" CssClass="ms-2 text-dark" Text="N/A" />
                        </div>
                       
                        <div class="mb-3">
                            <label class="fw-bold">Contact Number:</label>
                            <asp:Label ID="lblContactNumber" runat="server" CssClass="ms-2 text-dark" Text="N/A" />
                        </div>
                        <div class="mb-3">
                            <label class="fw-bold">Email:</label>
                            <asp:Label ID="lblEmail" runat="server" CssClass="ms-2 text-dark" Text="N/A" />
                        </div>
                    </div>
                    <div class="col-md-6">
                        <h5 class="text-primary">Professional Details</h5>
                        <div class="mb-3">
                            <label class="fw-bold">Paramedic ID:</label>
                            <asp:Label ID="lblEmployeeID" runat="server" CssClass="ms-2 text-dark" Text="N/A" />
                        </div>
                        <div class="mb-3">
                            <label class="fw-bold">Qualification:</label>
                            <asp:Label ID="lblQualification" runat="server" CssClass="ms-2 text-dark" Text="N/A" />
                        </div>
                        
                        <div class="mb-3">
                            <label class="fw-bold">Current Status:</label>
                            <asp:Label ID="lblCurrentStatus" runat="server" CssClass="ms-2 badge bg-info" Text="N/A" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <script type="text/javascript">
            function doubleClickRow(serviceID) {
                __doPostBack('DoubleClickRow', serviceID);
            }

            // Prevent double-click event when typing in search fields
            document.addEventListener('DOMContentLoaded', function () {
                var searchInputs = document.querySelectorAll('#<%= ddlSearchStatus.ClientID %>, #<%= txtSearchPatientID.ClientID %>, #<%= txtSearchAmbulanceID.ClientID %>, #<%= txtSearchServiceID.ClientID %>');

        searchInputs.forEach(function (input) {
            input.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.stopPropagation();
                }
            });

            input.addEventListener('dblclick', function (e) {
                e.stopPropagation();
            });
        });
    });
        </script>
        <!-- Status Message -->
        <div class="mt-3 text-center">
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-semibold"></asp:Label>
        </div>
    </div>

</asp:Content>
