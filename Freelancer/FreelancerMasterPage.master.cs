using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

public partial class Freelancer_MasterPage : System.Web.UI.MasterPage
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // ✅ Validate session
            if (Session["UserId"] != null)
            {
                string id = Session["UserId"].ToString();

                using (SqlConnection con = new SqlConnection(constr))
                {
                    string query = @"SELECT UserName, Role, Photo FROM Users WHERE UserId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Set name and role
                            lblUserName.Text = reader["UserName"].ToString();
                            lblRole.Text = System.Drawing.Color.White.ToString();
                            lblRole.Text = reader["Role"].ToString();

                            // ✅ Load profile image
                            if (!(reader["Photo"] is DBNull))
                            {
                                string photoFileName = reader["Photo"].ToString(); // Assuming filename like 'abc.jpg'
                                string relativePath = "~/uploads/Freelancerphoto/" + photoFileName;
                                string absolutePath = Server.MapPath(relativePath);

                                if (File.Exists(absolutePath))
                                {
                                    imgProfile.ImageUrl = relativePath;
                                }
                                else
                                {
                                    imgProfile.ImageUrl = "~/uploads/ClientPhoto/admin.png"; // fallback
                                }
                            }
                            else
                            {
                                imgProfile.ImageUrl = "~/uploads/ClientPhoto/admin.png"; // fallback
                            }
                        }
                        else
                        {
                            // No such user
                            lblUserName.Text = "Guest";
                            lblRole.Text = "Unknown";
                            imgProfile.ImageUrl = "~/uploads/ClientPhoto/admin.png";
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }
    }
}
