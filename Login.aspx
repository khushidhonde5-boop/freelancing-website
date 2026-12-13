<%@ Page Title="Login" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
Login
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<!-- Bootstrap Icons -->
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" />

<div class="login-container">
    <div class="login-card">
        <h2><i class="bi bi-box-arrow-in-right"></i> Login</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>

        <!-- User Type -->
        <div class="input-group">
            <span class="icon"><i class="bi bi-person-badge"></i></span>
            <asp:DropDownList ID="ddlUserType" runat="server" CssClass="form-select">
                <asp:ListItem Text="Select User Type" Value=""></asp:ListItem>
                <asp:ListItem Text="Freelancer" Value="Freelancer"></asp:ListItem>
                <asp:ListItem Text="Client" Value="Client"></asp:ListItem>
                <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:RequiredFieldValidator ID="rfvUserType" runat="server" ControlToValidate="ddlUserType"
            InitialValue="" ErrorMessage="Please select user type" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>

        <!-- Email -->
        <div class="input-group">
            <span class="icon"><i class="bi bi-envelope"></i></span>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Email"></asp:TextBox>
        </div>
        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
            ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>

        <!-- Password -->
        <div class="input-group">
            <span class="icon"><i class="bi bi-lock"></i></span>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" Placeholder="Password" TextMode="Password"></asp:TextBox>
        </div>
        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
            ErrorMessage="Password is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>

        <!-- Login Button -->
        <asp:Button ID="btnLogin" runat="server" CssClass="btn-submit" Text="Login" OnClick="btnLogin_Click" />

        <!-- Footer Links -->
        <div class="login-footer">
            <a href="ForgotPassword.aspx"><i class="bi bi-question-circle"></i> Forgot Password?</a> |
            <a href="Register.aspx"><i class="bi bi-person-plus"></i> Create Account</a>
        </div>
    </div>
</div>

<style>
    /* Page Background */
    .login-container {
        min-height: 100vh;
        display: flex;
        justify-content: center;
        align-items: center;
        background: linear-gradient(135deg, #0f172a, #1e293b, #0f172a);
        padding: 20px;
    }

    /* Card */
    .login-card {
        background: rgba(30, 41, 59, 0.85);
        backdrop-filter: blur(12px);
        padding: 40px;
        border-radius: 20px;
        box-shadow: 0 8px 30px rgba(0,0,0,0.6);
        width: 100%;
        max-width: 420px;
        text-align: center;
        color: #f1f5f9;
    }

    .login-card h2 {
        font-size: 28px;
        margin-bottom: 25px;
        font-weight: bold;
        background: linear-gradient(90deg, #38bdf8, #6366f1);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
    }

    /* Input with icons */
    .input-group {
        position: relative;
        margin-bottom: 20px;
    }

    .input-group .icon {
        position: absolute;
        left: 14px;
        top: 50%;
        transform: translateY(-50%);
        font-size: 18px;
        color: #94a3b8;
    }

    .form-control, .form-select {
        width: 100%;
        padding: 14px 16px 14px 42px;
        border-radius: 12px;
        border: 1px solid rgba(255,255,255,0.2);
        background: rgba(15, 23, 42, 0.9);
        color: #f1f5f9;
        font-size: 15px;
        transition: all 0.3s ease;
    }

    .form-control:focus, .form-select:focus {
        outline: none;
        border-color: #38bdf8;
        box-shadow: 0 0 12px rgba(56,189,248,0.6);
    }

    .form-select option {
        background: #1e293b;
        color: #f1f5f9;
    }

    /* Button */
    .btn-submit {
        width: 100%;
        padding: 14px;
        border: none;
        border-radius: 12px;
        background: linear-gradient(90deg, #38bdf8, #6366f1);
        color: white;
        font-size: 16px;
        font-weight: 600;
        cursor: pointer;
        transition: transform 0.2s, box-shadow 0.3s;
        margin-top: 10px;
    }

    .btn-submit:hover {
        transform: translateY(-2px);
        box-shadow: 0 8px 20px rgba(56,189,248,0.5);
    }

    /* Footer Links */
    .login-footer {
        margin-top: 20px;
        font-size: 14px;
    }
    .login-footer a {
        text-decoration: none;
        color: #38bdf8;
        font-weight: 500;
        margin: 0 5px;
        transition: color 0.3s ease;
    }
    .login-footer a:hover {
        color: #6366f1;
        text-decoration: underline;
    }

    /* Error message */
    .text-danger {
        font-size: 13px;
        margin-top: 5px;
        display: block;
    }
</style>
</asp:Content>
