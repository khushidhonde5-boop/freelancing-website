<%@ Page Title="" Language="C#" 
    MasterPageFile="~/Freelancer/FreelancerMasterPage.master" 
    AutoEventWireup="true" 
    CodeFile="ViewProjectsList.aspx.cs" 
    Inherits="Freelancer_ViewProjectsList" 
   %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    
    <style>
        body {
            background-color: #fefefe;
        }

        .projects-container {
            max-width: 1100px;
            margin: 40px auto;
            background: #ffffff;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.06);
        }

        h2.page-title {
            font-size: 28px;
            font-weight: 700;
            margin-bottom: 25px;
            color: #6f42c1;
            text-align: center;
        }

        .table {
            background: white;
        }

        .table thead th {
            background-color: #f3f1ff;
            color: #6f42c1;
            font-weight: 600;
        }

        .table tbody tr:hover {
            background-color: #f9f9f9;
            transition: all 0.3s ease;
        }

        .btn-info {
            background-color: #6f42c1;
            border-color: #6f42c1;
        }

        .btn-info:hover {
            background-color: #5936a2;
            border-color: #5936a2;
        }

        .btn-sm i {
            margin-right: 5px;
        }

        .table td, .table th {
            vertical-align: middle;
        }
    </style>
    <div class="projects-container">
        <h6 class="page-title">📋 Available Projects</h6>

        <asp:GridView 
            ID="gvProjects" 
            runat="server" 
            AutoGenerateColumns="false" 
            CssClass="table table-bordered table-hover"
            OnRowCommand="gvProjects_RowCommand">

            <Columns>
                <asp:BoundField DataField="Title" HeaderText="📝 Title" />
                <asp:BoundField DataField="Description" HeaderText="📄 Description" />
                <asp:BoundField DataField="Budget" HeaderText="💰 Budget" DataFormatString="{0:C}" />
                <asp:BoundField DataField="Status" HeaderText="📌 Status" />
                <asp:BoundField DataField="CreatedAt" HeaderText="📅 Created At" DataFormatString="{0:yyyy-MM-dd}" ReadOnly="true" />

                <asp:TemplateField HeaderText="🔍">
                    <ItemTemplate>
                      <asp:TemplateField HeaderText="🔍">
    <ItemTemplate>
        <asp:LinkButton 
            ID="btnView" 
            runat="server" 
            CommandName="ViewProject" 
            CommandArgument='<%# Eval("ProjectId") %>' 
            CssClass="btn btn-info btn-sm">
            <i class="fas fa-eye"></i> View
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Font Awesome for icons -->
    <script src="https://kit.fontawesome.com/a076d05399.js" crossorigin="anonymous"></script>

</asp:Content>

