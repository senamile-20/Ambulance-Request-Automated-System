<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ER24Dashboard.aspx.cs" Inherits="Bridget.ManagerPrivate.ManagerView.ER24Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  

<div class="container-fluid mt-4">
    <h2 class="text-center text-danger mb-4">🚑 ER24 Emergency Services Dashboard</h2>
    
    <!-- Summary Cards -->
    <div class="row mb-4">
        <div class="col-md-3">
            <div class="card border-danger text-center shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-danger">Total Emergencies</h5>
                    <h2 class="text-danger"><asp:Label ID="lblTotalEmergencies" runat="server" Text="103"></asp:Label></h2>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-warning text-center shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-warning">Total Revenue</h5>
                    <h2 class="text-warning">R<asp:Label ID="lblTotalRevenue" runat="server" Text="75.82"></asp:Label>K</h2>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-info text-center shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-info">Active Paramedics</h5>
                    <h2 class="text-info"><asp:Label ID="lblActiveParamedics" runat="server" Text="15"></asp:Label></h2>
                </div>
            </div>
        </div>
        
    </div>
      <div class="mb-3">
      <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
  </div>
    <!-- Filter Controls -->
    <div class="card shadow-sm mb-4">
        <div class="card-header bg-light">
            <h6 class="mb-0">📊 Filter Dashboard Data</h6>
        </div>
        <div class="card-body">
            <div class="row">
                <div class="col-md-3">
                    <asp:Label Text="Year:" runat="server" CssClass="form-label" />
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterData">
                        <asp:ListItem Text="All Years" Value=""></asp:ListItem>
                        <asp:ListItem Text="2025" Value="2025" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="2024" Value="2024"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Quarter:" runat="server" CssClass="form-label" />
                    <asp:DropDownList ID="ddlQuarter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterData">
                        <asp:ListItem Text="All Quarters" Value=""></asp:ListItem>
                        <asp:ListItem Text="Q1" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Q2" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Q3" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Q4" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Month:" runat="server" CssClass="form-label" />
                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterData">
                        <asp:ListItem Text="All Months" Value=""></asp:ListItem>
                        <asp:ListItem Text="January" Value="1"></asp:ListItem>
                        <asp:ListItem Text="February" Value="2"></asp:ListItem>
                        <asp:ListItem Text="March" Value="3"></asp:ListItem>
                        <asp:ListItem Text="April" Value="4"></asp:ListItem>
                        <asp:ListItem Text="May" Value="5"></asp:ListItem>
                        <asp:ListItem Text="June" Value="6"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Ambulance Type:" runat="server" CssClass="form-label" />
                    <asp:DropDownList ID="ddlAmbulanceType" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterData">
                        <asp:ListItem Text="All Types" Value=""></asp:ListItem>
                        <asp:ListItem Text="ALS"></asp:ListItem>
                        <asp:ListItem Text="BLS"></asp:ListItem>
                        <asp:ListItem Text="ILS"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <div class="row mb-4">

    <!-- Report 1: Emergencies by Type -->
    <div class="col-md-6">
        <div class="card shadow-sm h-100">
            <div class="card-header bg-light d-flex justify-content-between align-items-center">
                <h6 class="mb-0">🩺 Emergencies by Type</h6>
                <asp:Button ID="btnExportEmergencies" runat="server" Text="Export" 
                    CssClass="btn btn-sm btn-outline-primary" OnClick="btnExportEmergencies_Click" />
            </div>
            <div class="card-body">
                <div style="max-height: 400px; overflow-y: auto;">
                    <asp:GridView ID="gvEmergenciesByType" runat="server"
                        CssClass="table table-sm table-bordered table-hover"
                        AutoGenerateColumns="False"
                        EmptyDataText="No emergency type data available">
                        <Columns>
                            <asp:BoundField DataField="EmergencyType" HeaderText="Emergency Type" />
                            <asp:BoundField DataField="Count" HeaderText="Number of Cases" />
                            <asp:BoundField DataField="Percentage" HeaderText="Percentage" DataFormatString="{0:P2}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>


    <!-- Report 3: Medical Aid Analysis -->
    <div class="col-md-6">
        <div class="card shadow-sm h-100">
            <div class="card-header bg-light">
                <h6 class="mb-0">🏥 Patients by Medical Aid</h6>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvMedicalAid" runat="server"
                    CssClass="table table-sm table-bordered table-hover"
                    AutoGenerateColumns="False"
                    EmptyDataText="No medical aid data available">
                    <Columns>
                        <asp:BoundField DataField="MedicalAidName" HeaderText="Medical Aid" />
                        <asp:BoundField DataField="PatientCount" HeaderText="Number of Patients" />
                        <asp:BoundField DataField="Percentage" HeaderText="Market Share" DataFormatString="{0:P2}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

</div>


    <!-- Report 5: Ambulance vs Priority -->
    <div class="row mb-4">
        <div class="col-md-12">
            <div class="card shadow-sm">
                <div class="card-header bg-light">
                    <h6 class="mb-0">🚑 Ambulance Type vs Emergency Priority</h6>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvAmbulancePriority" runat="server"
                        CssClass="table table-bordered table-hover"
                        AutoGenerateColumns="True"
                        EmptyDataText="No ambulance priority data available">
                        <HeaderStyle CssClass="table-primary" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <!-- Report 6: Location Analysis -->
    <div class="row">
        <div class="col-md-12">
            <div class="card shadow-sm">
                <div class="card-header bg-light d-flex justify-content-between align-items-center">
                    <h6 class="mb-0">📍 Ambulance Request Frequency by Location</h6>
                    <asp:TextBox ID="txtSearchLocation" runat="server" CssClass="form-control form-control-sm" 
                        placeholder="Search locations..." AutoPostBack="true" OnTextChanged="FilterData"></asp:TextBox>
                </div>
                <div class="card-body">
                    <div style="max-height: 300px; overflow-y: auto;">
                        <asp:GridView ID="gvLocations" runat="server"
                            CssClass="table table-sm table-bordered table-hover"
                            AutoGenerateColumns="False"
                            EmptyDataText="No location data available">
                            <Columns>
                                <asp:BoundField DataField="Location" HeaderText="Location" />
                                <asp:BoundField DataField="RequestCount" HeaderText="Number of Requests" />
                               
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
    <div style="text-align: center; margin-top: 10%;">
   <iframe title="ER24 REPORT Final Senz Presentation 01 september" width="600" height="403.5" src="https://app.powerbi.com/view?r=eyJrIjoiYzYwYjkzNzYtYThjOC00YTRmLThhMGItZDQ5YmY0NzdiMGNmIiwidCI6IjIyNjgyN2Q2LWE5ZDAtNDcwZC04YzE1LWIxNDZiMDE5MmQ1MSIsImMiOjh9" frameborder="0" allowFullScreen="true"></iframe>
</div>

</asp:Content>
