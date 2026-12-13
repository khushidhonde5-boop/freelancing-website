<%@ Page Title="Complete Projects" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master"
    AutoEventWireup="true" CodeFile="~/Freelancer/ChangeProjectStatus.aspx.cs" Inherits="Freelancer_ChangeProjectStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .project-card {
            border-radius: 12px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.08);
            margin-bottom: 20px;
            padding: 15px;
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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h4>📝 My Projects - Mark Complete</h4>

<asp:Repeater ID="rptProjects" runat="server" OnItemDataBound="rptProjects_ItemDataBound">
    <ItemTemplate>
        <div class="project-card">
            <h5>
                <%# Eval("Title") %> 
                <span class='status-badge <%# GetStatusClass(Eval("Status").ToString()) %>'>
                    <%# Eval("Status") %>
                </span>
            </h5>
            <p><strong>Amount:</strong> ₹<%# Eval("BidAmount") %></p>

            <asp:Button ID="btnMarkComplete" runat="server" CssClass="btn btn-success btn-sm"
                        Text="Mark as Completed" CommandArgument='<%# Eval("ProjectId") %>'
                        OnClick="btnMarkComplete_Click" />
        </div>
    </ItemTemplate>
</asp:Repeater>
    </div>
</asp:Content>
