using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class Client_ViewBids : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"]?.ToString() != "Client")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProposals();
        }
    }

    private void LoadProposals()
    {
        DataTable dt = new DataTable();
        int clientId = Convert.ToInt32(Session["UserId"]);
        int minRating = Convert.ToInt32(ddlRating.SelectedValue);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            // Build the base query including Ratings
            string query = @"
SELECT 
    p.ProposalId,
    p.ProjectId,
    p.FreelancerId,
    pr.Title,
    u.UserName AS FreelancerName,
    u.Email AS FreelancerEmail,
    u.UserId,
    u.Mobile,
    ISNULL(AVG(r.Rate), 0) AS FreelancerRating,
    p.BidAmount,
    p.Timeline,
    p.Message,
    p.SubmittedAt,
    p.Status,
    CASE 
        WHEN EXISTS (
            SELECT 1 FROM Transactions t
            WHERE t.ProjectId = p.ProjectId
              AND t.FromUserId = @ClientId
              AND t.ToUserId = p.FreelancerId
              AND t.Status = 'Success'
        ) THEN 1 ELSE 0
    END AS HasPaid
FROM Proposals p
INNER JOIN Projects pr ON p.ProjectId = pr.ProjectId
INNER JOIN Users u ON p.FreelancerId = u.UserId
LEFT JOIN Ratings r ON r.FreelancerId = u.UserId
WHERE pr.UserId = @ClientId
GROUP BY 
    p.ProposalId, p.ProjectId, p.FreelancerId, 
    pr.Title, u.UserName, u.Email, u.UserId, u.Mobile, 
    p.BidAmount, p.Timeline, p.Message, p.SubmittedAt, p.Status
";

            // If filtering by minimum rating
            if (minRating > 0)
            {
                query = @"
SELECT * FROM (
    " + query + @"
) AS Sub
WHERE FreelancerRating >= @MinRating
ORDER BY FreelancerRating DESC, SubmittedAt DESC";
            }
            else
            {
                query += " ORDER BY ISNULL(AVG(r.Rate), 0) DESC, p.SubmittedAt DESC";
            }

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                if (minRating > 0)
                    cmd.Parameters.AddWithValue("@MinRating", minRating);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        gvBids.DataSource = dt;
        gvBids.DataBind();
    }

    protected void ddlRating_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadProposals();
    }

    protected void gvBids_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Accept" || e.CommandName == "Reject")
        {
            int proposalId = Convert.ToInt32(e.CommandArgument);
            string newStatus = (e.CommandName == "Accept") ? "Approved" : "Rejected";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string updateQuery = "UPDATE Proposals SET Status = @Status WHERE ProposalId = @ProposalId";
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@ProposalId", proposalId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadProposals();
        }
        else if (e.CommandName == "Pay")
        {
            int proposalId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT ProjectId, FreelancerId FROM Proposals WHERE ProposalId = @ProposalId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProposalId", proposalId);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int projectId = Convert.ToInt32(dr["ProjectId"]);
                    int freelancerId = Convert.ToInt32(dr["FreelancerId"]);

                    // Pass both IDs in the query string
                    Response.Redirect("ViewPaymentDetails.aspx?ProjectId=" + projectId + "&FreelancerId=" + freelancerId);
                }
                else
                {
                    Response.Write("<script>alert('Project or Freelancer not found.');</script>");
                }
            }
        }
    }
    public string GetStatusClass(string status)
    {
        switch (status?.ToLower())
        {
            case "approved":
                return "status-badge status-approved";
            case "rejected":
                return "status-badge status-rejected";
            case "pending":
                return "status-badge status-pending";
            default:
                return "badge bg-secondary";
        }
    }
}
