<%@ Page Title="View My Bids" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master" AutoEventWireup="true" CodeFile="ViewRequests.aspx.cs" Inherits="Freelancer_ViewRequests" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Page container */
        .dashboard-container {
            padding: 40px 20px;
        }

        /* Heading */
        .section-title {
            font-size: 28px;
            font-weight: 600;
            color: #212529;
            margin-bottom: 30px;
        }

        /* Bootstrap-style modern table */
        .modern-table {
            border-collapse: separate;
            border-spacing: 0;
            width: 100%;
            border: 1px solid #dee2e6;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 2px 6px rgba(0,0,0,0.05);
        }

        .modern-table thead {
            background-color: #f8f9fa;
        }

        .modern-table th,
        .modern-table td {
            padding: 14px;
            text-align: center;
            vertical-align: middle;
            border-bottom: 1px solid #dee2e6;
        }

        .modern-table th {
            font-weight: bold;
            font-size: 14px;
            color: #495057;
        }

        .modern-table tbody tr:hover {
            background-color: #f1f3f5;
        }

        /* Status badges */
        .status-badge {
            display: inline-block;
            padding: 6px 12px;
            font-size: 13px;
            border-radius: 30px;
            color: #fff;
            font-weight: 500;
        }

        .status-pending {
            background-color: #ffc107;
        }

        .status-approved {
            background-color: #28a745;
        }

        .status-rejected {
            background-color: #dc3545;
        }

        /* Responsive table */
        .table-wrapper {
            overflow-x: auto;
            border-radius: 8px;
        }

        /* Scrollbar style for mobile UX */
        .table-wrapper::-webkit-scrollbar {
            height: 6px;
        }

        .table-wrapper::-webkit-scrollbar-thumb {
            background-color: #ccc;
            border-radius: 3px;
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <%-- <style>
        /* Heading styling */
        h2 {
            font-weight: 600;
            color: #333;
        }

        /* Customize GridView header */
        .table thead th {
            background-color: #f8f9fa;
            font-weight: bold;
            text-align: center;
        }

        /* Center all cells */
        .table td, .table th {
            vertical-align: middle !important;
            text-align: center;
        }

        /* Zebra striping (overrides Bootstrap if needed) */
        .table-striped tbody tr:nth-of-type(odd) {
            background-color: #f2f2f2;
        }

        /* Responsive spacing */
        .container {
            padding: 20px;
        }

        /* Optional: badge styling for status */
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            color: #fff;
            font-size: 0.9rem;
        }

        .status-pending {
            background-color: #ffc107;
        }

        .status-approved {
            background-color: #28a745;
        }

        .status-rejected {
            background-color: #dc3545;
        }
    </style>--%>
    <div class="dashboard-container">

        <div class="table-wrapper">
       <asp:GridView ID="gvProposals" runat="server" AutoGenerateColumns="False" CssClass="table modern-table">
    <Columns>
        <%-- Project Details --%>
        <asp:BoundField DataField="Title" HeaderText="Project Title" />
        <asp:BoundField DataField="Description" HeaderText="Description" />
        <asp:BoundField DataField="Budget" HeaderText="Project Budget" DataFormatString="₹{0:N2}" />
        <asp:BoundField DataField="ProjectStatus" HeaderText="Project Status" />
        <asp:BoundField DataField="Approval" HeaderText="Admin Approval" />
        <asp:BoundField DataField="CreatedAt" HeaderText="Created On" DataFormatString="{0:dd MMM yyyy}" />

        <%-- Proposal Details --%>
        <asp:BoundField DataField="BidAmount" HeaderText="Your Bid" DataFormatString="₹{0:N2}" />
        <asp:BoundField DataField="Timeline" HeaderText="Timeline (Days)" />
        <asp:BoundField DataField="Message" HeaderText="Message" />
        <asp:BoundField DataField="SubmittedAt" HeaderText="Submitted At" DataFormatString="{0:dd MMM yyyy}" />

        <%-- Proposal Status with badge --%>
        <asp:TemplateField HeaderText="Proposal Status">
            <ItemTemplate>
                <asp:Label ID="lblStatus" runat="server"
                    Text='<%# Eval("Status") %>'
                    CssClass='<%# GetStatusClass(Eval("Status").ToString()) %>'>
                </asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

        </div>
    </div>

</asp:Content>
