using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Freelancer_ViewRequests : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"].ToString() != "Freelancer")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProposals();
        }
    }

    public string GetStatusClass(string status)
    {
        switch (status.ToLower())
        {
            case "pending":
                return "status-badge status-pending";
            case "approved":
                return "status-badge status-approved";
            case "rejected":
                return "status-badge status-rejected";
            default:
                return "status-badge bg-secondary";
        }
    }

    private void LoadProposals()
    {
        int freelancerId = Convert.ToInt32(Session["UserId"]);  // Freelancer/Influencer Id
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT 
                    pr.ProposalId, 
                    pr.ProjectId, 
                    pr.BidAmount, 
                    pr.Timeline, 
                    pr.Message, 
                    pr.SubmittedAt, 
                    pr.Status,
                    p.Title, 
                    p.Description, 
                    p.Budget, 
                    p.Status AS ProjectStatus, 
                    p.CreatedAt, 
                    p.Approval
                FROM Proposals pr
                INNER JOIN Projects p ON pr.ProjectId = p.ProjectId
                WHERE pr.FreelancerId = @FreelancerId
                ORDER BY pr.SubmittedAt DESC";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);

                gvProposals.DataSource = dt;
                gvProposals.DataBind();
            }
        }
    }
}
