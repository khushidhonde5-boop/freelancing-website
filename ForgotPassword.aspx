<%@ Page Title="" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
      <div class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-md-6">
                    <div class="card shadow-sm">
                        <div class="card-header bg-primary text-white text-center">
                            <h4>Forgot Password</h4>
                        </div>
                        <div class="card-body">
                            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold"></asp:Label>

                            <div class="mb-3">
                                <label class="form-label">Select Role</label>
                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="-- Select Role --" Value="" />
                                    <asp:ListItem Text="Freelancer" Value="Freelancer" />
                                    <asp:ListItem Text="Client" Value="Client" />
                                    <asp:ListItem Text="Admin" Value="Admin" />

                                </asp:DropDownList>
                            </div>

                            <div class="mb-3">
                                <label for="txtEmail" class="form-label">Email address</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Enter email" />
                            </div>

                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary w-100" Text="View Password" OnClick="btnSubmit_Click" />
                        </div>
                        <div class="card-footer text-center">
                            <a href="Login.aspx">Back to Login</a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
</asp:Content>

