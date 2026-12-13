using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Freelancer_ProjectStatus : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"].ToString() != "Freelancer")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    private void LoadProjects()
    {
        int freelancerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
            SELECT pr.ProjectId, p.Title, pr.BidAmount, p.Status,
                   ISNULL(SUM(t.Amount),0) AS PaidAmount,
                   pr.BidAmount - ISNULL(SUM(t.Amount),0) AS RemainingAmount
            FROM Proposals pr
            INNER JOIN Projects p ON pr.ProjectId = p.ProjectId
            LEFT JOIN Transactions t ON p.ProjectId = t.ProjectId
            WHERE pr.FreelancerId=@FreelancerId AND pr.Status='Approved'
            GROUP BY pr.ProjectId, p.Title, pr.BidAmount, p.Status
            ORDER BY pr.ProjectId DESC";  // <-- Use pr.ProjectId instead of p.ProjectId

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProjects.DataSource = dt;
            rptProjects.DataBind();
        }
    }

    public string GetStatusClass(string status)
    {
        switch (status.ToLower())
        {
            case "pending": return "status-pending";
            case "approved": return "status-approved";
            case "inprogress": return "status-inprogress";
            case "completed": return "status-completed";
            default: return "";
        }
    }
}
