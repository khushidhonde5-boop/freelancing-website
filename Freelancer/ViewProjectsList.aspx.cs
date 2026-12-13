using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Freelancer_ViewProjectsList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            LoadProjects();
        }
    }
    protected void gvProjects_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ViewProject")
        {
            int projectId = Convert.ToInt32(e.CommandArgument);
            Response.Redirect("ViewProjectDetails.aspx?ProjectId=" + projectId);
        }
    }

    private void LoadProjects()
    {
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        // Only get approved projects
        string query = @"SELECT ProjectId, UserId, Title, Description, Budget, Status, CreatedAt 
                     FROM Projects 
                     WHERE Approval = 'Approved'  -- if stored as text
                     ORDER BY CreatedAt DESC";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlDataAdapter da = new SqlDataAdapter(query, con))
        {
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvProjects.DataSource = dt;
            gvProjects.DataBind();
        }
    }

}