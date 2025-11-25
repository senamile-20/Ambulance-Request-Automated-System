<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageParamedics.aspx.cs" Inherits="Bridget.ManagerView.ManageParamedics" MasterPageFile="~/Site.Master" EnableEventValidation="false" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<div class="container mt-4">
    <h2 class="text-center text-danger mb-4">Manage Paramedics</h2>

    <div class="mb-3">
        <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
    </div>
    <!-- Top Toolbar -->
    <div class="d-flex justify-content-between align-items-center mb-3">
        <div class="input-group w-50">
            <asp:TextBox ID="txtSearchParamedic" runat="server" CssClass="form-control" placeholder="Search by name..." />
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select">
                <asp:ListItem Text="All Statuses" Value=""></asp:ListItem>
                <asp:ListItem Text="off-duty"></asp:ListItem>
                <asp:ListItem Text="on-duty"></asp:ListItem>
                <asp:ListItem Text="Unassigned"></asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnSearchParamedic" runat="server" Text="Search" CssClass="btn btn-danger" OnClick="btnSearchParamedic_Click" />
        </div>
        <asp:LinkButton ID="lnkAddParamedic" runat="server" CssClass="btn btn-outline-danger" OnClientClick="scrollToAddForm();return false;">
            + Add Paramedic
        </asp:LinkButton>
    </div>

    <!-- Qualification Summary Cards -->
    <div class="row text-center mb-4">
        <div class="col-md-4">
            <div class="card border-danger shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-danger">ALS (Advanced Life Support)</h5>
                    <p class="card-text text-muted small">Handles severe trauma and cardiac emergencies with advanced medical care.</p>
                    <asp:Label ID="lblALSCount" runat="server" CssClass="fw-bold text-danger fs-5"></asp:Label>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-warning shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-warning">ILS (Intermediate Life Support)</h5>
                    <p class="card-text text-muted small">Provides intermediate-level emergency care such as IV therapy and airway support.</p>
                    <asp:Label ID="lblILSCount" runat="server" CssClass="fw-bold text-warning fs-5"></asp:Label>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-success shadow-sm">
                <div class="card-body">
                    <h5 class="card-title text-success">BLS (Basic Life Support)</h5>
                    <p class="card-text text-muted small">Performs essential emergency procedures like CPR and wound care.</p>
                    <asp:Label ID="lblBLSCount" runat="server" CssClass="fw-bold text-success fs-5"></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <!-- GridView Section -->
    <div style="max-height: 350px; overflow-y:auto;"  >
    <asp:GridView ID="gvParamedics" runat="server" CssClass="table table-bordered table-hover"
        AutoGenerateColumns="False" DataKeyNames="paramedicID" GridLines="None" OnRowDeleting="gvParamedics_RowDeleting" OnSelectedIndexChanged="gvParamedics_SelectedIndexChanged">
        <Columns>
            <asp:BoundField DataField="paramedicID" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="paramedicName" HeaderText="Name" />
            <asp:BoundField DataField="paramedicSurname" HeaderText="Surname" />
            <asp:BoundField DataField="qualification" HeaderText="Qualification" />
            <asp:BoundField DataField="dutyStatus" HeaderText="Duty Status" />
            <asp:BoundField DataField="paramedicPhoneNumber" HeaderText="Phone Number" />
            
            <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <asp:LinkButton 
                    ID="lnkDelete"
                    runat="server"
                    Text="Delete"
                    CommandName="Delete"
                    OnClientClick="return confirm('Are you sure you want to delete this paramedic?');">
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
        </Columns>
       </asp:GridView>
        </div>

    <hr />

    <!-- Add New Paramedic Form -->
    <div id="addParamedicSection" class="p-4 rounded shadow-lg bg-danger text-white mt-4">
        <h4 class="mb-3 text-center">Add New Paramedic</h4>

        <div class="row mb-2">
            <div class="col-md-6">
                <asp:Label Text="Name:" runat="server" />
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <asp:Label Text="Surname:" runat="server" />
                <asp:TextBox ID="txtSurname" runat="server" CssClass="form-control" />
            </div>
        </div>

        <div class="row mb-2">
            <div class="col-md-6">
                <asp:Label Text="Qualification:" runat="server" />
                <asp:DropDownList ID="ddlQualification" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Select Qualification" Value=""></asp:ListItem>
                    <asp:ListItem Text="ALS"></asp:ListItem>
                    <asp:ListItem Text="BLS"></asp:ListItem>
                    <asp:ListItem Text="ILS"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-6">
                <asp:Label Text="Phone Number:" runat="server" />
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
            </div>
        </div>

        <div class="text-center mt-3">
            <asp:Button ID="btnAddParamedic" runat="server" Text="Add Paramedic" CssClass="btn btn-light"
                OnClick="btnAddParamedic_Click" />
        </div>
    </div>
</div>

<script>
    function scrollToAddForm() {
        document.getElementById('addParamedicSection').scrollIntoView({ behavior: 'smooth' });
    }
</script>

<!-- Date Selection and Ambulance Paramedics Section -->
<div style="max-height: 700px; overflow-y:auto;">
    <asp:UpdatePanel ID="upDateSelection" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <style>
    
    .calendar-popup .ajax__calendar_container {
        border: 1px solid #ddd !important;
        border-radius: 3px !important;
        background-color: white !important;
        padding: 5px !important;
        width: 300px !important;
        height: auto !important;
        font-size: 14px !important;
        font-family: Arial, sans-serif !important;
        overflow: visible !important;
    }

    .calendar-popup .ajax__calendar_table {
        width: 100% !important;
        border-collapse: collapse !important;
        table-layout: fixed !important;
        
    }

    .calendar-popup .ajax__calendar_header {
        background-color: #007bff !important;
        color: white !important;
        font-size: 13px !important;
        font-weight: bold !important;
        padding: 3px !important;
        text-align: center !important;
    }

    .calendar-popup .ajax__calendar_prev,
    .calendar-popup .ajax__calendar_next {
        color: white !important;
        text-decoration: none !important;
        font-weight: bold !important;
        padding: 0 10px !important;
    }

    .calendar-popup .ajax__calendar_title {
        color: white !important;
        font-size: 13px !important;
        font-weight: bold !important;
    }
    

/* Hide weekday header text but keep the row structure */
/* Hide weekday labels ONLY */
.calendar-popup td.ajax__calendar_dayname {
    display: none !important;
}


/* optional: hide visually-empty footer / Today area if you used that before */
.calendar-popup .ajax__calendar_footer {
    display: none !important;
}


    .calendar-popup .ajax__calendar_day {
        width: auto !important;
        height: 22px !important;
        text-align: center !important;
        vertical-align: middle !important;
        font-size: 11px !important;
        border: 0px solid transparent !important;
    }

    
     .calendar-popup .ajax__calendar_days table {
        width: 90% !important;
    }

    
    .calendar-popup .ajax__calendar_active {
        background-color: #007bff !important;
        color: white !important;
        font-weight: bold !important;
    }

    .calendar-popup .ajax__calendar_hover .ajax__calendar_day {
        background-color: #e9ecef !important;
        border: 1px solid #adb5bd !important;
    }
     .calendar-popup .ajax__calendar_dayheader {
         display: none !important;
        font-size: 9px !important;
        font-weight: bold !important;
        padding: 4px 0 !important;
        text-align: center !important;
        width: auto !important; /* Let it fill available space */
        height: 15px !important;
        overflow: hidden !important;
        white-space: nowrap !important;
    }
    .calendar-popup .ajax__calendar_other .ajax__calendar_day {
        color: #adb5bd !important;
        background-color: #f8f9fa !important;
    }
    .calendar-popup .ajax__calendar_footer {
    display: none !important;
}
    /* Ensure proper spacing */
    .calendar-popup table {
        border-spacing: 1px !important;
        border-collapse: separate !important;
        width: 100% !important;
    }

    .calendar-popup td {
        padding: 1px !important;
    }
</style>
            <script type="text/javascript">
                function shortenDayNames() {
                    setTimeout(function () {
                        var dayHeaders = document.querySelectorAll('.ajax__calendar_dayheader');
                        var shortNames = ['S', 'M', 'T', 'W', 'T', 'F', 'S'];

                        dayHeaders.forEach(function (header, index) {
                            if (index < shortNames.length) {
                                header.textContent = shortNames[index];
                                header.style.fontSize = '11px';
                                header.style.fontWeight = 'bold';
                                header.style.padding = '4px 0';
                            }
                        });
                    }, 100);
                }

                // Run when calendar opens
                document.addEventListener('DOMContentLoaded', shortenDayNames);
                if (typeof (Sys) !== 'undefined') {
                    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(shortenDayNames);
                }
            </script>

            <!-- Calendar Control for Date Selection -->
            <div class="row mt-4">
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                            <h6 class="mb-0">Select Date</h6>
                            <asp:Label ID="lblCurrentDate" runat="server" CssClass="badge bg-light text-dark"></asp:Label>
                        </div>
                        <div class="card-body">
                            <div class="input-group mb-3">
                                <asp:TextBox ID="txtSelectedDate" runat="server" 
                                    CssClass="form-control large-date-input" 
                                    placeholder="Click to select date"
                                    AutoPostBack="true"
                                    OnTextChanged="txtSelectedDate_TextChanged" />
                                <asp:ImageButton ID="imgCalendar" runat="server" 
                                    ImageUrl="https://www.flaticon.com/free-icon/calendar_1040214?term=calendar&page=2&position=1&origin=tag&related_id=1040214" 
                                    CssClass="btn btn-outline-secondary"
                                    AlternateText="Calendar"
                                    Style="height: 50px; width: 50px;" />
                            </div>
                            <div class="d-grid gap-2">
                                <asp:Button ID="btnToday" runat="server" Text="Show Today" 
                                    CssClass="btn btn-outline-primary" OnClick="btnToday_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear Date" 
                                    CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" />
                            </div>
                        </div>
                    </div>
                    
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                        TargetControlID="txtSelectedDate"
                        PopupButtonID="imgCalendar"
                        Format="yyyy-MM-dd"  
                        CssClass="calendar-popup"
                        PopupPosition="BottomRight"
                        OnClientShown="shortenDayNames"/>
                </div>
                
                <div class="col-md-8">
                    <div class="card shadow-sm h-100">
                        <div class="card-header bg-light d-flex justify-content-between align-items-center">
                            <h6 class="mb-0">Paramedic Assignments</h6>
                            <asp:Label ID="lblAssignmentCount" runat="server" CssClass="badge bg-primary"></asp:Label>
                        </div>
                        <div class="card-body p-0">
                            <div style="max-height: 550px; overflow-y: auto;">
                                 <asp:Button ID="ExportButton" runat="server" Text="Export" CssClass="btn btn-sm btn-outline-primary" OnClick="ExportButton_Click" />
                                <asp:GridView ID="gvAmbulanceParamedics" runat="server" 
                                    CssClass="table table-striped table-bordered mb-0"
                                    AutoGenerateColumns="False" 
                                    GridLines="None" 
                                    DataSourceID="paramedicsDS"
                                    EmptyDataText="No paramedic assignments found for the selected date. Please select a different date."
                                    ShowHeaderWhenEmpty="true"
                                    OnDataBound="gvAmbulanceParamedics_DataBound">
                                    <HeaderStyle CssClass="table-primary" />
                                    <Columns>
                                        <asp:BoundField DataField="paramedicName" HeaderText="First Name" HeaderStyle-Width="120px" />
                                        <asp:BoundField DataField="paramedicSurname" HeaderText="Last Name" HeaderStyle-Width="120px" />
                                        <asp:BoundField DataField="qualification" HeaderText="Qualification" HeaderStyle-Width="100px" />
                                        <asp:BoundField DataField="ambulanceID" HeaderText="Ambulance ID" HeaderStyle-Width="100px" />
                                        <asp:BoundField DataField="assigned_date" HeaderText="Assigned Date" HeaderStyle-Width="150px" 
                                            DataFormatString="{0:dddd, MMMM dd, yyyy}" />
                                        <asp:BoundField DataField="paramedicID" HeaderText="ID" HeaderStyle-Width="80px" />
                                    </Columns>
                                </asp:GridView>
                               
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        <asp:SqlDataSource ID="paramedicsDS" runat="server" 
            ConnectionString="<%$ ConnectionStrings:ER24Connection %>" 
            SelectCommand="SELECT Paramedic.paramedicName, Paramedic.paramedicSurname, ambulance_paramedic.ambulanceID, ambulance_paramedic.assigned_date, ambulance_paramedic.paramedicID, Paramedic.qualification FROM Paramedic INNER JOIN ambulance_paramedic ON Paramedic.paramedicID = ambulance_paramedic.paramedicID WHERE (ambulance_paramedic.assigned_date = @date)">
            <SelectParameters>
                <asp:ControlParameter ControlID="txtSelectedDate" PropertyName="Text" Name="date" Type="DateTime" />
            </SelectParameters>
        </asp:SqlDataSource>

        </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="txtSelectedDate" EventName="TextChanged" />
                    <asp:AsyncPostBackTrigger ControlID="btnToday" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                    <asp:PostBackTrigger ControlID="ExportButton" />
                </Triggers>
            </asp:UpdatePanel>
        </div>

</asp:Content>
