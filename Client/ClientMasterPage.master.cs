using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

public partial class Client_MasterPage : System.Web.UI.MasterPage
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // ✅ Ensure user is logged in
            if (Session["UserId"] != null)
            {
                string userId = Session["UserId"].ToString();

                using (SqlConnection con = new SqlConnection(constr))
                {
                    string query = "SELECT UserName, Role, Photo FROM Users WHERE UserId = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        con.Open();

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            // Set labels
                            lblUserName.Text = reader["UserName"].ToString();
                            lblRole.Text = reader["Role"].ToString();

                            // Set profile image
                            if (!(reader["Photo"] is DBNull))
                            {
                                string photoFile = reader["Photo"].ToString(); // assuming it's saved as filename
                                string relativePath = "~/uploads/ClientPhoto/" + photoFile;
                                string absolutePath = Server.MapPath(relativePath);

                                if (File.Exists(absolutePath))
                                {
                                    imgProfile.ImageUrl = relativePath;
                                }
                                else
                                {
                                    imgProfile.ImageUrl = "~/uploads/Freelancerphoto/admin.png"; // fallback
                                }
                            }
                            else
                            {
                                imgProfile.ImageUrl = "~/uploads/Freelancerphoto/admin.png"; // fallback
                            }
                        }
                        else
                        {
                            lblUserName.Text = "Guest";
                            lblRole.Text = "Unknown";
                            imgProfile.ImageUrl = "~/uploads/Freelancerphoto/admin.png";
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
