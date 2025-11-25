<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentPrompt.aspx.cs" Inherits="Bridget.PaymentPrompt" MasterPageFile="~/Site.Master" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="card shadow-lg" style="max-width: 400px; margin:auto;">
            <div class="card-header bg-danger text-white text-center">
                <h4>Enter Emergency ID</h4>
            </div>
            <div class="card-body">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mb-3" />
                
                <div class="mb-3">
                    <asp:TextBox ID="txtEmergencyID" runat="server" CssClass="form-control" 
                                 placeholder="Enter your Emergency ID" />
                </div>
                <div class="d-grid">
                    <asp:Button ID="btnCheckEmergency" runat="server" Text="Check Payments" CssClass="btn btn-danger" OnClick="btnCheckEmergency_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>


