<%@ Page Title="My Ratings" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master"
    AutoEventWireup="true" CodeFile="~/Freelancer/ViewRating.aspx.cs" Inherits="Freelancer_ViewRating" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h4>⭐ My Ratings & Feedback</h4>

        <asp:Panel ID="pnlNoRatings" runat="server" Visible="false">
            <div class="alert alert-info mt-3">No ratings yet.</div>
        </asp:Panel>

        <asp:Repeater ID="rptRatings" runat="server">
            <ItemTemplate>
                <div class="card mb-3 shadow-sm">
                    <div class="card-body">
                        <h6><%# Eval("ClientName") %></h6>
                        <p><span style="color:gold; font-size:18px;"><%# GetStars(Eval("Rate")) %></span></p>
                        <p><%# Eval("Comment") %></p>
                        <small class="text-muted"><%# Eval("RatedAt", "{0:dd-MMM-yyyy HH:mm}") %></small>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
