<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="AdminDashboard.aspx.cs" Inherits="Admin_AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f5f7fa;
            font-family: 'Segoe UI', sans-serif;
        }

        .dashboard-container {
            margin: 30px auto;
            max-width: 1200px;
        }

        .card {
            border-radius: 15px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.08);
            transition: 0.3s;
            cursor: pointer;
            text-decoration: none;
        }

        .card:hover {
            transform: translateY(-7px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
        }

        .card h5 {
            font-weight: 600;
            margin-bottom: 10px;
        }

        .card-value {
            font-size: 2.5rem;
            font-weight: 700;
        }

        .header h2 {
            font-weight: 700;
            color: #333;
        }

        /* Section titles */
        .section-title {
            margin: 40px 0 20px;
            font-size: 1.3rem;
            font-weight: 600;
            color: #444;
        }

        /* Card gradients */
        .bg-gradient-blue { background: linear-gradient(45deg, #007bff, #00c6ff); color: #fff; }
        .bg-gradient-green { background: linear-gradient(45deg, #28a745, #85e085); color: #fff; }
        .bg-gradient-red { background: linear-gradient(45deg, #dc3545, #ff7b7b); color: #fff; }
        .bg-gradient-yellow { background: linear-gradient(45deg, #ffc107, #ffeb7b); color: #333; }
        .bg-gradient-purple { background: linear-gradient(45deg, #6f42c1, #c987ff); color: #fff; }
    </style>

    <div class="dashboard-container">
        <div class="header text-center">
            <h4>Admin Dashboard</h4>
            <hr />
        </div>

        <!-- Freelancers Stats -->
        <div class="section-title">Freelancers Overview</div>
        <div class="row g-4">
            <div class="col-md-3">
                <a href="ManageUsers.aspx?role=Freelancer" class="card p-4 text-center bg-gradient-blue">
                    <h5>Total Freelancers</h5>
                    <asp:Label ID="lblFreelancers" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=approved&role=Freelancer" class="card p-4 text-center bg-gradient-green">
                    <h5>Approved Freelancers</h5>
                    <asp:Label ID="lblApproved" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=rejected&role=Freelancer" class="card p-4 text-center bg-gradient-red">
                    <h5>Rejected Freelancers</h5>
                    <asp:Label ID="lblRejected" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=pending&role=Freelancer" class="card p-4 text-center bg-gradient-yellow">
                    <h5>Pending Freelancers</h5>
                    <asp:Label ID="lblPending" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
        </div>

        <!-- Clients Stats -->
        <div class="section-title">Clients Overview</div>
        <div class="row g-4">
            <div class="col-md-3">
                <a href="ManageUsers.aspx?role=Client" class="card p-4 text-center bg-gradient-purple">
                    <h5>Total Clients</h5>
                    <asp:Label ID="lblClients" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=approved&role=Client" class="card p-4 text-center bg-gradient-green">
                    <h5>Approved Clients</h5>
                    <asp:Label ID="lblApprovedClients" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=rejected&role=Client" class="card p-4 text-center bg-gradient-red">
                    <h5>Rejected Clients</h5>
                    <asp:Label ID="lblRejectedClients" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="ManageUsers.aspx?status=pending&role=Client" class="card p-4 text-center bg-gradient-yellow">
                    <h5>Pending Clients</h5>
                    <asp:Label ID="lblPendingClients" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
        </div>

        <!-- Projects & Payments -->
        <div class="section-title">Projects & Payments</div>
        <div class="row g-4">
            <div class="col-md-3">
                <a href="ProjectManage.aspx" class="card p-4 text-center bg-gradient-blue">
                    <h5>Total Projects</h5>
                    <asp:Label ID="lblProjects" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="AdminTransactions.aspx?type=advance" class="card p-4 text-center bg-gradient-purple">
                    <h5>Advance Payments</h5>
                    <asp:Label ID="lblAdvancePayments" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="AdminTransactions.aspx?type=final" class="card p-4 text-center bg-gradient-green">
                    <h5>Final Payments</h5>
                    <asp:Label ID="lblFinalPayments" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
            <div class="col-md-3">
                <a href="Report.aspx" class="card p-4 text-center bg-gradient-red">
                    <h5>Total Transactions</h5>
                    <asp:Label ID="lblTransactions" runat="server" CssClass="card-value"></asp:Label>
                </a>
            </div>
        </div>
    </div>
</asp:Content>

