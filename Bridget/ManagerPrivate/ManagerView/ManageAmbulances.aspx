<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageAmbulances.aspx.cs" Inherits="Bridget.ManagerView.ManageAmbulances" MasterPageFile="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <h2 class="text-center text-danger mb-4">Manage Ambulances - ER24</h2>

         <div class="mb-3">
             <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Back" OnClick="backBtn_Click" />
         </div>

               <!-- Search Section -->
       <div class="row mb-3">
    <!-- Search by Type -->
            <div class="col-md-5">
                <asp:DropDownList ID="txtSearchType" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Type --" Value="" />
                    <asp:ListItem Text="ALS" Value="ALS" />
                    <asp:ListItem Text="BLS" Value="BLS" />
                    <asp:ListItem Text="ILS" Value="ILS" />
                </asp:DropDownList>
            </div>

            <!-- Search by Status -->
            <div class="col-md-5">
                <asp:DropDownList ID="txtSearchStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Status --" Value="" />
                    <asp:ListItem Text="maintenance" Value="maintenance" />
                    <asp:ListItem Text="on-duty" Value="on-duty" />
                    <asp:ListItem Text="available" Value="available" />
                    <asp:ListItem Text="Unassigned" Value="Unassigned" />
                </asp:DropDownList>
            </div>

            <!-- Search Button -->
            <div class="col-md-2">
                <asp:Button ID="btnSearchAmbulance" runat="server" CssClass="btn btn-danger w-100" 
                    Text="Search" OnClick="btnSearchAmbulance_Click" />
            </div>
        </div>

        <div class="mb-3">
            <asp:Button ID="btnReset" runat="server" CssClass="btn btn-secondary" Text="Reset" OnClick="btnReset_Click" />
        </div>

        <!-- Counts -->
        <div class="mb-4">
            <span class="badge bg-success me-2">Available: <asp:Label ID="lblAvailableCount" runat="server" /></span>
            <span class="badge bg-warning me-2">On-duty: <asp:Label ID="lblAssignedCount" runat="server" /></span>
            <span class="badge bg-danger">Maintenance: <asp:Label ID="lblUnassignedCount" runat="server" /></span>
            <span class="badge bg-danger">Unassigned: <asp:Label ID="lblUnavailableCount" runat="server" /></span>
        </div>

         <!-- Ambulance Statistics Panel -->
        <div class="p-4 rounded shadow-lg bg-danger text-white mt-4">
            <h5><b>Ambulance Overview</b></h5>
            <asp:Label ID="lblTotalAmb" runat="server" /><br />

            <b>ALS (Advanced Life Support):</b> Critical care emergencies.<br />
            Total: <asp:Label ID="lblALS_Total" runat="server" /> | 
            Available: <asp:Label ID="lblALS_Available" runat="server" /> | 
            On-duty: <asp:Label ID="lblALS_OnDuty" runat="server" /><br />

            <b>ILS (Intermediate Life Support):</b> Serious but stable emergencies.<br />
            Total: <asp:Label ID="lblILS_Total" runat="server" /> | 
            Available: <asp:Label ID="lblILS_Available" runat="server" /> |
            On-duty: <asp:Label ID="lblILS_OnDuty" runat="server" /><br />

            <b>BLS (Basic Life Support):</b> Non-critical patient transfers.<br />
            Total: <asp:Label ID="lblBLS_Total" runat="server" /> | 
            Available: <asp:Label ID="lblBLS_Available" runat="server" /> |
            On-duty: <asp:Label ID="lblBLS_OnDuty" runat="server" />
        </div>

        <!-- GridView -->
        <div style="max-height: 300px; overflow-y:auto;">
            <asp:GridView ID="gvAmbulance" runat="server" AutoGenerateColumns="False" DataKeyNames="ambulanceID"
                CssClass="table table-bordered table-hover" AllowSorting="True"
                OnRowDataBound="gvAmbulance_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="ambulanceID" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="ambulanceType" HeaderText="Type" />
                    <asp:BoundField DataField="ambulanceStatus" HeaderText="Status" />
                </Columns>
                <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                <RowStyle BackColor="#FFFBD6" />
                <AlternatingRowStyle BackColor="#FFFFFF" />
            </asp:GridView>
        </div>

        <!-- Collapsible Card -->
        <!-- Fix the collapsible card IDs and make it work -->
        <div class="card shadow mt-3"  id="collapseCard" runat="server" style="display:none;">
            <div class="card-header">
                <h5>Ambulance Details</h5>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfAmbID" runat="server" />
        
                <div class="mb-2">
                    <label>ID</label>
                    <asp:TextBox ID="txtAmbID" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <div class="mb-2">
                    <label>Type</label>
                    <asp:TextBox ID="txtAmbType" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
                <div class="mb-2">
                    <label>Status</label>
                    <!-- Show status text by default -->
                    <asp:Label ID="lblAmbStatus" runat="server" CssClass="form-control-plaintext fw-bold" />
                    <!-- Dropdown hidden by default -->
                    <asp:DropDownList ID="ddlAmbStatus" runat="server" CssClass="form-control" style="display:none;">
                        <asp:ListItem Value="Unassigned" Text="Unassigned" />
                        <asp:ListItem Value="maintenance" Text="maintenance" />
                        <asp:ListItem Value="available" Text="available" />
                        <asp:ListItem Value="on-duty" Text="on-duty" />
                    </asp:DropDownList>
                </div>

                <div class="mt-3">
                    <asp:Button ID="btnEditToggle" runat="server" CssClass="btn btn-warning" 
                        Text="Edit" OnClientClick="switchToEditMode(); return false;" />
                
                    <asp:Button ID="btnSaveChanges" runat="server" CssClass="btn btn-success"
                        Text="Save Changes" OnClick="btnSaveChanges_Click" style="display:none;"
                        OnClientClick="return confirm('Are you sure you want to save changes?');" />
                
                    <asp:Button ID="btnDeleteAmb" runat="server" CssClass="btn btn-danger ms-2"
                        Text="Delete Ambulance" OnClick="btnDeleteAmb_Click"
                        OnClientClick="return confirm('Delete this ambulance? This action is permanent!');" />
                
                    <asp:Button ID="btnCancelEdit" runat="server" CssClass="btn btn-secondary ms-2"
                        Text="Cancel" OnClientClick="switchToViewMode(); return false;" style="display:none;" />
                </div>
            </div>
        </div>

        <!-- Updated JavaScript -->
        <script type="text/javascript">
            function showDetails(ambulanceID, ambulanceType, ambulanceStatus) {
                // Set values in the collapsible card
                document.getElementById('<%= txtAmbID.ClientID %>').value = ambulanceID;
                document.getElementById('<%= txtAmbType.ClientID %>').value = ambulanceType;
                document.getElementById('<%= lblAmbStatus.ClientID %>').innerText = ambulanceStatus;
                document.getElementById('<%= ddlAmbStatus.ClientID %>').value = ambulanceStatus;
                document.getElementById('<%= hfAmbID.ClientID %>').value = ambulanceID;

                // Set permissions based on status
                var canEdit = (ambulanceStatus === 'Unassigned' || ambulanceStatus === 'maintenance');
                var canDelete = (ambulanceStatus !== 'on-duty');

                document.getElementById('<%= btnEditToggle.ClientID %>').disabled = !canEdit;
                document.getElementById('<%= btnDeleteAmb.ClientID %>').disabled = !canDelete;

                // Reset to view mode
                document.getElementById('<%= lblAmbStatus.ClientID %>').style.display = 'block';
                document.getElementById('<%= ddlAmbStatus.ClientID %>').style.display = 'none';
                document.getElementById('<%= btnEditToggle.ClientID %>').style.display = 'inline-block';
                document.getElementById('<%= btnSaveChanges.ClientID %>').style.display = 'none';
                document.getElementById('<%= btnCancelEdit.ClientID %>').style.display = 'none';

                // Show the card
                var card = document.getElementById('<%= collapseCard.ClientID %>');
                card.style.display = 'block';
                card.scrollIntoView({ behavior: 'smooth' });
            }

            function switchToEditMode() {
                // Switch to edit mode without postback
                document.getElementById('<%= lblAmbStatus.ClientID %>').style.display = 'none';
                document.getElementById('<%= ddlAmbStatus.ClientID %>').style.display = 'block';
                document.getElementById('<%= btnEditToggle.ClientID %>').style.display = 'none';
                document.getElementById('<%= btnSaveChanges.ClientID %>').style.display = 'inline-block';
                document.getElementById('<%= btnCancelEdit.ClientID %>').style.display = 'inline-block';
                return false; // Prevent postback
            }

            function switchToViewMode() {
                // Switch back to view mode without postback
                document.getElementById('<%= lblAmbStatus.ClientID %>').style.display = 'block';
                document.getElementById('<%= ddlAmbStatus.ClientID %>').style.display = 'none';
                document.getElementById('<%= btnEditToggle.ClientID %>').style.display = 'inline-block';
                document.getElementById('<%= btnSaveChanges.ClientID %>').style.display = 'none';
                document.getElementById('<%= btnCancelEdit.ClientID %>').style.display = 'none';
                return false; // Prevent postback
            }


            function confirmAddAmbulance() {
                let type = document.getElementById('<%= ddlAmbulanceType.ClientID %>').value;
                let status = document.getElementById('<%= ddlAmbulanceStatus.ClientID %>').value;

                return confirm("Are you sure you want to add ambulance?\n\n" +

                    "Type: " + type + "\n" +
                    "Status: " + status);
            }

        </script>




        <!-- Details Panel -->
        

        <hr />

        <!-- Add Ambulance -->
        <div class="p-4 rounded shadow-lg bg-danger text-white mt-4">
            <h4 class="mb-3 text-center">Add New Ambulance</h4>

            <div class="row mb-2">
                <div class="col-md-6">
                    <asp:Label Text="Ambulance Type:" runat="server" />
                    <asp:DropDownList ID="ddlAmbulanceType" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Select Type" Value="" />
                        <asp:ListItem Text="ALS" />
                        <asp:ListItem Text="BLS" />
                        <asp:ListItem Text="ILS" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-6">
                    <asp:Label Text="Ambulance Status:" runat="server" />
                    <asp:DropDownList ID="ddlAmbulanceStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Select Status" Value="" />
                        <asp:ListItem Text="maintenance" />
                        <asp:ListItem Text="Unassigned" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="text-center mt-3">
                <asp:Button ID="btnAddAmbulance" runat="server" CssClass="btn btn-light" Text="Add Ambulance" OnClick="btnAddAmbulance_Click"  OnClientClick="return confirmAddAmbulance();" />
            </div>
        </div>
    </div>
</asp:Content>
