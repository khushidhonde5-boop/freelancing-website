<%@ Page Title="" Language="C#" MasterPageFile="~/Freelancer/FreelancerMasterPage.master" AutoEventWireup="true" CodeFile="EditProfile.aspx.cs" Inherits="Freelancer_EditProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
            <div class="edit-profile-container">
        <style>
            .edit-profile-container {
                max-width: 700px;
                margin: 0 auto;
                padding: 30px;
                background: #fff;
                border-radius: 8px;
                box-shadow: 0 0 10px rgba(0,0,0,0.05);
                font-family: 'Segoe UI', sans-serif;
            }

            .edit-profile-container h2 {
                margin-bottom: 25px;
                color: #333;
                text-align: center;
            }

            .form-group {
                margin-bottom: 20px;
            }

            .form-group label {
                display: block;
                margin-bottom: 6px;
                font-weight: 600;
                color: #333;
            }

            .form-control {
                width: 100%;
                padding: 10px;
                border: 1px solid #ccc;
                border-radius: 4px;
                font-size: 14px;
                box-sizing: border-box;
            }

            .btn-primary {
                background-color: #007bff;
                color: white;
                border: none;
                padding: 10px 20px;
                font-size: 15px;
                border-radius: 4px;
                cursor: pointer;
                transition: 0.3s ease;
            }

            .btn-primary:hover {
                background-color: #0056b3;
            }

            .text-success {
                color: green;
                font-weight: 600;
                margin-top: 10px;
            }
        </style>

        <h2>Edit Profile</h2>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-success" />

        <div class="form-group">
            <label>Full Name</label>
            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
        </div>

        <div class="form-group">
            <label>Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        </div>

        <div class="form-group">
            <label>Mobile</label>
            <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" TextMode="Phone" />
        </div>

        

         <div class="form-group">
            <label>Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="singleline" Rows="3" />
        </div>
                <div class="form-group">
    <label>Skills</label>
    <asp:TextBox ID="txtSkills" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
</div>
<div class="form-group">
    <label>About Me</label>
    <asp:TextBox ID="txtAboutMe" runat="server" CssClass="form-control" 
                 TextMode="MultiLine" Rows="4" />
</div>
<div class="form-group">
    <label>Years of Experience</label>
    <asp:TextBox ID="txtExperience" runat="server" CssClass="form-control" TextMode="Number" />
</div>

<div class="form-group">
    <label>Portfolio Link</label>
    <asp:TextBox ID="txtPortfolio" runat="server" CssClass="form-control" TextMode="singleline" />
</div>
                <div class="form-group">
                                    <p><asp:HyperLink ID="lnkdoc" runat="server" Text="View Document" Target="_blank" /></p>

    <label>Upload Freelancer Document (PDF)</label>
    <asp:FileUpload ID="fuDocument" runat="server" CssClass="form-control mt-2" />
    <asp:Label ID="lblDocMessage" runat="server" CssClass="text-success" />
</div>
            <asp:Image ID="imgPreview" runat="server" Width="100px" Height="100px" />
                        <asp:FileUpload ID="fuPhoto" runat="server" onchange="previewImage(event)" CssClass="form-control mt-2" />
                   

        <asp:Button ID="btnUpdate"  runat="server" Text="Update Profile" CssClass="btn-primary" OnClick="btnUpdate_Click"  />
    </div>

</asp:Content>

