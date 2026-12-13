<%@ Page Title="Client Profile" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="ClientDetails.aspx.cs" Inherits="Admin_ClientDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        .profile-card {
            max-width: 750px;
            margin: 40px auto;
            border-radius: 12px;
            background: #ffffff;
            box-shadow: 0 6px 20px rgba(0,0,0,0.12);
            padding: 30px 40px;
        }
        .profile-header {
            text-align: center;
            margin-bottom: 25px;
        }
        .profile-photo {
            display: block;
            margin: 0 auto 15px;
            border-radius: 50%;
            width: 140px;
            height: 140px;
            object-fit: cover;
            border: 3px solid #2563eb;
        }
        .profile-header h2 {
            margin: 8px 0 4px;
            font-size: 26px;
            font-weight: bold;
            color: #1e293b;
        }
        .profile-header p {
            margin: 2px 0;
            font-size: 15px;
            color: #64748b;
        }
        .info-section {
            margin-top: 20px;
        }
        .info-section h3 {
            font-size: 18px;
            color: #2563eb;
            margin-bottom: 10px;
            border-left: 4px solid #2563eb;
            padding-left: 8px;
        }
        .info-item {
            margin-bottom: 12px;
        }
        .info-label {
            font-weight: 600;
            color: #111827;
            display: inline-block;
            width: 150px;
        }
        .info-value {
            color: #334155;
        }
        .back-btn {
            margin-top: 25px;
            text-align: center;
        }
        .btn {
            display: inline-block;
            background: #2563eb;
            color: #fff;
            padding: 10px 20px;
            border-radius: 6px;
            text-decoration: none;
            transition: 0.3s;
        }
        .btn:hover {
            background: #1e40af;
        }
    </style>

    <div class="profile-card">
        <div class="profile-header">
            <asp:Image ID="imgPhoto" runat="server" CssClass="profile-photo" />
            <h2><asp:Label ID="lblName" runat="server" Text="--" /></h2>
            <p><asp:Label ID="lblEmail" runat="server" Text="--" /></p>
            <p><asp:Label ID="lblMobile" runat="server" Text="--" /></p>
        </div>

        <div class="info-section">
            <h3>About Me</h3>
            <p class="info-value"><asp:Label ID="lbldescription" runat="server" Text="--" /></p>
        </div>

        <div class="info-section">
            <h3>Company Details</h3>
            <div class="info-item">
                <span class="info-label">Company Name:</span>
                <span class="info-value"><asp:Label ID="lblcn" runat="server" Text="--" /></span>
            </div>
            <div class="info-item">
                <span class="info-label">Address:</span>
                <span class="info-value"><asp:Label ID="lblca" runat="server" Text="--" /></span>
            </div>
        </div>

        <div class="back-btn">
            <asp:HyperLink ID="HyperLink1" runat="server" Text="← Go Back" CssClass="btn" />
        </div>
    </div>
</asp:Content>
