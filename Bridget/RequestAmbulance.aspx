<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RequestAmbulance.aspx.cs" Inherits="Bridget.RequestAmbulance" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="card shadow-lg">
            <div class="card-header bg-danger text-white">
                <h4 class="mb-0">🚑 ER24 Ambulance Request Form</h4>
            </div>
            <div class="card-body">
                <!-- Patient Name -->
                <div class="mb-3">
                    <asp:Label ID="lblName" runat="server" CssClass="form-label" Text="Patient Name:" AssociatedControlID="txtName" />
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter patient name" />
                </div>

                <!-- Patient Surname -->
                <div class="mb-3">
                    <asp:Label ID="lblName0" runat="server" CssClass="form-label" Text="Patient Surname:" AssociatedControlID="txtName0" />
                    <asp:TextBox ID="txtName0" runat="server" CssClass="form-control" placeholder="Enter patient surname" />
                </div>

                <!-- Phone Number -->
                <div class="mb-3">
                    <asp:Label ID="lblPhone" runat="server" CssClass="form-label" Text="Phone Number:" AssociatedControlID="txtPhone" />
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="e.g. 0821234567" />
                </div>

                 

                <!-- Date of Birth -->
                <div class="mb-3">
                    <asp:Label ID="lblPhone0" runat="server" CssClass="form-label" Text="Date of Birth:" AssociatedControlID="txtPhone0" />
                    <asp:TextBox ID="txtPhone0" runat="server" TextMode="Date" CssClass="form-control" />
                </div>

                <!-- Gender -->
                <div class="mb-3">
                    <asp:Label ID="lblGender" runat="server" CssClass="form-label" Text="Gender:" AssociatedControlID="ddlGender" />
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                        <asp:ListItem>Male</asp:ListItem>
                        <asp:ListItem>Female</asp:ListItem>
                        <asp:ListItem>Other</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <!-- Next Of Kin Name -->
                <div class="mb-3">
                    <asp:Label ID="nokNameLbl" runat="server" CssClass="form-label" Text="Next Of Kin Name:" AssociatedControlID="nokNametxt" />
                    <asp:TextBox ID="nokNametxt" runat="server" CssClass="form-control" placeholder="Enter next of kin name" />
                </div>

                <!--Next Of Kin Phone Number -->
                <div class="mb-3">
                    <asp:Label ID="nokNumLbl" runat="server" CssClass="form-label" Text="Next Of Kin Phone Number:" AssociatedControlID="nokNumTxt" />
                    <asp:TextBox ID="nokNumTxt" runat="server" CssClass="form-control" placeholder="e.g. 0821234567" />
                </div>
                <!-- Medical Aid -->
                <div class="mb-3">
                    <asp:Label ID="lblMedAid" runat="server" CssClass="form-label" Text="Medical Aid:" AssociatedControlID="ddlMedAidProviders" />
                    <asp:DropDownList ID="ddlMedAidProviders" runat="server" CssClass="form-select" />
                </div>

                <!-- Location -->
                <div class="mb-3">
                    <asp:Label ID="lblLocation" runat="server" CssClass="form-label" Text="Location:" AssociatedControlID="txtLocation" />
                    <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="e.g 1 King Edward Road, Scottsville" />
                </div>

                <!-- Emergency Type -->
                <div class="mb-3">
                    <asp:Label ID="lblEmergencyType" runat="server" CssClass="form-label" Text="Emergency Type:" />
                    <asp:TextBox ID="txtEmerg" runat="server" CssClass="form-control"  onkeyup="showSuggestions(this.value)" placeholder="e.g. Heart attack, accident" />
                </div>

                <!-- Container to display suggestions -->
                <div id="suggestionBox" style="border:1px solid #ccc; display:none; position:absolute; background:white; z-index:1000;"></div>
                <!-- Hidden field for emergency types -->
                <asp:HiddenField ID="hiddenEmergencies" runat="server" />

                <!-- Hidden ListBox -->

                <script>
                    var emergencies = JSON.parse('<%= hiddenEmergencies.Value.Replace("'", "\\'") %>');

                    function showSuggestions(value) {
                        var box = document.getElementById('suggestionBox');
                        box.innerHTML = '';
                        if (!value) {
                            box.style.display = 'none';
                            return;
                        }

                        // Filter suggestions
                        var matches = emergencies.filter(e => e.toLowerCase().includes(value.toLowerCase()));

                        matches.forEach(function (m) {
                            var div = document.createElement('div');
                            div.innerText = m;
                            div.style.padding = '5px';
                            div.style.cursor = 'pointer';
                            div.onmouseover = function () { this.style.backgroundColor = '#f0f0f0'; };
                            div.onmouseout = function () { this.style.backgroundColor = 'white'; };
                            div.onclick = function () {
                                document.getElementById('<%= txtEmerg.ClientID %>').value = m;
                box.style.display = 'none';
            };
            box.appendChild(div);
        });

                        box.style.display = matches.length > 0 ? 'block' : 'none';
                    }

                    // Optional: hide suggestions when clicking outside
                    document.addEventListener('click', function (e) {
                        if (!document.getElementById('txtEmerg').contains(e.target) &&
                            !document.getElementById('suggestionBox').contains(e.target)) {
                            document.getElementById('suggestionBox').style.display = 'none';
                        }
                    });
                </script>

                <!-- Submit Button -->
                <div class="d-grid mt-4">
                    <asp:Button 
                        ID="btnSubmit" 
                        runat="server" 
                        Text="Submit Request" 
                        CssClass="btn btn-danger btn-lg" 
                        OnClientClick="return confirm('Do you want to proceed?');" 
                        OnClick="btnSubmit_Click" />
                </div>

                <!-- Message -->
                <div class="mt-3">
                    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" CssClass="fw-bold" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<%--<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<body>
     <title>Ambulance Request</title>
  
        <div style="height: 415px">
            <asp:Label ID="lblName" runat="server" Text="Patient Name:" AssociatedControlID="txtName" />
            <asp:TextBox ID="txtName" runat="server" />
            <br />
            <asp:Label ID="lblName0" runat="server" Text="Patient Surname:" AssociatedControlID="txtName" />
            <asp:TextBox ID="txtName0" runat="server" /><br />

            <asp:Label ID="lblPhone" runat="server" Text="Phone Number:" AssociatedControlID="txtPhone" />
            <asp:TextBox ID="txtPhone" runat="server" />
            <br />

            <asp:Label ID="lblPhone0" runat="server" Text="Date of Birth:" AssociatedControlID="txtPhone" />
            <asp:TextBox ID="txtPhone0" runat="server" TextMode="Date" /><br />

            <asp:Label ID="lblGender" runat="server" Text="Gender:" AssociatedControlID="ddlGender" />
            <asp:DropDownList ID="ddlGender" runat="server" >
                <asp:ListItem>Male</asp:ListItem>
                <asp:ListItem>Female</asp:ListItem>
                <asp:ListItem>Other</asp:ListItem>
            </asp:DropDownList>
            <br />

            <br />

            <asp:Label ID="lblMedAid" runat="server" Text="Medical Aid:" AssociatedControlID="ddlMedAidProviders" />
            <asp:DropDownList ID="ddlMedAidProviders" runat="server" />
            <br />

            <asp:Label ID="lblLocation" runat="server" Text="Location:" AssociatedControlID="txtLocation" />
            <asp:TextBox ID="txtLocation" runat="server" />
            <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:ListBox ID="listBoxEmergencies" runat="server" Visible="false" Width="200px" Height="28px" />
            <br />

            <asp:Label ID="lblEmergencyType" runat="server" Text="Emergency Type:"  />
            <asp:TextBox ID="txtEmerg" runat="server" AutoPostBack="true" OnTextChanged="eTypetxt_TextChanged"/>
            <br />
            <br />
            <br />
            <br />

            <asp:Button ID="btnSubmit" runat="server" Text="Submit Request" OnClick="btnSubmit_Click" />
            <br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
        </div>

</body>
</asp:Content> --%>
