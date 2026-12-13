using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

public partial class Client_Pay : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"].ToString() != "Client")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack && Request.QueryString["ProposalId"] != null)
        {
            int proposalId = Convert.ToInt32(Request.QueryString["ProposalId"]);
            LoadPaymentDetails(proposalId);
        }
    }

    private void LoadPaymentDetails(int proposalId)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
            SELECT pr.ProjectId, pr.Title,pr.Budget, p.FreelancerId, u.UserName, u.Email, p.BidAmount
            FROM Proposals p
            INNER JOIN Projects pr ON p.ProjectId = pr.ProjectId
            INNER JOIN Users u ON p.FreelancerId = u.UserId
            WHERE p.ProposalId = @ProposalId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProposalId", proposalId);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblProjectTitle.Text = "Project: " + dr["Title"].ToString();
                    lblFreelancerName.Text = "Freelancer: " + dr["UserName"].ToString();
                    lblFreelancerEmail.Text = "Email: " + dr["Email"].ToString();
                    lblAmount.Text = "Total Bid: ₹" + Convert.ToDecimal(dr["BidAmount"]).ToString("0.00");

                    ViewState["ProjectId"] = dr["ProjectId"].ToString();
                    ViewState["FreelancerId"] = dr["FreelancerId"].ToString();
                    ViewState["BidAmount"] = dr["BidAmount"].ToString();
                }
            }
        }
    }

    protected void btnPay_Click(object sender, EventArgs e)
    {
        if (ViewState["ProjectId"] == null || ViewState["FreelancerId"] == null)
        {
            lblMessage.Text = "⚠ Payment details missing. Please reload.";
            lblMessage.CssClass = "text-danger";
            return;
        }

        decimal amount;
        if (string.IsNullOrEmpty(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out amount))
        {
            lblMessage.Text = "⚠ Please enter a valid amount.";
            lblMessage.CssClass = "text-danger";
            return;
        }

        decimal bidAmount = Convert.ToDecimal(ViewState["BidAmount"]);
        if (amount <= 0 || amount > bidAmount)
        {
            lblMessage.Text = "⚠ Amount must be greater than 0 and less than or equal to total bid.";
            lblMessage.CssClass = "text-danger";
            return;
        }

        if (string.IsNullOrEmpty(ddlGateway.SelectedValue))
        {
            lblMessage.Text = "⚠ Please select a payment gateway.";
            lblMessage.CssClass = "text-danger";
            return;
        }

        int fromUserId = Convert.ToInt32(Session["UserId"]);
        int projectId = Convert.ToInt32(ViewState["ProjectId"]);
        int freelancerId = Convert.ToInt32(ViewState["FreelancerId"]);
        string gateway = ddlGateway.SelectedValue;

        decimal totalPaid = 0;
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string paidQuery = @"SELECT ISNULL(SUM(Amount), 0) 
                         FROM Transactions 
                         WHERE ProjectId = @ProjectId 
                         AND FromUserId = @FromUserId 
                         AND ToUserId = @ToUserId";

            using (SqlCommand cmdPaid = new SqlCommand(paidQuery, conn))
            {
                cmdPaid.Parameters.AddWithValue("@ProjectId", projectId);
                cmdPaid.Parameters.AddWithValue("@FromUserId", fromUserId);
                cmdPaid.Parameters.AddWithValue("@ToUserId", freelancerId); // ✅ THIS LINE

                conn.Open();
                totalPaid = Convert.ToDecimal(cmdPaid.ExecuteScalar());
                conn.Close();
            }
        }

        decimal remainingBefore = bidAmount - totalPaid;
        if (amount > remainingBefore)
        {
            lblMessage.Text = "⚠ You cannot pay more than the remaining amount.";
            lblMessage.CssClass = "text-danger";
            return;
        }

        decimal remainingAfter = remainingBefore - amount;
        string paymentType = (remainingAfter == 0) ? "Remaining" : "Advance";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string insertQuery = @"INSERT INTO Transactions 
            (ProjectId, FromUserId, ToUserId, Amount, Gateway, Status, CreatedAt, PaymentType, RemainingAmount)
            VALUES (@ProjectId, @FromUserId, @ToUserId, @Amount, @Gateway, 'Success', GETDATE(), @PaymentType, @RemainingAmount)";

            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@FromUserId", fromUserId);
                cmd.Parameters.AddWithValue("@ToUserId", freelancerId);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Gateway", gateway);
                cmd.Parameters.AddWithValue("@PaymentType", paymentType);
                cmd.Parameters.AddWithValue("@RemainingAmount", remainingAfter);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        lblMessage.Text = "✅ Payment of Rs. " + amount.ToString("0.00") +
                         " successful using " + gateway +
                         ". Remaining balance: Rs. " + remainingAfter.ToString("0.00");

        // Show popup using ScriptManager
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowPopup", "$('#popupMessage').modal('show');", true);

        if (remainingAfter == 0)
            btnPay.Enabled = false;
    }
}
