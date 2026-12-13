<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="ManageUsers.aspx.cs" Inherits="Admin_ManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
   <%-- <style>
        .table-container { max-width: 1000px; margin: 40px auto; }
        .table th, .table td { vertical-align: middle; }
        .status-approved { color: green; font-weight: bold; }
        .status-blocked { color: red; font-weight: bold; }
    </style>--%>
    <div class="table-container">
         <div class="card mb-5 shadow">
                <div class="card-header bg-primary text-white">
                    Manage Users (Clients & Freelancers)
                </div>
    <asp:GridView ID="gvUsers" runat="server" CssClass="table table-bordered table-striped"
    AutoGenerateColumns="False" 
    OnRowCommand="gvUsers_RowCommand" 
    OnRowDataBound="gvUsers_RowDataBound">
    <Columns>
        <asp:BoundField DataField="UserId" HeaderText="ID" ReadOnly="True" />
        <asp:BoundField DataField="UserName" HeaderText="Name" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="Role" HeaderText="Role" />
        <asp:BoundField DataField="Mobile" HeaderText="Mobile" />
        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <asp:Label ID="lblStatus" runat="server" 
                    CssClass='<%# Convert.ToBoolean(Eval("IsApproved")) ? "status-approved" : "status-blocked" %>'
                    Text='<%# Convert.ToBoolean(Eval("IsApproved")) ? "Approved" : "Blocked" %>'>
                </asp:Label>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <asp:Button ID="btnView" runat="server" CommandName="ViewUser"
                    CommandArgument='<%# Eval("UserId") + "|" + Eval("Role") %>'
                    Text="View" CssClass="btn btn-sm btn-info" />

                <asp:Button ID="btnToggle" runat="server" CommandName="ToggleStatus"
                    CommandArgument='<%# Eval("UserId") %>'
                    Text='<%# Convert.ToBoolean(Eval("IsApproved")) ? "Block" : "Approve" %>'
                    CssClass="btn btn-sm btn-warning" />

                <asp:Button ID="btnDelete" runat="server" CommandName="DeleteUser"
                    CommandArgument='<%# Eval("UserId") %>'
                    Text="Delete" CssClass="btn btn-sm btn-danger" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

    </div>
</div>
</asp:Content>

