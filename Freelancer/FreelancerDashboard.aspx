<%@ Page Title="" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master" AutoEventWireup="true" CodeFile="FreelancerDashboard.aspx.cs" Inherits="Freelancer_FreelancerDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        .dashboard-container {
            max-width: 1200px;
            margin: 50px auto;
            padding: 20px;
        }

        .welcome-card {
            background: #f8f9fa;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            margin-bottom: 40px;
            text-align: center;
        }
        .welcome-card h2 {
            font-weight: 700;
            color: #4F46E5;
        }

        .action-cards {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            justify-content: center;
            margin-bottom: 40px;
        }
        .card {
            flex: 1 1 250px;
            max-width: 300px;
            padding: 25px 20px;
            border-radius: 12px;
            background: #fff;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            text-align: center;
            transition: transform 0.3s;
        }
        .card:hover {
            transform: translateY(-8px);
        }
        .card i {
            font-size: 40px;
            color: #4F46E5;
            margin-bottom: 15px;
        }
        .card h5 {
            font-weight: 600;
            margin-bottom: 10px;
        }
        .card p {
            font-size: 14px;
            color: #555;
        }
        .card a {
            display: inline-block;
            margin-top: 10px;
            color: #4F46E5;
            font-weight: 500;
            text-decoration: none;
        }
        .card a:hover {
            text-decoration: underline;
        }

        /* Profile update card */
        .profile-update {
            background: #fff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
            max-width: 600px;
            margin: 0 auto;
        }
        .profile-update h4 {
            color: #4F46E5;
            font-weight: 600;
            margin-bottom: 20px;
        }
        .profile-update .form-group label {
            font-weight: 500;
        }
    </style>

    <div class="dashboard-container">
        <!-- Welcome -->
        <div class="welcome-card">
            <h2>Welcome, <% =Session["UserName"] %>!</h2>
            <p>Here you can manage your projects, view freelancers, and track progress.</p>
        </div>

        <!-- Action Cards -->
        <div class="action-cards">
            <div class="card">
                <i class="fa fa-plus-circle"></i>
                <h5>Post New Project</h5>
                <p>Create and post a new project to find the best freelancers.</p>
                <a href="ViewProjectsList.aspx">Go</a>
            </div>

            <div class="card">
                <i class="fa fa-user"></i>
                <h5>View Clients</h5>
                <p>Check client profiles and proposals for your projects.</p>
                <a href="ViewProjectsList.aspx">Go</a>
            </div>

            <div class="card">
                <i class="fa fa-tasks"></i>
                <h5>Track Projects</h5>
                <p>Monitor progress of ongoing projects and deadlines.</p>
                <a href="ProjectStatusTracker.aspx">Go</a>
            </div>

            <div class="card">
                <i class="fa fa-credit-card"></i>
                <h5>Payments</h5>
                <p>Make payments and manage invoices securely.</p>
                <a href="ViewPayment.aspx">Go</a>
            </div>
        </div>

        <!-- Profile Update Section -->
    </div>
</asp:Content>
