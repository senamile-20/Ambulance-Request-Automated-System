<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LogIn.aspx.cs" Inherits="Bridget.LogIn" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-center align-items-center" style="min-height: 70vh;">
        <div class="card shadow-sm" style="width: 100%; max-width: 400px;">
            <div class="card-header text-center bg-danger text-white">
                <h4 class="mb-0">ER24 Staff Log In</h4>
            </div>
            <div class="card-body">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger mb-3" />
                
                <div class="mb-3">
                    <asp:Label ID="lblUsername" runat="server" Text="Username" AssociatedControlID="txtUsername" CssClass="form-label" />
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <asp:Label ID="lblPassword" runat="server" Text="Password" AssociatedControlID="txtPassword" CssClass="form-label" />
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
                </div>

                <div class="d-grid">
                    <asp:Button ID="btnLogin" runat="server" Text="Log In" CssClass="btn btn-danger" OnClick="btnLogin_Click" />
                </div>

                <div class="mt-3 text-center">
                    <a href="ForgotPassword.aspx" class="text-decoration-none text-danger">Forgot Password?</a>
                </div>
            </div>
        </div>
    </div>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:PmbGrp1ConnectionString %>" SelectCommand="SELECT [Username], [Password] FROM [Users]"></asp:SqlDataSource>
</asp:Content>