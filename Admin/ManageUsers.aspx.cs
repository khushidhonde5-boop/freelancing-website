using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ManageUsers : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindUsers();
        }
    }

    private void BindUsers()
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"SELECT UserId, UserName, Email, Role, Mobile, IsApproved FROM Users";
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }
    }

    protected void gvUsers_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ViewUser")
        {
            string[] args = e.CommandArgument.ToString().Split('|');
            string userId = args[0];
            string role = args[1];

            if (role == "Freelancer")
            {
                Response.Redirect("FreelancerDetails.aspx?UserId=" + userId);
            }
            else if (role == "Client")
            {
                Response.Redirect("ClientDetails.aspx?UserId=" + userId);
            }
        }
        if (e.CommandName == "ToggleStatus")
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            ToggleUserStatus(userId);
        }
        else if (e.CommandName == "DeleteUser")
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            DeleteUser(userId);
        }
    }

    private void ToggleUserStatus(int userId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"UPDATE Users SET IsApproved = CASE WHEN IsApproved=1 THEN 0 ELSE 1 END WHERE UserId=@UserId";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        BindUsers(); // Refresh grid
    }
    protected void gvUsers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string role = DataBinder.Eval(e.Row.DataItem, "Role").ToString();

            // Apply color styles based on role
            if (role == "Client")
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0CEC5"); // Light cyan
            }
            else if (role == "Freelancer")
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#E8F5E9"); // Light green
            }
        }
    }

    private void DeleteUser(int userId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"DELETE FROM Users WHERE UserId=@UserId";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        BindUsers(); 
    }
}
