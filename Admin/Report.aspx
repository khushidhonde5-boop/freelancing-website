<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="Admin_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f5f7fa;
            font-family: 'Segoe UI', sans-serif;
        }

        .container {
            margin-top: 40px;
            max-width: 1200px;
        }

        h2 {
            text-align: center;
            margin-bottom: 30px;
            font-weight: 700;
            color: #333;
        }

        /* Totals Cards */
        .totals {
            display: flex;
            justify-content: center;
            gap: 20px;
            flex-wrap: wrap;
            margin-bottom: 30px;
        }

        .total-card {
            background: #fff;
            border-radius: 12px;
            padding: 20px 30px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.08);
            text-align: center;
            transition: 0.3s;
            min-width: 250px;
        }

        .total-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 6px 20px rgba(0,0,0,0.15);
        }

        .total-label {
            font-weight: 600;
            font-size: 1.1rem;
            margin-bottom: 5px;
            color: #555;
        }

        .total-value {
            font-size: 1.6rem;
            font-weight: 700;
            color: #007bff;
        }

        /* Filters */
        .filter-card {
            border-radius: 12px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.08);
            padding: 15px;
            background: #fff;
            transition: 0.3s;
            margin-bottom: 20px;
        }

        .filter-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 6px 20px rgba(0,0,0,0.15);
        }

        .filter-label {
            font-weight: 600;
            margin-bottom: 5px;
            color: #444;
        }

        /* GridView */
        .gridview th {
            background: linear-gradient(90deg, #007bff, #00c6ff);
            color: white;
            text-align: center;
        }

        .gridview td {
            text-align: center;
            vertical-align: middle;
        }

        .gridview tr:hover {
            background-color: #f1faff;
        }

        @media (max-width: 768px) {
            .totals {
                flex-direction: column;
                gap: 15px;
            }
        }
    </style>

    <div class="container">
       <%-- <h2>Admin Transactions Report</h2>--%>

        <!-- Totals at Top -->
        <div class="totals">
            <div class="total-card">
                <div class="total-label">Total Advance Payments</div>
                <asp:Label ID="lblTotalAdvance" runat="server" CssClass="total-value" Text="₹ 2,350.00"></asp:Label>
            </div>
            <div class="total-card">
                <div class="total-label">Total Final Payments</div>
                <asp:Label ID="lblTotalFinal" runat="server" CssClass="total-value" Text="₹ 2,650.00"></asp:Label>
            </div>
        </div>

        <!-- Filters -->
        <div class="row g-3 mb-3">
            <div class="col-md-3">
                <div class="filter-card">
                    <div class="filter-label">Filter by Client</div>
                    <asp:DropDownList ID="ddlClient" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" CssClass="form-control">
                        <asp:ListItem Text="All Clients" Value="0" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-3">
                <div class="filter-card">
                    <div class="filter-label">Filter by Freelancer</div>
                    <asp:DropDownList ID="ddlFreelancer" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" CssClass="form-control">
                        <asp:ListItem Text="All Freelancers" Value="0" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-3">
                <div class="filter-card">
                    <div class="filter-label">Filter by Payment Type</div>
                    <asp:DropDownList ID="ddlPaymentType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" CssClass="form-control">
                        <asp:ListItem Text="All" Value="" />
                        <asp:ListItem Text="Advance" Value="Advance" />
                        <asp:ListItem Text="Final" Value="Final" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="col-md-3">
                <div class="filter-card">
                    <div class="filter-label">Filter by Status</div>
                    <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" CssClass="form-control">
                        <asp:ListItem Text="All" Value="" />
                        <asp:ListItem Text="Success" Value="Success" />
                        <asp:ListItem Text="Failed" Value="Failed" />
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <!-- Transactions Grid -->
        <asp:GridView ID="gvReport" runat="server" CssClass="table table-bordered table-striped gridview"
            AutoGenerateColumns="False" EmptyDataText="No transactions found">
            <Columns>
                <asp:BoundField DataField="TransactionId" HeaderText="ID" />
                <asp:BoundField DataField="ProjectTitle" HeaderText="Project" />
                <asp:BoundField DataField="ClientName" HeaderText="Client" />
                <asp:BoundField DataField="FreelancerName" HeaderText="Freelancer" />
                <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" />
                <asp:BoundField DataField="PaymentType" HeaderText="Type" />
                <asp:BoundField DataField="Gateway" HeaderText="Gateway" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="CreatedAt" HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
