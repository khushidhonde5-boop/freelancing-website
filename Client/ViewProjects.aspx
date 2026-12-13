<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="ViewProjects.aspx.cs" Inherits="Client_ViewProjects" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:GridView ID="gvProjects" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered"
    DataKeyNames="ProjectId"
    OnRowEditing="gvProjects_RowEditing"
    OnRowUpdating="gvProjects_RowUpdating"
    OnRowCancelingEdit="gvProjects_RowCancelingEdit"
    OnRowDeleting="gvProjects_RowDeleting">

    <Columns>
        <asp:BoundField DataField="Title" HeaderText="Title" />
        <asp:BoundField DataField="Description" HeaderText="Description" />
        <asp:BoundField DataField="Budget" HeaderText="Budget" DataFormatString="{0:C}" />
        <asp:BoundField DataField="Status" HeaderText="Status" />
        <asp:BoundField DataField="CreatedAt" HeaderText="Created At" DataFormatString="{0:yyyy-MM-dd}" ReadOnly="true" />

        <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
    </Columns>
</asp:GridView>
    <asp:Label ID="lblMessage" runat="server" Text="Label"></asp:Label>
</asp:Content>

