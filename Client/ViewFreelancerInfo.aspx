<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="ViewFreelancerInfo.aspx.cs" Inherits="Client_ViewFreelancerInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background-color: #f5f5f5;
        }

        .resume {
            max-width: 900px;
            margin: 40px auto;
            display: grid;
            grid-template-columns: 1fr 2fr;
            background-color: #fff;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 8px 20px rgba(0,0,0,0.1);
        }

        .sidebar {
            background-color: #d9e3d6;
            padding: 30px;
            text-align: center;
        }

        .sidebar img {
            width: 120px;
            height: 120px;
            border-radius: 50%;
            border: 4px solid #a8c1a3;
            margin-bottom: 20px;
        }

        .sidebar h2 {
            margin: 10px 0 5px;
            font-size: 22px;
            font-weight: 700;
        }

        .sidebar p {
            margin: 0 0 15px;
            font-size: 14px;
            color: #555;
        }

        .sidebar h3 {
            font-size: 16px;
            margin: 20px 0 10px;
            text-align: left;
        }

        .sidebar ul {
            list-style: none;
            padding: 0;
            margin: 0;
            text-align: left;
        }

        .sidebar ul li {
            margin-bottom: 10px;
            font-size: 14px;
            color: #333;
        }

        .sidebar ul li span {
            font-weight: bold;
        }

        .main {
            padding: 30px;
        }

        .main h2 {
            margin: 0;
            font-size: 24px;
            font-weight: 700;
        }

        .main h4 {
            margin: 5px 0 20px;
            font-weight: 400;
            color: #555;
        }

        .section {
            margin-bottom: 25px;
        }

        .section h3 {
            font-size: 18px;
            border-bottom: 2px solid #ccc;
            padding-bottom: 5px;
            margin-bottom: 10px;
            color: #333;
        }

        .section p {
            font-size: 14px;
            color: #555;
            margin-bottom: 10px;
        }

        .section ul {
            list-style: none;
            padding-left: 0;
            margin: 0;
        }

        .section ul li {
            margin-bottom: 8px;
            font-size: 14px;
            line-height: 1.5;
        }

        .work-title {
            font-weight: bold;
            color: #222;
        }

        .work-company {
            font-style: italic;
            font-size: 13px;
            color: #666;
        }

        .education-degree {
            font-weight: bold;
        }

        .education-school {
            font-style: italic;
            font-size: 13px;
            color: #666;
        }

        @media (max-width: 768px) {
            .resume {
                grid-template-columns: 1fr;
            }
            .sidebar {
                text-align: center;
            }
            .sidebar h3, .sidebar ul {
                text-align: center;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="resume" runat="server">
        <!-- Sidebar -->
        <div class="sidebar">
            <asp:Image ID="imgPhoto" runat="server" CssClass="profile-photo" Width="120px" Height="120px" />
            <h2><asp:Label ID="lblName" runat="server" Text="Name"></asp:Label></h2>
            <p><asp:Label ID="lblRole" runat="server" Text="Role"></asp:Label></p>

            <h3>Contact</h3>
            <ul>
                <li>Document: <span><asp:HyperLink ID="lnkdoc" runat="server" NavigateUrl="#" Target="_blank">View Document</asp:HyperLink></span></li>

                <li>Website: <span><asp:HyperLink ID="lnkPortfolio" runat="server" NavigateUrl="#" Target="_blank">Portfolio</asp:HyperLink></span></li>
                <li>Address:<asp:Label ID="lbladdress" runat="server" Text=""></asp:Label></li>
                <li>Phone: <span><asp:Label ID="lblMobile" runat="server" Text="Mobile"></asp:Label></span></li>
                <li>Email: <span><asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label></span></li>
            </ul>

            <h3>Skills:</h3>
            <ul>
                <asp:Label ID="lblSkills" runat="server"></asp:Label>
            </ul>
        </div>

        <!-- Main Content -->
        <div class="main">
            <h2><asp:Label ID="lblNameMain" runat="server" Text="Name"></asp:Label></h2>
            <h4><asp:Label ID="lblRoleMain" runat="server" Text="Role"></asp:Label></h4>

            <div class="section">
                <h3>Profile</h3>
                <p><asp:Label ID="lbldescription" runat="server" Text="Profile description"></asp:Label></p>
            </div>

<div class="section">
    <h3>Experience</h3>
    <ul class="experience-list">
        <li>
            <div class="work-title">
                <asp:Label ID="lblCurrentRole" runat="server" CssClass="work-title"></asp:Label>
            </div>
            <div class="work-company">
                <asp:Label ID="lblCompanyName" runat="server" CssClass="work-company"></asp:Label>
                <span class="work-dates">
                    <asp:Label ID="lblExperienceYears" runat="server"></asp:Label> Years
                </span>
            </div>
            <p>
                <ul>
                    <li><strong>Companies:</strong> <asp:Label ID="lblFdescription" runat="server"></asp:Label></li>
                </ul>
            </p>
        </li>
    </ul>
</div>
        </div>
    </div>
                <asp:HyperLink ID="HyperLink1" runat="server" Text="Go Back" CssClass="btn btn-danger" />

</asp:Content>
