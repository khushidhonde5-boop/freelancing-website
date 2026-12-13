<%@ Page Title="Payment Details" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master"
    AutoEventWireup="true" CodeFile="ViewPaymentDetails.aspx.cs" Inherits="Client_ViewPaymentDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card { border-radius: 10px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); margin-top: 20px; }
        .card-header { background-color: #007bff; color: white; font-weight: bold; }
        .label { font-weight: 600; }
        .btn.disabled, .btn:disabled { opacity: 0.6; cursor: not-allowed; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">

        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-bold" Visible="false"></asp:Label>

        <div class="card">
            <div class="card-header">
                💼 Project Payment Details
            </div>
            <div class="card-body">
                <p><span class="label">Project:</span> <asp:Label ID="lblProjectTitle" runat="server" /></p>
                <p><span class="label">Freelancer:</span> <asp:Label ID="lblFreelancerName" runat="server" /></p>
                <p><span class="label">Total Bid Amount:</span> ₹<asp:Label ID="lblBidAmount" runat="server" /></p>
                <p><span class="label">Amount Paid:</span> ₹<asp:Label ID="lblPaid" runat="server" /></p>
                <p><span class="label">Remaining Amount:</span> ₹<asp:Label ID="lblRemaining" runat="server" /></p>
              <%--  <p><span class="label">Project Status:</span> <asp:Label ID="lblProjectStatus" runat="server" /></p>--%>

                <asp:Button ID="btnPayRemaining" runat="server" CssClass="btn btn-success mt-3"
                    Text="💰 Pay Remaining Amount" OnClick="btnPayRemaining_Click" Enabled="false" />
            </div>
        </div>

        <hr />
        <h5 class="mt-4">💰 Transaction History</h5>

        <asp:Panel ID="pnlTransactions" runat="server" Visible="false">
            <asp:Repeater ID="rptTransactions" runat="server">
                <HeaderTemplate>
                    <table class="table table-striped table-bordered">
                        <thead class="table-primary">
                            <tr>
                                <th>Txn ID</th>
                                <th>Amount (₹)</th>
                                <th>Gateway</th>
                                <th>Status</th>
                                <th>Type</th>
                                <th>Remaining</th>
                                <th>Date</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td><%# Eval("TransactionId") %></td>
                        <td><%# Eval("Amount", "{0:0.00}") %></td>
                        <td><%# Eval("Gateway") %></td>
                        <td><%# Eval("Status") %></td>
                        <td><%# Eval("PaymentType") %></td>
                        <td><%# Eval("RemainingAmount", "{0:0.00}") %></td>
                        <td><%# Eval("CreatedAt", "{0:dd MMM yyyy HH:mm}") %></td>
                    </tr>
                </ItemTemplate>

                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </asp:Panel>

    </div>

</asp:Content>
