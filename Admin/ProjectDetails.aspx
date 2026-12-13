<%@ Page Title="Project Details" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="ProjectDetails.aspx.cs" Inherits="Admin_ProjectDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container mt-4">
        <div class="card shadow">
            <div class="card-header bg-info text-white">
                Project & Client Details
            </div>
            <div class="card-body">
                <div class="row">
                    <!-- Project Details -->
                    <div class="col-md-6 border-end">
                        <h5 class="text-primary">Project Information</h5>
                        <hr />
                        <p><strong>Title:</strong> <asp:Label ID="lblTitle" runat="server" /></p>
                        <p><strong>Description:</strong> <asp:Label ID="lblDescription" runat="server" /></p>
                        <p><strong>Budget:</strong> $<asp:Label ID="lblBudget" runat="server" /></p>
                        <p><strong>Status:</strong> <asp:Label ID="lblStatus" runat="server" /></p>
                        <p><strong>Created At:</strong> <asp:Label ID="lblCreatedAt" runat="server" /></p>
                    </div>

                    <!-- Client Details -->
                    <div class="col-md-6">
                        <h5 class="text-success">Client Information</h5>
                        <hr />
                        <p><strong>Name:</strong> <asp:Label ID="lblClientName" runat="server" /></p>
                        <p><strong>Email:</strong> <asp:Label ID="lblClientEmail" runat="server" /></p>
                        <p><strong>Mobile:</strong> <asp:Label ID="lblClientMobile" runat="server" /></p>
                        <p><strong>Company:</strong> <asp:Label ID="lblCompanyName" runat="server" /></p>
                        <p><strong>More About Us:</strong> <asp:Label ID="lbldetails" runat="server" /></p>

                        <p><strong>Address:</strong> <asp:Label ID="lblCompanyAddress" runat="server" /></p>
                        <asp:Image ID="imgClientPhoto" runat="server" Width="120px" Height="120px" CssClass="img-thumbnail mt-2" />
                    </div>
                </div>
            </div>
        </div>
    </div>
     <p class="portfolio-link">
    <asp:HyperLink ID="HyperLink1" runat="server" 
        Text="Go Back"  
        CssClass="btn btn-primary"
        NavigateUrl="~/Admin/ProjectManage.aspx" />
</p>

</asp:Content>
