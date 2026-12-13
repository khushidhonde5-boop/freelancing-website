using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

public partial class Login : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text.Trim();
        string role = ddlUserType.SelectedValue;

        if (role == "Admin")
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string query = @"select username,password from AdminLogin where username=@u and password=@p";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@u", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                      
                        Session.Add("UserName", reader["username"].ToString());
                        Session.Add("Email", reader["password"].ToString());
                        Session.Add("Role", "Admin");
                        Response.Redirect("~/Admin/AdminDashboard.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "invalid data";
                    }

                }
            }
        }
        else
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = @"SELECT UserId, UserName, Email, PasswordHash, Role ,IsApproved
                         FROM Users  
                         WHERE Email = @Email 
                           AND PasswordHash = @PasswordHash 
                           AND Role = @Role";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", password);
                    cmd.Parameters.AddWithValue("@Role", role);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)  // ✅ check if at least one row exists
                    {
                        reader.Read();   // ✅ move to the first row
                        bool isApproved = Convert.ToBoolean(reader["IsApproved"]);
                        if (!isApproved)
                        {
                            lblMessage.CssClass = "text-danger";
                            lblMessage.Text = "Your account approval is pending by admin.";
                            return;
                        }
                        else
                        {


                            // Store session values
                            Session["UserId"] = reader["UserId"].ToString();
                            Session["UserName"] = reader["UserName"].ToString();
                            Session["Email"] = reader["Email"].ToString();
                            Session["Role"] = reader["Role"].ToString();

                            // Redirect based on role
                            if (role == "Freelancer")
                                Response.Redirect("/Freelancer/FreelancerDashboard.aspx");
                            else if (role == "Client")
                                Response.Redirect("/Client/ClientDashboard.aspx");
                        }

                    }
                    else
                    {
                        // ❌ Invalid credentials
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "Invalid email, password, or role.";
                    }
                }




            }
        }
    }
}