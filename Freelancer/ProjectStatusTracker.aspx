<%@ Page Title="Freelancer Project Tracking" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master"
    AutoEventWireup="true" CodeFile="~/Freelancer/ProjectStatusTracker.aspx.cs" Inherits="Freelancer_ProjectStatusTracker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .project-card {
            border-radius: 12px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.08);
            margin-bottom: 20px;
            padding: 15px;
            background: #fff;
        }
        .status-badge {
            padding: 5px 12px;
            border-radius: 15px;
            font-weight: 500;
            color: #fff;
        }
        .status-pending { background: #ffc107; }
        .status-approved { background: #28a745; }
        .status-inprogress { background: #17a2b8; }
        .status-completed { background: #6c757d; }
        .chat-box {
            border: 1px solid #dee2e6;
            border-radius: 10px;
            max-height: 300px;
            overflow-y: auto;
            padding: 10px;
            margin-bottom: 10px;
            background-color: #f8f9fa;
        }
        .chat-message { margin-bottom: 8px; }
        .chat-message.client { text-align: left; color: #007bff; }
        .chat-message.freelancer { text-align: right; color: #28a745; }
        .payment-info {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 10px;
            margin: 10px 0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h4 class="mb-4">📌 My Projects & Payments</h4>

        <div class="row">
            <asp:Repeater ID="rptFreelancerProjects" runat="server">
                <ItemTemplate>
                    <div class="col-md-6">
                        <div class="project-card">
                            <h5>
                                <%# Eval("Title") %>
                                <span class='status-badge <%# GetStatusClass(Eval("Status").ToString()) %>'>
                                    <%# Eval("Status") %>
                                </span>
                            </h5>
                            <p>
                                <strong>Bid Amount:</strong> ₹<%# Eval("BidAmount") %> | 
                                <strong>Client:</strong> <%# Eval("ClientId") %>
                            </p>

                            <!-- Payment Info -->
                            <div class="payment-info">
                                <%-- Example fields if you later add PaidAmount, RemainingAmount --%>
                                <%-- <p><strong>Total Bid:</strong> ₹<%# Eval("BidAmount") %></p> --%>
                                <%-- <p><strong>Received:</strong> ₹<%# Eval("PaidAmount") %></p> --%>
                                <%-- <p><strong>Pending:</strong> ₹<%# Eval("RemainingAmount") %></p> --%>
                            </div>

                            <!-- Chat Messages -->
                            <div class="chat-box">
                                <asp:Repeater ID="rptMessages" runat="server" DataSource='<%# Eval("Messages") %>'>
                                    <ItemTemplate>
                                        <div class='chat-message <%# Eval("SenderRole").ToString().ToLower() %>'>
                                            <strong><%# Eval("SenderName") %>:</strong> <%# Eval("MessageText") %>
                                            <small class="text-muted">(<%# Eval("SentAt", "{0:dd-MMM-yyyy HH:mm}") %>)</small>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>

                            <!-- Send Message -->
                            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control mb-2"
                                         Placeholder="Type your reply..."></asp:TextBox>
                            <asp:Button ID="btnSendMessage" runat="server" CssClass="btn btn-success btn-sm"
                                        Text="Reply" CommandName="SendMessage"
                                        CommandArgument='<%# Eval("ProjectId") %>'
                                        OnClick="btnSendMessage_Click" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
