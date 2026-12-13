<%@ Page Title="Recommended Freelancers" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master"
    AutoEventWireup="true" CodeFile="RecommendedFreelancers.aspx.cs" Inherits="Client_RecommendedFreelancers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .freelancer-card { border-radius: 12px; box-shadow: 0 4px 10px rgba(0,0,0,0.08); margin-bottom: 20px; padding: 15px; }
        .freelancer-name { font-weight: bold; font-size: 1.1rem; }
        .freelancer-skill { font-size: 0.9rem; color: #555; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h4>💡 Recommended Freelancers for You</h4>
        <asp:Repeater ID="rptFreelancers" runat="server">
            <ItemTemplate>
                <div class="freelancer-card">
                    <div class="freelancer-name"><%# Eval("Name") %></div>
                    <div class="freelancer-skill"><%# Eval("Skills") %></div>
                    <div>Rating: <%# Eval("Rating") %>/5</div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
