<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="ProjectManage.aspx.cs" Inherits="Admin_ProjectManage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="container mt-5">
<%--            <h6 class="mb-4 text-center">🔑 Admin Dashboard - Approve / Block</h6>--%>

        
          
            
            </div>

            <!-- Manage Projects -->
            <div class="card shadow">
                <div class="card-header bg-warning text-dark">
                    Manage Projects
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvProjects" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover"
                        OnRowCommand="gvProjects_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="ProjectId" HeaderText="Project ID" />
                            <asp:BoundField DataField="Title" HeaderText="Title" />
                            <asp:BoundField DataField="Budget" HeaderText="Budget" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
<%--                            <asp:BoundField DataField="CreatedAt" HeaderText="Created At" DataFormatString="{0:dd-MMM-yyyy}" />--%>
                            <asp:BoundField DataField="UserName" HeaderText="Posted By" />
                            <asp:BoundField DataField="Approval" HeaderText="Approval" />

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                       <asp:Button ID="btnView" runat="server" Text="View Details" CssClass="btn btn-info btn-sm"
            CommandName="ViewProject" CommandArgument='<%# Eval("ProjectId") %>' />
                                    <asp:Button ID="btnApproveProject" runat="server" Text="Approve" CssClass="btn btn-success btn-sm"
                                        CommandName="ApproveProject" CommandArgument='<%# Eval("ProjectId") %>' />
                                    <asp:Button ID="btnBlockProject" runat="server" Text="Block" CssClass="btn btn-danger btn-sm"
                                        CommandName="BlockProject" CommandArgument='<%# Eval("ProjectId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
       
</asp:Content>

