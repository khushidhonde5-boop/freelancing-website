<%@ Page Title="Project Details" Language="C#" 
    MasterPageFile="~/Freelancer/FreelancerMasterPage.master" 
    AutoEventWireup="true" 
    CodeFile="ViewProjectDetails.aspx.cs" 
    Inherits="Freelancer_ViewProjectDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .profile-pic {
    border-radius: 50%;
    object-fit: cover;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
    border: 3px solid #fff;
}
.info-label {
    font-weight: 600;
    color: #495057;
}
.info-value {
    font-size: 15px;
    color: #212529;
}

        body {
            background-color: #f4f6f9;
        }

        .card.project-card {
            max-width: 900px;
            margin: 40px auto;
            border: none;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .card-header {
            background-color: #007bff;
            color: white;
            font-size: 22px;
            font-weight: bold;
            border-top-left-radius: 12px;
            border-top-right-radius: 12px;
        }

        .card-body h5 {
            color: #343a40;
            font-weight: bold;
        }

        .info-label {
            font-weight: 500;
            color: #666;
        }

        .info-value {
            font-size: 16px;
            margin-bottom: 10px;
            color: #000;
        }

        .section-divider {
            border-top: 1px solid #e0e0e0;
            margin: 20px 0;
        }

        .btn-back {
            margin-top: 20px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="card project-card">
    <div class="card-header">
        Project Details
    </div>
    <div class="card-body">
        <!-- Project Information -->
        <h5 class="mb-3 text-primary"><asp:Label ID="lblTitle" runat="server"></asp:Label></h5>

        <div class="row mb-2">
            <div class="col-sm-4 info-label">Description:</div>
            <div class="col-sm-8 info-value"><asp:Label ID="lblDescription" runat="server"></asp:Label></div>
        </div>

        <div class="row mb-2">
            <div class="col-sm-4 info-label">Budget:</div>
            <div class="col-sm-8 info-value"><asp:Label ID="lblBudget" runat="server"></asp:Label></div>
        </div>

        <div class="row mb-2">
            <div class="col-sm-4 info-label">Status:</div>
            <div class="col-sm-8 info-value"><asp:Label ID="lblStatus" runat="server"></asp:Label></div>
        </div>

        <div class="row mb-4">
            <div class="col-sm-4 info-label">Posted On:</div>
            <div class="col-sm-8 info-value"><asp:Label ID="lblCreatedAt" runat="server"></asp:Label></div>
        </div>

        <div class="section-divider"></div>

        <!-- Client Information -->
        <h5 class="mb-3 text-success">Client Information</h5>

        <div class="row align-items-center">
            <!-- Profile Photo -->
            <div class="col-md-3 text-center mb-3">
                <asp:Image ID="imgProfile" runat="server" CssClass="profile-pic" Width="150" Height="150" />
            </div>

            <!-- Client Details -->
            <div class="col-md-9">
                <div class="row mb-2">
                    <div class="col-sm-4 info-label">Client Name:</div>
                    <div class="col-sm-8 info-value"><asp:Label ID="lblClientName" runat="server"></asp:Label></div>
                </div>

                <div class="row mb-2">
                    <div class="col-sm-4 info-label">Client Mobile:</div>
                    <div class="col-sm-8 info-value"><asp:Label ID="lblMobile" runat="server"></asp:Label></div>
                </div>

                <div class="row mb-2">
                    <div class="col-sm-4 info-label">Client Email:</div>
                    <div class="col-sm-8 info-value"><asp:Label ID="lblClientEmail" runat="server"></asp:Label></div>
                </div>

                
        <div class="row mb-2">
            <div class="col-sm-4 info-label">About Me:</div>
            <div class="col-sm-8 info-value"><asp:Label ID="lblAboutClient" runat="server"></asp:Label></div>
        </div>

                <div class="row mb-2">
                    <div class="col-sm-4 info-label">Company Name:</div>
                    <div class="col-sm-8 info-value"><asp:Label ID="lblCompanyName" runat="server"></asp:Label></div>
                </div>

                <div class="row mb-2">
                    <div class="col-sm-4 info-label">Company Address:</div>
                    <div class="col-sm-8 info-value"><asp:Label ID="lblCompanyAddress" runat="server"></asp:Label></div>
                </div>
            </div>
        </div>

        <!-- Buttons -->
        <div class="mt-4 d-flex justify-content-between">
            <asp:HyperLink 
                ID="btnnext" 
                runat="server" 
                CssClass="btn btn-info">
                💼 Give Bid
            </asp:HyperLink>

            <asp:HyperLink 
                ID="btnBack" 
                runat="server" 
                NavigateUrl="~/Freelancer/ViewProjectsList.aspx" 
                CssClass="btn btn-secondary btn-back">
                ← Back to Projects
            </asp:HyperLink>
        </div>
    </div>
</div>
</asp:Content>
