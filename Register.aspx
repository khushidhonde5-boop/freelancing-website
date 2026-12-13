<%@ Page Title="" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
   

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <link href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" rel="stylesheet">

<!-- SweetAlert2 JS -->
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.all.min.js"></script>

<style>
    body {
        margin: 0;
        padding: 0;
        background: linear-gradient(135deg, #0f172a, #1e293b, #111827);
        font-family: 'Poppins', sans-serif;
        min-height: 100vh;
        display: flex;
        justify-content: center;
        align-items: center;
    }

    /* Glassmorphism container */
    .body {
        width: 100%;
        max-width: 500px;
        background: rgba(255, 255, 255, 0.07);
        backdrop-filter: blur(15px);
        padding: 50px 35px;
        border-radius: 20px;
        box-shadow: 0 15px 45px rgba(0, 0, 0, 0.5);
        color: #f1f5f9;
        animation: fadeIn 0.7s ease-in-out;
    }

    /* Heading */
    h5 {
        font-size: 28px;
        font-weight: 800;
        text-transform: uppercase;
        margin-bottom: 30px;
        background: linear-gradient(90deg, #60a5fa, #a78bfa, #f472b6);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        letter-spacing: 1px;
    }

    /* Label message */
    #lblMessage {
        display: block;
        margin-bottom: 15px;
        font-weight: 600;
        font-size: 14px;
        color: #22c55e; /* success green */
    }

    /* Input fields */
    .form-control,
    .form-select {
        width: 100%;
        margin-bottom: 20px;
        padding: 14px 16px;
        border-radius: 12px;
        border: 1px solid rgba(255,255,255,0.2);
        background: rgba(30, 41, 59, 0.9);
        color: #f1f5f9;
        font-size: 15px;
        transition: all 0.3s ease;
    }

    .form-control::placeholder {
        color: #94a3b8;
    }

    .form-control:focus,
    .form-select:focus {
        border-color: #60a5fa;
        box-shadow: 0 0 12px rgba(96,165,250,0.6);
        outline: none;
    }

    /* Dropdown arrow */
    .form-select {
        appearance: none;
        background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' fill='%23f1f5f9' viewBox='0 0 24 24'%3E%3Cpath d='M7 10l5 5 5-5z'/%3E%3C/svg%3E");
        background-repeat: no-repeat;
        background-position: right 12px center;
        background-size: 16px 16px;
    }

    .form-select option {
        background: #1e293b;
        color: #f1f5f9;
    }

    /* File upload */
    input[type="file"].form-control {
        border: 1px dashed #64748b;
        background: rgba(255,255,255,0.03);
        cursor: pointer;
    }

    /* Freelancer/Client panels */
    #pnlFreelancer,
    #pnlClient {
        padding: 18px;
        border: 1px dashed rgba(255,255,255,0.2);
        border-radius: 12px;
        background: rgba(255,255,255,0.05);
        margin-bottom: 20px;
    }

    /* Button */
    .btn-primary {
        width: 100%;
        padding: 14px;
        font-size: 16px;
        font-weight: 700;
        border-radius: 12px;
        border: none;
        text-transform: uppercase;
        background: linear-gradient(90deg, #3b82f6, #8b5cf6, #ec4899);
        color: #fff;
        cursor: pointer;
        transition: all 0.35s ease;
        letter-spacing: 1px;
    }

    .btn-primary:hover {
        background: linear-gradient(90deg, #2563eb, #7c3aed, #db2777);
        transform: translateY(-2px) scale(1.02);
        box-shadow: 0 8px 22px rgba(139,92,246,0.5);
    }

    /* Error messages */
    .text-danger {
        font-size: 13px;
        text-align: left;
        display: block;
        margin: -10px 0 12px 5px;
        color: #f87171;
    }

    /* Footer */
    .text-center {
        margin-top: 25px;
        font-size: 14px;
        color: #cbd5e1;
    }

    .text-center a {
        text-decoration: none;
        font-weight: 600;
        color: #60a5fa;
    }

    .text-center a:hover {
        text-decoration: underline;
    }

    /* Animation */
    @keyframes fadeIn {
        from { opacity: 0; transform: translateY(20px); }
        to { opacity: 1; transform: translateY(0); }
    }
</style>

<div class="body">
    <center><h5>Create Your Account</h5></center>
    

    <!-- Common fields -->
    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Placeholder="Full Name"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required" CssClass="text-danger" />

    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Email"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" CssClass="text-danger" />
    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Invalid Email" CssClass="text-danger"
        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" />
     <asp:Button ID="btnSendOTP" CausesValidation="false" runat="server"
            Text="Send OTP"
            CssClass="btn-register mb-3"
            OnClick="btnSendOTP_Click" />
    <asp:Label ID="lblmsg" runat="server" Text=""></asp:Label>
        <!-- OTP -->
        <div class="input-group-custom">
            <i class="fas fa-key"></i>
            <asp:TextBox ID="txtOTP" runat="server" CssClass="form-control" placeholder="Enter OTP"></asp:TextBox>
        </div>

        <!-- Verify OTP -->
        <asp:Button ID="btnVerifyOTP" CausesValidation="false" runat="server"
            Text="Verify OTP"
            CssClass="btn-register mb-3"
            OnClick="btnVerifyOTP_Click" />

    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" Placeholder="Password"></asp:TextBox>
    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required" CssClass="text-danger" />

    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="10" Placeholder="Mobile Number"></asp:TextBox>
    <asp:RegularExpressionValidator ID="revMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Invalid mobile number" ValidationExpression="^\d{10}$" CssClass="text-danger" />

    <!-- Role dropdown -->
    <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
        <asp:ListItem Text="Select Role" Value=""></asp:ListItem>
        <asp:ListItem Text="Freelancer" Value="Freelancer"></asp:ListItem>
        <asp:ListItem Text="Client" Value="Client"></asp:ListItem>
    </asp:DropDownList>
    <asp:RequiredFieldValidator ID="rfvRole" runat="server" ControlToValidate="ddlRole" InitialValue="" ErrorMessage="Select a role" CssClass="text-danger" />
       <label style="font-size:14px; font-weight:600; color:#cbd5e1; margin-bottom:6px;">
        Profile Photo
    </label>
    <asp:FileUpload ID="fuProfilePhoto" runat="server" CssClass="form-control" />

    <!-- Freelancer fields -->
  <asp:Panel ID="pnlFreelancer" runat="server" Visible="false">
<%--    <asp:TextBox ID="txtexperience" runat="server" CssClass="form-control" Placeholder="Working Experience(Companies etc)"></asp:TextBox>--%>
        <label style="font-size:14px; font-weight:600; color:#cbd5e1; margin-bottom:6px;">
        Upload Resume / Portfolio Document
    </label>

      <asp:FileUpload ID="fudoc"  runat="server" />
    <asp:TextBox ID="txtSkills" runat="server" CssClass="form-control" Placeholder="Skills (comma separated)"></asp:TextBox>
    <asp:TextBox ID="txtFcurrentrole" runat="server" CssClass="form-control" Placeholder="Current Role"></asp:TextBox>
    <asp:TextBox ID="txtExperienceyear" runat="server" CssClass="form-control" Placeholder="Experience (Years)"></asp:TextBox>
    <asp:TextBox ID="txtPortfolio" runat="server" CssClass="form-control" Placeholder="Portfolio Link"></asp:TextBox>
    <asp:TextBox ID="txtFdescription" runat="server" CssClass="form-control" TextMode="MultiLine" Placeholder="About You"></asp:TextBox>
    <asp:TextBox ID="txtAddressF" runat="server" CssClass="form-control" Placeholder="Address"></asp:TextBox>
</asp:Panel>


    <!-- Client fields -->
    <asp:Panel ID="pnlClient" runat="server" Visible="false">
<%--        <asp:TextBox ID="txtaboutme" runat="server" CssClass="form-control" Placeholder="About Us"></asp:TextBox>--%>

        <asp:TextBox ID="txtCompanyName" runat="server" CssClass="form-control" Placeholder="Company Name"></asp:TextBox>
        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" Placeholder="Address"></asp:TextBox>
        <asp:TextBox ID="txtCdescription" runat="server" CssClass="form-control" TextMode="MultiLine" Placeholder="Company Description"></asp:TextBox>
    </asp:Panel>

    <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-primary" Text="Register" OnClick="btnRegister_Click" />

    <div class="text-center">
        Already have an account? <a href="Login.aspx">Login here</a>
    </div>
</div>
    <!-- Dim background -->

</asp:Content>
