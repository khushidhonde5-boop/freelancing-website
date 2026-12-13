using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_ViewProjects : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LoadProjects();

    }
    private void LoadProjects()
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx"); // force login
            return;
        }

        int userId = Convert.ToInt32(Session["UserId"]);
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        string query = @"SELECT ProjectId, UserId, Title, Description, Budget, Status, CreatedAt, Approval
                     FROM Projects 
                     WHERE UserId = @UserId
                     ORDER BY CreatedAt DESC";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlDataAdapter da = new SqlDataAdapter(query, con))
        {
            da.SelectCommand.Parameters.AddWithValue("@UserId", userId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            // Filter only approved projects for display
            DataRow[] approvedRows = dt.Select("Approval = 'Approved'");
            DataTable approvedTable = dt.Clone(); // clone structure only
            foreach (var row in approvedRows)
                approvedTable.ImportRow(row);

            if (approvedTable.Rows.Count > 0)
            {
                gvProjects.DataSource = approvedTable;
                gvProjects.DataBind();
                lblMessage.Text = ""; // clear message if approved projects exist
            }
            else
            {
                gvProjects.DataSource = null;
                gvProjects.DataBind();
                lblMessage.Text = "Your project is pending for admin approval.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
    protected void gvProjects_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvProjects.EditIndex = e.NewEditIndex;
        LoadProjects();
    }

    protected void gvProjects_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvProjects.EditIndex = -1;
        LoadProjects();
    }

    protected void gvProjects_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int projectId = Convert.ToInt32(gvProjects.DataKeys[e.RowIndex].Value);
        GridViewRow row = gvProjects.Rows[e.RowIndex];

        string title = ((TextBox)row.Cells[0].Controls[0]).Text.Trim();
        string description = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
        string budgetText = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
        string status = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

        decimal budget = 0;
        if (!decimal.TryParse(budgetText, out budget))
        {
            // handle invalid budget (simplest: set to 0)
            budget = 0;
        }

        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
        string updateQuery = "UPDATE Projects SET Title=@Title, Description=@Description, Budget=@Budget, Status=@Status WHERE ProjectId=@ProjectId";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
        {
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", description);
            cmd.Parameters.AddWithValue("@Budget", budget);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        gvProjects.EditIndex = -1;
        LoadProjects();
    }

    protected void gvProjects_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int projectId = Convert.ToInt32(gvProjects.DataKeys[e.RowIndex].Value);

        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
        string deleteQuery = "DELETE FROM Projects WHERE ProjectId=@ProjectId";

        using (SqlConnection con = new SqlConnection(connStr))
        using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
        {
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        LoadProjects();
    }


}