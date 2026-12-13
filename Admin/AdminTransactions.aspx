<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="AdminTransactions.aspx.cs" Inherits="Admin_AdminTransactions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background: #f5f7fa; font-family: 'Segoe UI', sans-serif; }
        .container { margin-top: 40px; }
        h2 { text-align: center; margin-bottom: 30px; }
        .gridview th { background: #007bff; color: white; }
        .gridview td, .gridview th { text-align: center; }
    </style>
      <div class="container">
            <h2>All Transactions</h2>
            <asp:GridView ID="gvTransactions" runat="server" CssClass="table table-bordered table-striped gridview"
                AutoGenerateColumns="False" EmptyDataText="No transactions found">
                <Columns>
                    <asp:BoundField DataField="TransactionId" HeaderText="Transaction ID" />
                    <asp:BoundField DataField="ProjectTitle" HeaderText="Project" />
                    <asp:BoundField DataField="ClientName" HeaderText="Client" />
                    <asp:BoundField DataField="FreelancerName" HeaderText="Freelancer" />
                    <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="PaymentType" HeaderText="Payment Type" />
                    <asp:BoundField DataField="Gateway" HeaderText="Gateway" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="CreatedAt" HeaderText="Date" DataFormatString="{0:dd MMM yyyy HH:mm}" />
                </Columns>
            </asp:GridView>
        </div>
</asp:Content>

