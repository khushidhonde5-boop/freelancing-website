using System;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class Client_EditProfile : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Session["UserId"] != null)
        {
            LoadUserProfile();
        }
    }

    private void LoadUserProfile()
    {
        int userId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE UserId=@UserId AND Role='Client'", con);
            cmd.Parameters.AddWithValue("@UserId", userId);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtFullName.Text = dr["UserName"].ToString();
                txtEmail.Text = dr["Email"].ToString();
                txtMobile.Text = dr["Mobile"].ToString();
                txtPassword.Text = dr["PasswordHash"].ToString();
                txtCompanyName.Text = dr["CompanyName"].ToString();
                txtAddress.Text = dr["Address"].ToString();
                txtAboutMe.Text = dr["Cdescription"].ToString();

                if (!(dr["Photo"] is DBNull) && !string.IsNullOrEmpty(dr["Photo"].ToString()))
                {
                    imgPreview.ImageUrl = "~/uploads/ClientPhoto/" + dr["Photo"].ToString();
                }
                else
                {
                    imgPreview.ImageUrl = "~/uploads/ClientPhoto/admin.png";
                }
            }
            dr.Close();
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        int userId = Convert.ToInt32(Session["UserId"]);
        string fileName = "";

        if (fuPhoto.HasFile)
        {
            fileName = Path.GetFileName(fuPhoto.PostedFile.FileName);
            string path = Server.MapPath("~/uploads/ClientPhoto/") + fileName;
            fuPhoto.SaveAs(path);
        }

        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                UPDATE Users 
                SET UserName=@UserName, 
                    Email=@Email, 
                    Mobile=@Mobile, 
                    PasswordHash=@Password, 
                    CompanyName=@CompanyName, Cdescription=@Cdescription,
                    Address=@Address " +
                    (fuPhoto.HasFile ? ", Photo=@Photo" : "") + @"
                WHERE UserId=@UserId AND Role='Client'", con);

            cmd.Parameters.AddWithValue("@UserName", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
            cmd.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Cdescription", txtAboutMe.Text.Trim());
            if (fuPhoto.HasFile)
                cmd.Parameters.AddWithValue("@Photo", fileName);

            cmd.ExecuteNonQuery();

            lblMessage.Text = "Profile updated successfully!";
        }
    }
}
