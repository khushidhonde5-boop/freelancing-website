using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class Freelancer_ChangeProjectStatus : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"] == null || Session["Role"].ToString() != "Freelancer")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    protected void rptProjects_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView row = (DataRowView)e.Item.DataItem;
            string status = row["Status"].ToString().ToLower();

            Button btnMarkComplete = (Button)e.Item.FindControl("btnMarkComplete");
            if (status == "completed")
            {
                btnMarkComplete.Visible = false; // hide button if already completed
            }
        }
    }

    private void LoadProjects()
    {
        int freelancerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT p.ProjectId, p.Title, p.Status, pr.BidAmount
                FROM Projects p
                INNER JOIN Proposals pr ON p.ProjectId = pr.ProjectId
                WHERE pr.FreelancerId = @FreelancerId AND pr.Status = 'Approved'
                ORDER BY p.CreatedAt DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProjects.DataSource = dt;
            rptProjects.DataBind();
        }
    }

    protected void btnMarkComplete_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        int projectId = Convert.ToInt32(btn.CommandArgument);
        int freelancerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            // Start a transaction to ensure both updates happen together
            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                // 1️⃣ Update Projects table
                string updateProject = "UPDATE Projects SET Status = 'Completed' WHERE ProjectId = @ProjectId";
                SqlCommand cmd1 = new SqlCommand(updateProject, conn, tran);
                cmd1.Parameters.AddWithValue("@ProjectId", projectId);
                cmd1.ExecuteNonQuery();

                // 2️⃣ Update Proposals table (ProjectStatus column)
                string updateProposal = "UPDATE Proposals SET ProjectStatus = 'Completed' WHERE ProjectId = @ProjectId AND FreelancerId = @FreelancerId";
                SqlCommand cmd2 = new SqlCommand(updateProposal, conn, tran);
                cmd2.Parameters.AddWithValue("@ProjectId", projectId);
                cmd2.Parameters.AddWithValue("@FreelancerId", freelancerId);
                cmd2.ExecuteNonQuery();

                // Commit both updates
                tran.Commit();

                // Optional success message (you can display it on the page if needed)
                ScriptManager.RegisterStartupScript(this, GetType(), "successMsg", "alert('✅ Project marked as Completed successfully.');", true);
            }
            catch (Exception ex)
            {
                // Rollback if something goes wrong
                tran.Rollback();
                ScriptManager.RegisterStartupScript(this, GetType(), "errorMsg", "alert('❌ Error updating project status: " + ex.Message.Replace("'", "") + "');", true);
            }
        }

        LoadProjects(); // Refresh project list after update
    }

    protected string GetStatusClass(string status)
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
