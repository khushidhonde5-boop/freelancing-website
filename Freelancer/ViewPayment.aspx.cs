using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class Freelancer_ViewPayment : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int freelancerId = Convert.ToInt32(Session["UserId"]);
            LoadProjects(freelancerId);
        }
    }

    // ✅ Load all approved projects for freelancer
    private void LoadProjects(int freelancerId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"
SELECT 
    pr.ProjectId, 
    pr.Title, 
    u.UserName AS ClientName, 
    p.BidAmount,
    ISNULL(SUM(t.Amount),0) AS PaidAmount,
    p.ProjectStatus
FROM Projects pr
INNER JOIN Proposals p 
    ON pr.ProjectId = p.ProjectId 
    AND p.Status = 'Approved'
INNER JOIN Users u 
    ON pr.UserId = u.UserId
LEFT JOIN Transactions t 
    ON t.ProjectId = pr.ProjectId 
    AND t.ToUserId = p.FreelancerId 
    AND t.Status = 'Success'
WHERE p.FreelancerId = @fid
GROUP BY pr.ProjectId, pr.Title, u.UserName, p.BidAmount, p.ProjectStatus
ORDER BY pr.ProjectId DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@fid", freelancerId);
            con.Open();

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            gvProjects.DataSource = dt;
            gvProjects.DataBind();
        }
    }

    // ✅ Mark project as completed (updates Proposals.ProjectStatus)
    protected void btnMarkComplete_Click(object sender, EventArgs e)
    {
        int freelancerId = Convert.ToInt32(Session["UserId"]);
        Button btn = (Button)sender;
        int projectId = Convert.ToInt32(btn.CommandArgument);

        using (SqlConnection con = new SqlConnection(constr))
        {
            // Update ProjectStatus in Proposals table for this freelancer
            string query = @"
UPDATE Proposals 
SET ProjectStatus = 'Completed' 
WHERE ProjectId = @pid AND FreelancerId = @fid";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@pid", projectId);
            cmd.Parameters.AddWithValue("@fid", freelancerId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        // Refresh grid
        LoadProjects(freelancerId);
    }

    // ✅ View all transactions related to a project
    protected void btnViewTransactions_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        int projectId = Convert.ToInt32(btn.CommandArgument);
        int freelancerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"
SELECT 
    TransactionId, 
    ProjectId, 
    FromUserId, 
    ToUserId, 
    Amount, 
    Gateway, 
    Status, 
    PaymentType, 
    RemainingAmount, 
    CreatedAt
FROM Transactions
WHERE ProjectId = @pid 
  AND ToUserId = @fid
ORDER BY CreatedAt DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@pid", projectId);
            cmd.Parameters.AddWithValue("@fid", freelancerId);
            con.Open();

            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            gvTransactions.DataSource = dt;
            gvTransactions.DataBind();
            pnlTransactions.Visible = dt.Rows.Count > 0;
        }
    }
}
