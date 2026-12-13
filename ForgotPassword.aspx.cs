using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

public partial class ForgotPassword : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        string email = txtEmail.Text.Trim();
        string role = ddlRole.SelectedValue;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(role))
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Please enter email and select a role.";
            return;
        }
        if (role == "Admin")
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                string query = @"select username,password from AdminLogin where username=@u ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@u", txtEmail.Text);
                    SqlDataReader read = cmd.ExecuteReader();

                    if (read.Read())
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Text = "The password is:" + read["password"].ToString();
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "No data found for this email and role.";
                    }


                }
            }
        }
        else
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT PasswordHash FROM Users WHERE Email=@email AND Role = @Role";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@Role", role);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string userName = reader["PasswordHash"].ToString();
                        // Here you would send a reset link or OTP in real app

                        lblMessage.CssClass = "text-success";
                        lblMessage.Text = "The Password is:" + userName;
                    }
                    else
                    {
                        lblMessage.CssClass = "text-danger";
                        lblMessage.Text = "No account found for this email and role.";
                    }
                }
            }
        }
    }
}
