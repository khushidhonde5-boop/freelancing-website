<%@ Page Title="View Payment Details" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master"
    AutoEventWireup="true" CodeFile="ViewPayment.aspx.cs" Inherits="Freelancer_ViewPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card { border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.1); margin-top: 20px; }
        .card-header { background: linear-gradient(90deg, #007bff, #00c6ff); color: #fff; font-size: 18px; font-weight: 600; padding: 12px 20px; border-radius: 12px 12px 0 0; }
        .table th { background-color: #f8f9fa; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <div class="card-header">
                💳 My Projects & Payments
            </div>
            <div class="card-body">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
                
                <!-- Projects Grid -->
                <asp:GridView ID="gvProjects" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-bordered"
                    EmptyDataText="⚠️ No projects found.">
                    <Columns>
                        <asp:BoundField DataField="Title" HeaderText="Project Title" />
                        <asp:BoundField DataField="ClientName" HeaderText="Client" />
                        <asp:BoundField DataField="BidAmount" HeaderText="Bid Amount (₹)" DataFormatString="{0:0.00}" />
                        <asp:BoundField DataField="PaidAmount" HeaderText="Paid (₹)" DataFormatString="{0:0.00}" />
                        <asp:BoundField DataField="ProjectStatus" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnMarkComplete" runat="server" Text="Mark Complete"
                                    CommandArgument='<%# Eval("ProjectId") %>' OnClick="btnMarkComplete_Click"
                                    Visible='<%# Eval("ProjectStatus").ToString().ToLower() != "completed" %>' CssClass="btn btn-success btn-sm" />
                                &nbsp;
                                <asp:Button ID="btnViewTransactions" runat="server" Text="View Transactions"
                                    CommandArgument='<%# Eval("ProjectId") %>' OnClick="btnViewTransactions_Click"
                                    CssClass="btn btn-primary btn-sm" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <hr />

                <!-- Transactions Grid -->
                <asp:Panel ID="pnlTransactions" runat="server" Visible="false">
                    <asp:GridView ID="gvTransactions" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-bordered"
                        EmptyDataText="⚠️ No transactions found.">
                        <Columns>
                            <asp:BoundField DataField="TransactionId" HeaderText="Txn ID" />
                            <asp:BoundField DataField="ProjectId" HeaderText="Project ID" />
                            <asp:BoundField DataField="FromUserId" HeaderText="Client ID" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount (₹)" DataFormatString="{0:0.00}" />
                            <asp:BoundField DataField="Gateway" HeaderText="Gateway" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:BoundField DataField="PaymentType" HeaderText="Type" />
                            <asp:BoundField DataField="RemainingAmount" HeaderText="Remaining (₹)" DataFormatString="{0:0.00}" />
                            <asp:BoundField DataField="CreatedAt" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
