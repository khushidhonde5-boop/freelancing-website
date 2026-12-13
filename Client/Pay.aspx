<%@ Page Title="Make Payment" Language="C#" MasterPageFile="~/Client/ClientMasterPage.master" AutoEventWireup="true" CodeFile="Pay.aspx.cs" Inherits="Client_Pay" UnobtrusiveValidationMode="None"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .payment-card {
            max-width: 600px;
            margin: 40px auto;
            padding: 25px;
            background: #fff;
            border-radius: 12px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        .payment-card h4 {
            margin-bottom: 20px;
            font-weight: 600;
        }
        .payment-summary {
            padding: 15px;
            background: #f8f9fa;
            border-radius: 8px;
            margin-bottom: 20px;
        }
        .btn-pay {
            width: 100%;
            font-size: 16px;
            padding: 10px;
            border-radius: 8px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="payment-card">
            <h4>Make Payment</h4>

            <div class="payment-summary">
                <p><strong>Project:</strong> <asp:Label ID="lblProjectTitle" runat="server" /></p>
                <p><strong>Freelancer:</strong> <asp:Label ID="lblFreelancerName" runat="server" /></p>
                <p><strong>Email:</strong> <asp:Label ID="lblFreelancerEmail" runat="server" /></p>
<p><strong>Amount:</strong> <asp:Label ID="lblAmount" runat="server" /></p>
                <p><strong>Remaining Amount:</strong> ₹<span id="remainingAmount">0</span></p>

                <asp:Label ID="Label1" runat="server" Text="Enter Amount to Pay:"></asp:Label>
<asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" oninput="calculateRemaining()"></asp:TextBox>

            </div>

           <div class="form-group mb-3">
    <label for="ddlGateway">Select Payment Gateway</label>
    <asp:DropDownList ID="ddlGateway" runat="server" CssClass="form-control" AppendDataBoundItems="true">
        <asp:ListItem Text="-- Select Payment Method --" Value="" Selected="True" Disabled="True" />
        <asp:ListItem Text="Razorpay" Value="Razorpay" />
        <asp:ListItem Text="Stripe" Value="Stripe" />
        <asp:ListItem Text="PayPal" Value="PayPal" />
        <asp:ListItem Text="Cash" Value="Cash" />
    </asp:DropDownList>
    <asp:RequiredFieldValidator 
        ID="rfvGateway" 
        runat="server" 
        ControlToValidate="ddlGateway" 
        InitialValue="" 
        ErrorMessage="⚠️ Please select a payment method."
        CssClass="text-danger" 
        Display="Dynamic" />
</div>


            <asp:Button ID="btnPay" runat="server" Text="Confirm & Pay" CssClass="btn btn-primary btn-pay"
                OnClick="btnPay_Click"  />
            
            <asp:Label ID="lblMessage" runat="server" CssClass="text-success mt-3 d-block"></asp:Label>
        </div>
    </div>
    <script type="text/javascript">
        function calculateRemaining() {
            var lbl = document.getElementById('<%= lblAmount.ClientID %>');
    var totalText = lbl.innerText.trim().replace(/[^\d.]/g, ''); // Remove ₹ and any non-numeric characters
    var total = parseFloat(totalText) || 0;

            var enteredAmount = parseFloat(document.getElementById('<%= txtAmount.ClientID %>').value) || 0;

            var remaining = total - enteredAmount;
            if (remaining < 0) remaining = 0;

            document.getElementById("remainingAmount").innerText = remaining.toFixed(2);
        }

    </script>
    <!-- Popup Modal -->
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

<!-- Hidden div for popup -->
<div id="popupMessage" class="modal fade" tabindex="-1" role="dialog">
  <div class="modal-dialog modal-dialog-centered" role="document">
    <div class="modal-content">
      <div class="modal-body text-center">
        <span id="lblPopupMessage" runat="server"></span>
      </div>
    </div>
  </div>
</div>

</asp:Content>
