<%@ Page Title="Freelancer Profile" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="ViewFreelancerlist.aspx.cs" Inherits="Client_ViewFreelancerlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" />
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background: #f5f7fa;
        }

        .resume-container {
            max-width: 850px;
            margin: 40px auto;
            background: #fff;
            border-radius: 10px;
            box-shadow: 0 6px 20px rgba(0,0,0,0.12);
            overflow: hidden;
        }

        /* Header */
        .resume-header {
            display: flex;
            align-items: center;
            padding: 30px;
            border-bottom: 4px solid #e11d48;
        }
        .resume-header img {
            width: 130px;
            height: 130px;
            border-radius: 50%;
            margin-right: 25px;
            object-fit: cover;
            border: 4px solid #e11d48;
        }
        .resume-header h1 {
            margin: 0;
            font-size: 28px;
            font-weight: 700;
            color: #1e293b;
        }
        .resume-header h3 {
            margin: 5px 0 10px;
            font-weight: 500;
            color: #e11d48;
        }
        .resume-header p {
            margin: 3px 0;
            font-size: 14px;
            color: #475569;
        }

        /* Summary */
        .summary {
            background: #e11d48;
            color: #fff;
            padding: 18px 30px;
            font-size: 15px;
        }

        /* Sections */
        .resume-section {
            padding: 25px 30px;
        }
        .resume-section h2 {
            font-size: 20px;
            margin-bottom: 15px;
            color: #e11d48;
            border-bottom: 2px solid #e11d48;
            display: inline-block;
            padding-bottom: 3px;
        }
        .resume-section p {
            margin: 8px 0;
            color: #334155;
            font-size: 15px;
        }

        /* Skills block */
        .skills-box {
            background: #fdf2f8;
            padding: 20px;
            border-radius: 8px;
        }

        /* Buttons */
        .btn-custom {
            display: inline-block;
            margin: 15px 8px 0;
            padding: 10px 18px;
            font-size: 14px;
            font-weight: 600;
            border-radius: 6px;
            background: #e11d48;
            color: #fff !important;
            text-decoration: none;
        }
        .btn-custom:hover {
            background: #be123c;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="resume-container">
        <!-- Header -->
        <div class="resume-header">
            <asp:Image ID="imgPhoto" runat="server" />
            <div>
                <h1><asp:Label ID="lblName" runat="server" Text="--" /></h1>
                <h3>Freelancer</h3>
                <p><i class="bi bi-envelope"></i> <asp:Label ID="lblEmail" runat="server" Text="--" /></p>
                <p><i class="bi bi-telephone"></i> <asp:Label ID="lblMobile" runat="server" Text="--" /></p>
            </div>
        </div>

        <!-- Summary -->
        <div class="summary">
            <asp:Label ID="lbldescription" runat="server" 
                Text="Resourceful and diligent freelancer with experience in delivering quality projects." />
        </div>

        <!-- Experience -->
        <div class="resume-section">
            <h2>Experience</h2>
            <p><strong>Years of Experience:</strong> <asp:Label ID="lblExperience" runat="server" Text="--" /></p>
        </div>

        <!-- Skills -->
        <div class="resume-section">
            <h2>Skills</h2>
            <div class="skills-box">
                <asp:Label ID="lblSkills" runat="server" Text="--" />
            </div>
        </div>

        <!-- Portfolio -->
        <div class="resume-section" style="text-align:center;">
            <asp:HyperLink ID="lnkPortfolio" runat="server" Text="View Portfolio" Target="_blank" CssClass="btn-custom" />
            <asp:HyperLink ID="HyperLink1" runat="server" Text="Go Back" CssClass="btn-custom" />
        </div>
    </div>
</asp:Content>
