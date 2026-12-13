<%@ Page Title="Freelancer Payment Status" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master"
    AutoEventWireup="true" CodeFile="~/Freelancer/ProjectStatus.aspx.cs" Inherits="Freelancer_ProjectStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .project-card { border-radius: 12px; box-shadow: 0 4px 10px rgba(0,0,0,0.08); margin-bottom: 20px; padding: 15px; }
        .status-badge { padding: 5px 12px; border-radius: 15px; font-weight: 500; color: #fff; }
        .status-pending { background: #ffc107; }
        .status-approved { background: #28a745; }
        .status-inprogress { background: #17a2b8; }
        .status-completed { background: #6c757d; }
        .payment-info { margin-top: 10px; background: #f8f9fa; padding: 10px; border-radius: 8px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h4>📌 My Completed Projects & Payments</h4>
        <asp:Repeater ID="rptProjects" runat="server">
            <ItemTemplate>
                <div class="project-card">
                    <h5>
                        <%# Eval("Title") %> 
                        <span class='status-badge <%# GetStatusClass(Eval("Status").ToString()) %>'>
                            <%# Eval("Status") %>
                        </span>
                    </h5>

                    <p><strong>Bid Amount:</strong> ₹<%# Eval("BidAmount") %></p>
                    
                    <div class="payment-info">
                        <p><strong>Total Paid:</strong> ₹<%# Eval("PaidAmount") %></p>
                        <p><strong>Remaining:</strong> ₹<%# Eval("RemainingAmount") %></p>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
