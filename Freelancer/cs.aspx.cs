using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class Freelancer_cs : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["LIS"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindProjectList();
        }
    }

    // ✅ Load approved or ongoing projects for this freelancer
    private void BindProjectList()
    {
        try
        {
            string freelancerId = Session["FreelancerId"].ToString();
            if (string.IsNullOrEmpty(freelancerId))
            {
                lblMessage.Text = "Session expired. Please login again.";
                return;
            }

            SqlCommand cmd = new SqlCommand(@"
                    SELECT P.ProjectId, P.Title, P.Status 
                    FROM Projects P
                    INNER JOIN Proposals PR ON P.ProjectId = PR.ProjectId
                    WHERE PR.FreelancerId = @FreelancerId
                      AND PR.Status = 'Approved'
                      AND P.Status <> 'Completed'
                ", con);

            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlProjects.DataSource = dt;
            ddlProjects.DataTextField = "Title";
            ddlProjects.DataValueField = "ProjectId";
            ddlProjects.DataBind();

            ddlProjects.Items.Insert(0, "-- Select Project --");
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Error loading projects: " + ex.Message;
        }
    }

    // ✅ When freelancer clicks "Mark as Completed"
    protected void btnMarkCompleted_Click(object sender, EventArgs e)
    {
        try
        {
            string freelancerId = Session["FreelancerId"].ToString();
            if (string.IsNullOrEmpty(freelancerId))
            {
                lblMessage.Text = "Session expired. Please login again.";
                return;
            }

            if (ddlProjects.SelectedIndex <= 0)
            {
                lblMessage.Text = "Please select a project.";
                return;
            }

            int projectId = Convert.ToInt32(ddlProjects.SelectedValue);

            SqlCommand cmd = new SqlCommand("sp_Freelancer_MarkProjectComplete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            lblMessage.Text = "✅ Project marked as Completed successfully.";
            BindProjectList(); // Refresh list
        }
        catch (Exception ex)
        {
            lblMessage.Text = "❌ Error: " + ex.Message;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
    }
}


