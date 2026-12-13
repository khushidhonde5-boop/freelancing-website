using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class Client_CheckProjectStatus : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    // ✅ Load all projects of the logged-in client with payment info
    private void LoadProjects()
    {
        int clientId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                WITH ApprovedProposals AS (
                    SELECT ProjectId, BidAmount, FreelancerId
                    FROM Proposals
                    WHERE Status = 'Approved'
                ),
                ProjectPayments AS (
                    SELECT ProjectId, SUM(Amount) AS PaidAmount
                    FROM Transactions
                    WHERE Status = 'Success'
                    GROUP BY ProjectId
                )
                SELECT 
                    p.ProjectId,
                    p.Title,
                    p.Status,
                    ISNULL(ap.BidAmount, 0) AS BidAmount,
                    ISNULL(pp.PaidAmount, 0) AS PaidAmount,
                    ISNULL(ap.BidAmount, 0) - ISNULL(pp.PaidAmount, 0) AS RemainingAmount
                FROM Projects p
                LEFT JOIN ApprovedProposals ap ON p.ProjectId = ap.ProjectId
                LEFT JOIN ProjectPayments pp ON p.ProjectId = pp.ProjectId
                WHERE p.UserId = @ClientId
                ORDER BY p.CreatedAt DESC;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ClientId", clientId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProjects.DataSource = dt;
            rptProjects.DataBind();
        }
    }

    // ✅ Check if a project is completed
    private bool IsProjectCompleted(int projectId)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT Status FROM Projects WHERE ProjectId = @ProjectId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            object result = cmd.ExecuteScalar();
            return result != null && result.ToString().Trim().ToLower() == "completed";
        }
    }

    // ✅ Handle Pay Remaining button click
    protected void rptProjects_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        lblDebug.Text = "Triggered for ProjectID: " + e.CommandArgument; // Debug line

        if (e.CommandName == "Pay")
        {
            try
            {
                int projectId = Convert.ToInt32(e.CommandArgument);

                if (!IsProjectCompleted(projectId))
                {
                    lblDebug.Text = "Project is not marked as completed.";
                    return;
                }

                decimal remainingAmount = GetRemainingAmount(projectId);
                int freelancerId = GetFreelancerId(projectId);

                if (remainingAmount <= 0)
                {
                    lblDebug.Text = "No remaining amount to pay.";
                    return;
                }

                if (freelancerId <= 0)
                {
                    lblDebug.Text = "Freelancer not found.";
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string insertPayment = @"
                    INSERT INTO Transactions
                    (ProjectId, FromUserId, ToUserId, Amount, Gateway, Status, CreatedAt, PaymentType, RemainingAmount)
                    VALUES (@ProjectId, @FromUserId, @ToUserId, @Amount, @Gateway, @Status, GETDATE(), @PaymentType, @RemainingAmount)";

                    SqlCommand cmd = new SqlCommand(insertPayment, conn);
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@FromUserId", Session["UserId"]);
                    cmd.Parameters.AddWithValue("@ToUserId", freelancerId);
                    cmd.Parameters.AddWithValue("@Amount", remainingAmount);
                    cmd.Parameters.AddWithValue("@Gateway", "Manual");
                    cmd.Parameters.AddWithValue("@Status", "Success");
                    cmd.Parameters.AddWithValue("@PaymentType", "Final");
                    cmd.Parameters.AddWithValue("@RemainingAmount", 0);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblDebug.Text = "✅ Payment Successful! ₹" + remainingAmount;
                LoadProjects();
            }
            catch (Exception ex)
            {
                lblDebug.Text = "Error: " + ex.Message;
            }
        }
    }

    // ✅ Get Remaining Amount for a specific project
    private decimal GetRemainingAmount(int projectId)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
            SELECT 
                CASE 
                    WHEN ISNULL(pr.BidAmount,0) - ISNULL(SUM(t.Amount),0) < 0 THEN 0
                    ELSE ISNULL(pr.BidAmount,0) - ISNULL(SUM(t.Amount),0)
                END AS RemainingAmount
            FROM Proposals pr
            LEFT JOIN Transactions t 
                ON t.ProjectId = pr.ProjectId 
                AND t.Status = 'Success'
            WHERE pr.ProjectId=@ProjectId AND pr.Status='Approved'
            GROUP BY pr.BidAmount";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToDecimal(result) : 0;
        }
    }

    // ✅ Get Freelancer ID for this project
    private int GetFreelancerId(int projectId)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"SELECT TOP 1 FreelancerId 
                             FROM Proposals 
                             WHERE ProjectId=@ProjectId AND Status='Approved'";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }

    // ✅ CSS Helper for project status badges
    public string GetStatusClass(string status)
    {
        switch (status.ToLower())
        {
            case "pending": return "status-pending";
            case "approved": return "status-approved";
            case "inprogress": return "status-inprogress";
            case "completed": return "status-completed";
            default: return "status-pending";
        }
    }
}
