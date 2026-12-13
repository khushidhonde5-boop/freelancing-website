<%@ Page Title="View Project Bids" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="ViewBids.aspx.cs" Inherits="Client_ViewBids" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .table-wrapper {
            overflow-x: auto;
            margin-top: 30px;
        }
        .action-btn {
            margin: 0 3px;
        }
        .status-badge {
            padding: 6px 12px;
            border-radius: 20px;
            color: #fff;
            font-weight: 500;
        }
        .status-pending { background: #ffc107; }
        .status-approved { background: #28a745; }
        .status-rejected { background: #dc3545; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h6 class="mb-4">Proposals on My Projects</h6>
        <div class="form-group mb-3">
    <label for="ddlRating">Filter by Freelancer Rating:</label>
    <asp:DropDownList ID="ddlRating" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlRating_SelectedIndexChanged"
        CssClass="form-control" Width="200px">
        <asp:ListItem Text="All Ratings" Value="0" />
        <asp:ListItem Text="5 Stars" Value="5" />
        <asp:ListItem Text="4 Stars & Up" Value="4" />
        <asp:ListItem Text="3 Stars & Up" Value="3" />
        <asp:ListItem Text="2 Stars & Up" Value="2" />
        <asp:ListItem Text="1 Star & Up" Value="1" />
    </asp:DropDownList>
</div>

        <div class="table-wrapper">
           <asp:GridView ID="gvBids" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped"
    OnRowCommand="gvBids_RowCommand">
    <Columns>
<%--        <asp:BoundField DataField="ProposalId" HeaderText="Proposal ID" />

        <asp:BoundField DataField="FreelancerId" HeaderText="Freelancer ID" />--%>
                <asp:BoundField DataField="Title" HeaderText="Title" />

        <asp:BoundField DataField="FreelancerName" HeaderText="Freelancer Name" />
        <asp:BoundField DataField="FreelancerEmail" HeaderText="Freelancer Email" />
                <asp:BoundField DataField="Mobile" HeaderText="Freelancer Mobile" />

        <asp:BoundField DataField="BidAmount" HeaderText="Bid Amount" DataFormatString="{0:C}" />
        <asp:BoundField DataField="Timeline" HeaderText="Timeline (Days)" />
        <asp:BoundField DataField="Message" HeaderText="Message" />
        <asp:BoundField DataField="SubmittedAt" HeaderText="Submitted At" DataFormatString="{0:dd MMM yyyy}" />

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <span class='<%# GetStatusClass(Eval("Status").ToString()) %>'>
                    <%# Eval("Status") %>
                </span>
            </ItemTemplate>
        </asp:TemplateField>

<asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        <!-- Accept/Reject buttons -->
        <asp:LinkButton ID="btnAccept" runat="server" CssClass="btn btn-success btn-sm"
            CommandName="Accept" CommandArgument='<%# Eval("ProposalId") %>'
            Visible='<%# Eval("Status").ToString().ToLower() == "pending" %>'>Accept</asp:LinkButton>

        <asp:LinkButton ID="btnReject" runat="server" CssClass="btn btn-danger btn-sm"
            CommandName="Reject" CommandArgument='<%# Eval("ProposalId") %>'
            Visible='<%# Eval("Status").ToString().ToLower() == "pending" %>'>Reject</asp:LinkButton>

        <!-- View Freelancer -->
        <asp:HyperLink 
            ID="hlFreelancer" 
            runat="server" 
            NavigateUrl='<%# Eval("UserId", "ViewFreelancerInfo.aspx?UserId={0}") %>' 
            Text="View Freelancer" CssClass="btn btn-info btn-sm" />

     <asp:HyperLink ID="hlPay" runat="server" CssClass="btn btn-primary btn-sm"
    NavigateUrl='<%# Eval("ProposalId", "Pay.aspx?ProposalId={0}") %>'
    Text="Pay"
    Visible='<%# Eval("Status").ToString().ToLower() == "approved" && Convert.ToInt32(Eval("HasPaid")) == 0 %>' />



        <!-- Payment Details button (redirect to ViewPaymentDetails page) -->
<asp:HyperLink ID="hlPaymentDetails" runat="server" CssClass="btn btn-secondary btn-sm"
    NavigateUrl='<%# "ViewPaymentDetails.aspx?ProjectId=" + Eval("ProjectId") + "&FreelancerId=" + Eval("FreelancerId") %>'
    Text="Payment Details"
    Visible='<%# Eval("Status").ToString().ToLower() == "approved" %>' />
        <!-- Rate Freelancer (only visible if approved) -->
<!-- Rate Freelancer -->
<asp:HyperLink ID="hlRate" runat="server" CssClass="btn btn-warning btn-sm"
    NavigateUrl='<%# Eval("UserId", "RateFreelancer.aspx?freelancerId={0}") %>'
    Text="Rate Freelancer"
    Visible='<%# Eval("Status").ToString().ToLower() == "approved" %>' />

    </ItemTemplate>
</asp:TemplateField>
         
    </Columns>
</asp:GridView>

        </div>
    </div>
  
</asp:Content>
