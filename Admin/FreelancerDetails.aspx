<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="FreelancerDetails.aspx.cs" Inherits="Admin_FreelancerDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        body {
            font-family: 'Poppins', 'Segoe UI', sans-serif;
            background: #f0f2f5;
        }
        .resume-container {
            max-width: 1000px;
            margin: 40px auto;
            display: flex;
            border-radius: 14px;
            overflow: hidden;
            box-shadow: 0 10px 35px rgba(0,0,0,0.2);
            background: #fff;
        }
        .resume-left {
            width: 32%;
            background: linear-gradient(180deg, #34495e, #2c3e50);
            padding: 40px 25px;
            text-align: center;
            color: #fff;
        }
        .resume-left img {
            width: 160px;
            height: 160px;
            border-radius: 50%;
            border: 5px solid #1abc9c;
            margin-bottom: 20px;
            object-fit: cover;
        }
        .resume-left h2 {
            font-size: 22px;
            margin-bottom: 5px;
            font-weight: 700;
        }
        .resume-left p {
            font-size: 14px;
            margin-bottom: 12px;
            opacity: 0.9;
        }
        .resume-section {
            margin: 25px 0;
            text-align: left;
        }
        .resume-section h3 {
            font-size: 15px;
            font-weight: 700;
            color: #1abc9c;
            margin-bottom: 12px;
            border-bottom: 1px solid rgba(255,255,255,0.2);
            padding-bottom: 6px;
        }
        .resume-section ul {
            list-style: none;
            padding: 0;
        }
        .resume-section ul li {
            font-size: 13px;
            margin-bottom: 8px;
            opacity: 0.95;
        }
        .resume-right {
            width: 68%;
            padding: 40px 50px;
        }
        .resume-right h1 {
            font-size: 30px;
            font-weight: 700;
            margin-bottom: 6px;
            color: #2c3e50;
        }
        .resume-right h2 {
            font-size: 18px;
            font-weight: 500;
            color: #1abc9c;
            margin-bottom: 30px;
        }
        .resume-right .section {
            margin-bottom: 35px;
        }
        .resume-right .section h3 {
            font-size: 17px;
            font-weight: 700;
            margin-bottom: 12px;
            color: #34495e;
            border-left: 5px solid #1abc9c;
            padding-left: 12px;
        }
        .resume-right .section p {
            font-size: 14px;
            margin-bottom: 10px;
            color: #444;
            line-height: 1.6;
        }
        .btn-back {
            display: inline-block;
            margin-top: 10px;
            padding: 10px 18px;
            background: #1abc9c;
            color: #fff;
            border-radius: 6px;
            text-decoration: none;
            font-size: 14px;
            transition: 0.3s;
        }
        .btn-back:hover {
            background: #16a085;
        }
    </style>

    <div class="resume-container">
        <!-- Left Panel -->
        <div class="resume-left">
            <asp:Image ID="imgPhoto" runat="server" AlternateText="Profile Photo" />
            <h2><asp:Label ID="lblName" runat="server" Text="--" /></h2>
            <p><asp:Label ID="lblEmail" runat="server" Text="--" /></p>
            <p><asp:Label ID="lblMobile" runat="server" Text="--" /></p>
            
            <div class="resume-section">
                <h3>🏢 COMPANY</h3>
                <p><asp:Label ID="lblCompanyName" runat="server" Text="" /></p>
            </div>

            <div class="resume-section">
                <h3>⚡ SKILLS</h3>
                <ul>
                    <li><asp:Label ID="lblSkills" runat="server" Text="--" /></li>
                </ul>
            </div>

            <div class="resume-section">
                <h3>🌍 LANGUAGES</h3>
                <ul>
                    <li>English</li>
                    <li>Hindi</li>
                </ul>
            </div>
        </div>

        <!-- Right Panel -->
        <div class="resume-right">
            <h1><asp:Label ID="lblName2" runat="server" Text="" /></h1>
            <h2>Freelancer Profile</h2>

            <div class="section">
                <h3>👤 PROFILE</h3>
                <p><asp:Label ID="lblFdescription" runat="server" Text="--" /></p>
            </div>

            <div class="section">
                <h3>💼 EXPERIENCE</h3>
                <p><strong>Experience (Years): </strong><asp:Label ID="lblExperienceYears" runat="server" Text="--" /></p>
                <p><strong>Current Role: </strong><asp:Label ID="lblFcurrentrole" runat="server" Text="--" /></p>
                <p><asp:HyperLink ID="lnkPortfolio" runat="server" Text="View Portfolio" Target="_blank" /></p>
                <p><asp:HyperLink ID="lnkdoc" runat="server" Text="View Document" Target="_blank" /></p>

            </div>

            <div class="section">
                <asp:HyperLink ID="HyperLink1" runat="server" Text="⬅ Go Back" CssClass="btn-back" NavigateUrl="~/Admin/ViewFreelancers.aspx" />
            </div>
        </div>
    </div>
</asp:Content>
