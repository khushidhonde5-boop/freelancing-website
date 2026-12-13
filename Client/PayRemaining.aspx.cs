using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class Client_PayRemaining : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Client")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int projectId = Convert.ToInt32(Request.QueryString["ProjectId"]);
            int freelancerId = Convert.ToInt32(Request.QueryString["FreelancerId"]);

            decimal remaining = GetRemainingAmount(projectId, freelancerId);
            lblDetails.Text = $"You are about to pay the remaining amount of ₹{remaining:0.00} to the freelancer.";
        }
    }

    private decimal GetRemainingAmount(int projectId, int freelancerId)
    {
        using (SqlConnection con = new SqlConnection(connStr))
        {
            string query = @"
SELECT 
    p.BidAmount - ISNULL(SUM(t.Amount), 0) AS RemainingAmount
FROM Proposals p
LEFT JOIN Transactions t ON p.ProjectId = t.ProjectId AND t.ToUserId = @FreelancerId AND t.Status='Success'
WHERE p.ProjectId=@ProjectId AND p.Status='Approved' AND p.FreelancerId=@FreelancerId
GROUP BY p.BidAmount";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            con.Open();
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToDecimal(result) : 0;
        }
    }

    protected void btnConfirmPayment_Click(object sender, EventArgs e)
    {
        int projectId = Convert.ToInt32(Request.QueryString["ProjectId"]);
        int freelancerId = Convert.ToInt32(Request.QueryString["FreelancerId"]);
        int clientId = Convert.ToInt32(Session["UserId"]);

        decimal remaining = GetRemainingAmount(projectId, freelancerId);

        if (remaining <= 0)
        {
            lblMessage.Text = "✅ No remaining amount to pay.";
            lblMessage.Visible = true;
            return;
        }

        using (SqlConnection con = new SqlConnection(connStr))
        {
            con.Open();

            SqlTransaction tran = con.BeginTransaction();

            try
            {
                // 1️⃣ Insert into Transactions
                string insertTxn = @"
INSERT INTO Transactions (ProjectId, FromUserId, ToUserId, Amount, Gateway, Status, CreatedAt, PaymentType, RemainingAmount)
VALUES (@ProjectId, @FromUserId, @ToUserId, @Amount, 'PayPal', 'Success', GETDATE(), 'Final', 0)";

                SqlCommand cmd1 = new SqlCommand(insertTxn, con, tran);
                cmd1.Parameters.AddWithValue("@ProjectId", projectId);
                cmd1.Parameters.AddWithValue("@FromUserId", clientId);
                cmd1.Parameters.AddWithValue("@ToUserId", freelancerId);
                cmd1.Parameters.AddWithValue("@Amount", remaining);
                cmd1.ExecuteNonQuery();

                // 2️⃣ Update Project status to Completed
                string updateProj = "UPDATE Projects SET Status='Completed' WHERE ProjectId=@ProjectId";
                SqlCommand cmd2 = new SqlCommand(updateProj, con, tran);
                cmd2.Parameters.AddWithValue("@ProjectId", projectId);
                cmd2.ExecuteNonQuery();

                tran.Commit();
                lblMessage.Text = "✅ Final payment successful! Project marked as completed.";
                lblMessage.Visible = true;
                btnConfirmPayment.Enabled = false;
            }
            catch (Exception ex)
            {
                tran.Rollback();
                lblMessage.Text = "❌ Payment failed: " + ex.Message;
                lblMessage.Visible = true;
            }
        }
    }
}
