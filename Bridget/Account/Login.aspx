<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Bridget.Account.Login" Async="true" %>

<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <style>
        body {
            background: #f5f5f5;
            font-family: 'Segoe UI', sans-serif;
        }

        .login-container {
            max-width: 420px;
            margin: 70px auto;
        }

        .login-card {
            background: #ffffff;
            padding: 40px 35px;
            border-radius: 14px;
            box-shadow: 0 5px 25px rgba(0,0,0,0.12);
            border-top: 6px solid #d9232d; /* ER24 red */
        }

        .er24-logo {
            display: block;
            margin: 0 auto 20px auto;
            max-width: 140px;
        }

        .login-title {
            text-align: center;
            font-weight: 700;
            font-size: 28px;
            margin-bottom: 10px;
            color: #d9232d;
        }

        .login-subtitle {
            text-align: center;
            color: #444;
            margin-bottom: 25px;
        }

        .form-label {
            font-weight: 600;
        }

        .login-btn {
            width: 100%;
            background: #d9232d !important;
            border: none;
            padding: 10px;
            font-size: 17px;
            font-weight: 600;
            color: white !important;
            border-radius: 6px;
        }

        .login-btn:hover {
            background: #b51b24 !important;
        }

        .register-link {
            text-align: center;
            margin-top: 20px;
            font-size: 15px;
        }

        .register-link a {
            color: #d9232d;
            font-weight: 600;
        }

        .alert-danger {
            font-size: 14px;
        }
    </style>


    <!-- LOGIN PAGE -->
    <main class="login-container">

        <div class="login-card">

            <!-- Optional Logo (Replace with your ER24 image path) -->
            

            <h2 class="login-title">ER24 Login</h2>
            <p class="login-subtitle">Emergency Services Access Portal</p>

            <!-- ERROR MESSAGE -->
            <asp:PlaceHolder runat="server" ID="ErrorMessage" Visible="false">
                <div class="alert alert-danger text-center">
                    <asp:Literal runat="server" ID="FailureText" />
                </div>
            </asp:PlaceHolder>

            <!-- EMAIL -->
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="Email" CssClass="form-label">Email Address</asp:Label>
                <asp:TextBox runat="server" ID="Email" CssClass="form-control" TextMode="Email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email"
                    CssClass="text-danger" ErrorMessage="Email is required." />
            </div>

            <!-- PASSWORD -->
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="Password" CssClass="form-label">Password</asp:Label>
                <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                    CssClass="text-danger" ErrorMessage="Password is required." />
            </div>

            <!-- REMEMBER ME -->
            <div class="form-check mb-3">
                <asp:CheckBox runat="server" ID="RememberMe" CssClass="form-check-input" />
                <asp:Label runat="server" AssociatedControlID="RememberMe" CssClass="form-check-label">
                    Remember me
                </asp:Label>
            </div>

            <!-- LOGIN BUTTON -->
            <asp:Button runat="server" OnClick="LogIn" Text="Log In" CssClass="btn login-btn" />

            <!-- REGISTER LINK -->
            <div class="register-link">
                <asp:HyperLink runat="server" ID="RegisterHyperLink" ViewStateMode="Disabled">
                    New user? Register here
                </asp:HyperLink>
            </div>

        </div>

      
       

    </main>

</asp:Content>
