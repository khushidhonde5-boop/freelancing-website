using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ClientDetails : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["UserId"] != null)
            {
                int userId;
                if (int.TryParse(Request.QueryString["UserId"], out userId))
                {
                    LoadFreelancerDetails(userId);
                }
                else
                {
                    lblName.Text = "❌ Invalid UserId.";
                }
            }
            else
            {
                lblName.Text = "❌ No UserId provided.";
            }
        }
    }
    private void LoadFreelancerDetails(int userId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"
            SELECT 
                UserId,
                Email,
                UserName,
                Role,
                Photo,
                Mobile,
                CreatedAt,
                IsApproved,
                Skills,
CompanyName,
Address,
Cdescription,
                Fdescription,
                ExperienceYears,
                PortfolioLink
            FROM Users
            WHERE UserId = @UserId AND Role = 'Client'";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblName.Text = reader["UserName"].ToString();
                        lblEmail.Text = reader["Email"].ToString();
                        lblMobile.Text = reader["Mobile"].ToString();
                        lblcn.Text = reader["CompanyName"].ToString();
                        lblca.Text = reader["Address"].ToString();
                        lbldescription.Text = reader["Cdescription"].ToString();
                        // Portfolio link
                      

                        // Example link to view freelancer bids
                        HyperLink1.NavigateUrl = "/Admin/ManageUsers.aspx?UserId=" + reader["UserId"].ToString();

                        // Photo
                        string photo = reader["Photo"].ToString();
                        imgPhoto.ImageUrl = string.IsNullOrEmpty(photo)
                            ? "~/Uploads/ClientPhoto/admin.png"
                            : "~/Uploads/ClientPhoto/" + photo;
                    }
                    else
                    {
                        lblName.Text = "❌ No Client found.";
                    }
                }
            }
        }
    }

}