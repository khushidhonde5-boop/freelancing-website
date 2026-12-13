using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Admin_ProjectManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    private void LoadProjects()
    {
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
        string query = @"SELECT p.ProjectId, p.Title, p.Budget, p.Description, u.UserName, p.Approval
                         FROM Projects p
                         INNER JOIN Users u ON p.UserId = u.UserId
                         ORDER BY p.CreatedAt DESC";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlDataAdapter da = new SqlDataAdapter(query, con))
        {
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvProjects.DataSource = dt;
            gvProjects.DataBind();
        }
    }

    protected void gvProjects_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int projectId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "ViewProject")
        {
            Response.Redirect("~/Admin/ProjectDetails.aspx?ProjectId=" + projectId);
        }
        else if (e.CommandName == "ApproveProject")
        {
            UpdateProjectApproval(projectId, "Approved");
        }
        else if (e.CommandName == "BlockProject")
        {
            UpdateProjectApproval(projectId, "Blocked");
        }
    }

    private void UpdateProjectApproval(int projectId, string status)
    {
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
        string query = "UPDATE Projects SET Approval = @Approval WHERE ProjectId = @ProjectId";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@Approval", status);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        // Refresh grid after update
        LoadProjects();
    }
}
