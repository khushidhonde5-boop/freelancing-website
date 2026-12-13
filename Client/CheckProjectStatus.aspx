<%@ Page Title="Client Project Payments" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master"
    AutoEventWireup="true" CodeFile="~/Client/CheckProjectStatus.aspx.cs" Inherits="Client_CheckProjectStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .project-card { border-radius: 12px; box-shadow: 0 4px 10px rgba(0,0,0,0.08); margin-bottom: 20px; padding: 15px; }
        .status-badge { padding: 5px 12px; border-radius: 15px; font-weight: 500; color: #fff; }
        .status-pending { background: #ffc107; }
        .status-approved { background: #28a745; }
        .status-inprogress { background: #17a2b8; }
        .status-completed { background: #6c757d; }
        .payment-btn { margin-top: 10px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <asp:Label ID="lblDebug" runat="server" ForeColor="Red"></asp:Label>

        <h4>📌 My Projects & Payments</h4>
        <asp:Repeater ID="rptProjects" runat="server" OnItemCommand="rptProjects_ItemCommand">
            <ItemTemplate>
                <div class="project-card">
                    <h5>
                        <%# Eval("Title") %> 
                        <span class='status-badge <%# GetStatusClass(Eval("Status").ToString()) %>'>
                            <%# Eval("Status") %>
                        </span>
                    </h5>
                    <p><strong>Budget:</strong> ₹<%# Eval("BidAmount") %></p>
                    <p><strong>Paid:</strong> ₹<%# Eval("PaidAmount") %> | <strong>Remaining:</strong> ₹<%# Eval("RemainingAmount") %></p>

                   <asp:Button ID="btnPayRemaining" runat="server" CssClass="btn btn-primary payment-btn"
    Text="Pay Remaining Amount" CommandName="Pay" CommandArgument='<%# Eval("ProjectId") %>'
    Visible='<%# Convert.ToDecimal(Eval("RemainingAmount")) > 0 && Eval("Status").ToString().ToLower() == "completed" %>' />
</div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
