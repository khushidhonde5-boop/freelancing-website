<%@ Page Title="" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master" AutoEventWireup="true" CodeFile="SubmitProposal.aspx.cs" Inherits="Freelancer_SubmitProposal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .proposal-form-container {
            max-width: 700px;
            margin: 40px auto;
            background-color: #ffffff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 16px rgba(0,0,0,0.05);
        }

        .proposal-form-container h3 {
            font-weight: bold;
            margin-bottom: 25px;
            color: #007bff;
        }

        .form-group label {
            font-weight: 500;
        }
    </style>

    <div class="proposal-form-container">
        <h3>Submit Your Proposal</h3>

        <asp:Label ID="lblProjectTitle" runat="server" CssClass="h5 text-dark mb-3"></asp:Label><br /><br />

        <div class="form-group">
            <label>Bid Amount ($)</label>
            <asp:TextBox ID="txtBidAmount" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g. 500"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Timeline (in days)</label>
            <asp:TextBox ID="txtTimeline" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g. 7"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Your Proposal Message</label>
            <asp:TextBox ID="txtProposalMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5" placeholder="Write your proposal here..."></asp:TextBox>
        </div>

        <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success" Text="Submit Proposal" OnClick="btnSubmit_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success mt-3 d-block"></asp:Label>
    </div>
</asp:Content>


