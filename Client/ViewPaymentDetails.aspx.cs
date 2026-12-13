using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Client_ViewPaymentDetails : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
    int freelancerId = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Ensure client session
            if (Session["UserId"] == null || Session["Role"] == null || Session["Role"].ToString() != "Client")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Get query string params
            if (Request.QueryString["ProjectId"] != null && Request.QueryString["FreelancerId"] != null)
            {
                int projectId = Convert.ToInt32(Request.QueryString["ProjectId"]);
                freelancerId = Convert.ToInt32(Request.QueryString["FreelancerId"]);

                LoadPaymentDetails(projectId, freelancerId);
                LoadTransactionHistory(projectId, freelancerId);
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "⚠️ Project ID or Freelancer ID missing.";
                pnlTransactions.Visible = false;
            }
        }
    }

    private void LoadPaymentDetails(int projectId, int freelancerId)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
SELECT 
    pr.ProjectId,
    pr.Title,
    p.ProjectStatus,        -- Get from Proposals table (NOT Projects)
    u.UserName AS FreelancerName,
    u.Email AS FreelancerEmail,
    u.Mobile AS FreelancerMobile,
    p.BidAmount AS QuotedAmount,
    ISNULL(SUM(t.Amount), 0) AS PaidAmount
FROM Projects pr
INNER JOIN Proposals p 
    ON pr.ProjectId = p.ProjectId 
    AND p.Status = 'Approved'
    AND p.FreelancerId = @FreelancerId
INNER JOIN Users u 
    ON u.UserId = p.FreelancerId
LEFT JOIN Transactions t 
    ON t.ProjectId = pr.ProjectId 
    AND t.ToUserId = p.FreelancerId 
    AND t.Status = 'Success'
WHERE pr.ProjectId = @ProjectId
  AND pr.UserId = @ClientId
GROUP BY pr.ProjectId, pr.Title, p.ProjectStatus, u.UserName, u.Email, u.Mobile, p.BidAmount";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@ClientId", Convert.ToInt32(Session["UserId"]));
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                lblProjectTitle.Text = dr["Title"].ToString();
                lblFreelancerName.Text = dr["FreelancerName"].ToString();

                decimal quotedAmount = Convert.ToDecimal(dr["QuotedAmount"]);
                decimal paidAmount = Convert.ToDecimal(dr["PaidAmount"]);
                decimal remainingAmount = quotedAmount - paidAmount;

                lblBidAmount.Text = quotedAmount.ToString("0.00");
                lblPaid.Text = paidAmount.ToString("0.00");
                lblRemaining.Text = remainingAmount.ToString("0.00");

                string projectStatus = dr["ProjectStatus"].ToString();
                lblMessage.Visible = true;
                lblMessage.Text = "📌 Project Status: " + projectStatus;

                // Enable Pay Remaining button only when completed
                if (projectStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) && remainingAmount > 0)
                {
                    btnPayRemaining.Enabled = true;
                }
                else
                {
                    btnPayRemaining.Enabled = false;
                }
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "⚠️ No payment details found for this project/freelancer.";
                pnlTransactions.Visible = false;
            }
        }
    }

    private void LoadTransactionHistory(int projectId, int freelancerId)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
SELECT 
    TransactionId,
    Amount,
    Gateway,
    Status,
    PaymentType,
    RemainingAmount,
    CreatedAt
FROM Transactions
WHERE ProjectId = @ProjectId
  AND ToUserId = @FreelancerId
ORDER BY CreatedAt DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptTransactions.DataSource = dt;
            rptTransactions.DataBind();

            pnlTransactions.Visible = dt.Rows.Count > 0;
        }
    }

    protected void btnPayRemaining_Click(object sender, EventArgs e)
    {
        int projectId = Convert.ToInt32(Request.QueryString["ProjectId"]);
        int freelancerId = Convert.ToInt32(Request.QueryString["FreelancerId"]);

        // Redirect safely without using $
        Response.Redirect("PayRemaining.aspx?ProjectId=" + projectId + "&FreelancerId=" + freelancerId);
    }
}
