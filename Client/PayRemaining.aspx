<%@ Page Title="Pay Remaining" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master"
    AutoEventWireup="true" CodeFile="PayRemaining.aspx.cs" Inherits="Client_PayRemaining" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card { margin-top: 40px; padding: 25px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1); }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="card">
            <h4>💳 Final Payment</h4>
            <asp:Label ID="lblDetails" runat="server" CssClass="text-dark"></asp:Label>
            <br /><br />
            <asp:Button ID="btnConfirmPayment" runat="server" Text="Confirm Payment" CssClass="btn btn-success" OnClick="btnConfirmPayment_Click" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" CssClass="text-success fw-bold" Visible="false"></asp:Label>
        </div>
    </div>
</asp:Content>
