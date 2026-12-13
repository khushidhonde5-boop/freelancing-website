<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="AddPrtoject.aspx.cs" Inherits="Client_AddPrtoject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <!-- Optional: Bootstrap (can be omitted if already included in MasterPage) -->
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        /* Simple layout improvements */
        .form-box {
            background: #f8f9fa;
            padding: 20px;
            margin-bottom: 30px;
            border-radius: 8px;
            border: 1px solid #dee2e6;
            max-width: 700px;
        }

        .form-label {
            font-weight: 600;
            margin-bottom: 5px;
        }

        .form-control-sm {
            width: 150px;
        }

        h2 {
            margin-top: 30px;
            margin-bottom: 20px;
            font-weight: bold;
        }

        /* GridView (table) styling */
        .table th {
            background-color: #3AC0F2;
            color: white;
        }

        .table td, .table th {
            padding: 10px;
            vertical-align: middle;
        }

        .table tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        .btn-primary {
            background-color: #3AC0F2;
            border-color: #3AC0F2;
            font-weight: bold;
        }

        .btn-primary:hover {
            background-color: #2b9ec2;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
    <h2>Add New Project</h2>
    <div class="form-box">
        <asp:Panel ID="pnlAddProject" runat="server" DefaultButton="btnAddProject">
          <%--  <div class="form-group">
                <label for="txtUserId" class="form-label">User ID:</label>
                <asp:TextBox ID="txtUserId" runat="server" CssClass="form-control form-control-sm" />
            </div>--%>
            <div class="form-group">
                <label for="txtTitle" class="form-label">Title:</label>
                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtDescription" class="form-label">Description:</label>
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtBudget" class="form-label">Budget:</label>
                <asp:TextBox ID="txtBudget" runat="server" CssClass="form-control form-control-sm" />
            </div>
            <div class="form-group">
                <label for="ddlStatus" class="form-label">Status:</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                    <asp:ListItem Text="Open" Value="Open" />
<%--                    <asp:ListItem Text="In Progress" Value="InProgress" />--%>
                   <%-- <asp:ListItem Text="Completed" Value="Completed" />--%>
                </asp:DropDownList>
            </div>
            <asp:Button ID="btnAddProject" runat="server" Text="Add Project" CssClass="btn btn-primary" OnClick="btnAddProject_Click" />
        </asp:Panel>
    </div>
        </center>
 
</asp:Content>
