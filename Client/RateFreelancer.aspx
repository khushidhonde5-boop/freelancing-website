<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="RateFreelancer.aspx.cs" Inherits="Client_RateFreelancer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .rating-stars {
            display: flex;
            flex-direction: row-reverse;
            justify-content: center;
        }

        .rating-stars input {
            display: none;
        }

        .rating-stars label {
            font-size: 2rem;
            color: #ccc;
            cursor: pointer;
            transition: color 0.2s;
        }

        .rating-stars input:checked ~ label,
        .rating-stars label:hover,
        .rating-stars label:hover ~ label {
            color: #f5b301;
        }

        .rating-container {
            max-width: 600px;
            margin: auto;
            padding: 30px;
            border: 1px solid #ccc;
            border-radius: 10px;
            background-color: #f9f9f9;
        }

        .submit-button {
            margin-top: 15px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="rating-container">
        <h2>Rate Freelancer</h2>

        <!-- Freelancer Info -->
        <asp:Label ID="lblFreelancerName" runat="server" Text="Freelancer: John Doe" Font-Bold="true" Font-Size="Large"></asp:Label>
        <hr />

        <!-- Star Rating -->
      <!-- Star Rating -->
<asp:RadioButton ID="star5" runat="server" GroupName="rating" Text="5 Stars" />
<asp:RadioButton ID="star4" runat="server" GroupName="rating" Text="4 Stars" />
<asp:RadioButton ID="star3" runat="server" GroupName="rating" Text="3 Stars" />
<asp:RadioButton ID="star2" runat="server" GroupName="rating" Text="2 Stars" />
<asp:RadioButton ID="star1" runat="server" GroupName="rating" Text="1 Star" />


        <!-- Comment -->
        <div style="margin-top:20px;">
            <asp:Label ID="lblComment" runat="server" Text="Leave a comment:"></asp:Label><br />
            <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" Rows="5" Columns="50"></asp:TextBox>
        </div>

        <!-- Submit -->
        <div class="submit-button">
            <asp:Button ID="btnSubmitRating" runat="server" Text="Submit Rating" OnClick="btnSubmitRating_Click" CssClass="btn btn-primary" />
        </div>

        <!-- Confirmation -->
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Visible="false"></asp:Label>
    </div>
    <!-- Popup Modal -->
<div id="popupMessage" 
     style="display:none; 
            position:fixed; 
            top:50%; left:50%; 
            transform:translate(-50%, -50%);
            background:white; 
            border-radius:10px; 
            box-shadow:0 4px 15px rgba(0,0,0,0.3);
            z-index:9999; 
            padding:25px; 
            text-align:center; 
            min-width:300px;">
    <h4 id="popupText" style="color:#333; font-weight:600;"></h4>
    <br />
    <button type="button" onclick="closePopup()" 
            style="background-color:#007bff; color:white; border:none; 
                   border-radius:5px; padding:8px 16px; cursor:pointer;">
        OK
    </button>
</div>

<!-- Overlay background -->
<div id="popupOverlay" 
     style="display:none; 
            position:fixed; 
            top:0; left:0; 
            width:100%; height:100%; 
            background:rgba(0,0,0,0.4); 
            z-index:9998;">
</div>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

<script type="text/javascript">
    function showPopup(message, isSuccess) {
        var popup = document.getElementById('popupMessage');
        var overlay = document.getElementById('popupOverlay');
        var text = document.getElementById('popupText');

        text.innerText = message;
        text.style.color = isSuccess ? 'green' : 'red';

        popup.style.display = 'block';
        overlay.style.display = 'block';
    }

    function closePopup() {
        document.getElementById('popupMessage').style.display = 'none';
        document.getElementById('popupOverlay').style.display = 'none';
    }
</script>

</asp:Content>

