<%@ Page Title="Change Credentials" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="~/Admin/Setting.aspx.cs" Inherits="Admin_Setting" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <div class="container">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="dashboard-card">
                    <h4 class="mb-4 text-primary"><i class="fas fa-user-cog"></i> Update Credentials</h4>

                    <!-- Username -->
                    <div class="form-group">
                        <label for="txtUsername">New Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter new username"></asp:TextBox>
                    </div>
                         
                    <!-- Current Password -->
                    <div class="form-group">
                        <label for="txtCurrentPassword">Current Password</label>
                        <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter current password"></asp:TextBox>
                    </div>

                    <!-- New Password -->
                    <div class="form-group">
                        <label for="txtNewPassword">New Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter new password"></asp:TextBox>
                    </div>

                    <!-- Confirm Password -->
                    <div class="form-group">
                        <label for="txtConfirmPassword">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Re-enter new password"></asp:TextBox>
                    </div>

                    <!-- Validation -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger"></asp:Label>

                    <!-- Submit -->
                    <div class="text-right mt-3">
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
