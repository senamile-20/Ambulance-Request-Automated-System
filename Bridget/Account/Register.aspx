<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Bridget.Account.Register" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <style>
        body {
            background: #f5f5f5;
            font-family: 'Segoe UI', sans-serif;
        }

        .register-container {
            max-width: 450px;
            margin: 70px auto;
        }

        .register-card {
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

        .register-title {
            text-align: center;
            font-weight: 700;
            font-size: 28px;
            margin-bottom: 10px;
            color: #d9232d;
        }

        .register-subtitle {
            text-align: center;
            color: #444;
            margin-bottom: 25px;
        }

        .form-label {
            font-weight: 600;
        }

        .register-btn {
            width: 100%;
            background: #d9232d !important;
            border: none;
            padding: 10px;
            font-size: 17px;
            font-weight: 600;
            color: white !important;
            border-radius: 6px;
        }

        .register-btn:hover {
            background: #b51b24 !important;
        }

        .login-link {
            text-align: center;
            margin-top: 20px;
            font-size: 15px;
        }

        .login-link a {
            color: #d9232d;
            font-weight: 600;
        }

        .alert-danger {
            font-size: 14px;
        }
    </style>


    <!-- REGISTER PAGE -->
    <main class="register-container">

        <div class="register-card">

           

            <h2 class="register-title">Create Account</h2>
            <p class="register-subtitle">ER24 Emergency Services Portal</p>

           
            <asp:Literal runat="server" ID="ErrorMessage" />

            <asp:ValidationSummary runat="server" CssClass="alert alert-danger" />

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="Email" CssClass="form-label">Email Address</asp:Label>
                <asp:TextBox runat="server" ID="Email" CssClass="form-control" TextMode="Email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email"
                    CssClass="text-danger" ErrorMessage="Email is required." />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="Password" CssClass="form-label">Password</asp:Label>
                <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                    CssClass="text-danger" ErrorMessage="Password is required." />
            </div>

            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="ConfirmPassword" CssClass="form-label">Confirm Password</asp:Label>
                <asp:TextBox runat="server" ID="ConfirmPassword" TextMode="Password" CssClass="form-control" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmPassword"
                    CssClass="text-danger" Display="Dynamic" ErrorMessage="Confirm password is required." />
                <asp:CompareValidator runat="server" ControlToValidate="ConfirmPassword"
                    ControlToCompare="Password" CssClass="text-danger" Display="Dynamic"
                    ErrorMessage="Passwords do not match." />
            </div>

            <asp:Button runat="server" Text="Create Account" CssClass="btn register-btn"
                OnClick="CreateUser_Click" />

            <div class="login-link">
                Already have an account?
                <a href="/Account/Login">Log in here</a>
            </div>

        </div>

    </main>

</asp:Content>

