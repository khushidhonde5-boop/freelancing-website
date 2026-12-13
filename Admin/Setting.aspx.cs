using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

public partial class Admin_Setting : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select username,password from AdminLogin ", con);

            SqlDataReader dr = cmd.ExecuteReader();


            if (dr.Read())
            {
                txtUsername.Text = dr["username"].ToString();

            }


        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        string newUsername = txtUsername.Text.Trim();
        string currentPassword = txtCurrentPassword.Text.Trim();
        string newPassword = txtNewPassword.Text.Trim();
        string confirmPassword = txtConfirmPassword.Text.Trim();

        if (newPassword != confirmPassword)
        {
            lblMessage.Text = "⚠️ New password and confirm password do not match!";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();

            // Check current credentials
            string checkQuery = "SELECT COUNT(*) FROM AdminLogin WHERE Password=@CurrentPassword";
            using (SqlCommand cmdCheck = new SqlCommand(checkQuery, con))
            {
                cmdCheck.Parameters.AddWithValue("@CurrentPassword", currentPassword);

                int exists = (int)cmdCheck.ExecuteScalar();
                if (exists == 0)
                {
                    lblMessage.Text = "⚠️ Current username or password is incorrect!";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            // Update username and password
            string updateQuery = "UPDATE AdminLogin SET Username=@NewUsername, Password=@NewPassword WHERE Username=@NewUsername";
            using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, con))
            {
                cmdUpdate.Parameters.AddWithValue("@NewUsername", newUsername);
                cmdUpdate.Parameters.AddWithValue("@NewPassword", newPassword);

                int rows = cmdUpdate.ExecuteNonQuery();
                if (rows > 0)
                {
                    string script = "Swal.fire({ icon: 'success', title: 'Success', text: 'Password changed successfully!', confirmButtonColor: '#3085d6' });";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", script, true);
                }
                else
                {
                    string script = "Swal.fire({ icon: 'error', title: 'Oops...', text: 'Update failed. Try again!' });";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", script, true);
                }


            }
        }
    }
}