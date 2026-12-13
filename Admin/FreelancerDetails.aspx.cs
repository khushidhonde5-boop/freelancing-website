using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FreelancerDetails : System.Web.UI.Page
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
ExperienceYears,
                Fdescription,
Fexperience,
Fcurrentrole,
                ExperienceYears,
                PortfolioLink,
FreelancerDoc
            FROM Users
            WHERE UserId = @UserId AND Role = 'Freelancer'";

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
                        lblSkills.Text = reader["Skills"].ToString();
                        lblFdescription.Text = reader["Fdescription"].ToString();
                        lblExperienceYears.Text = reader["ExperienceYears"].ToString();
                        lblCompanyName.Text= reader["Fexperience"].ToString();
                        lblFcurrentrole.Text = reader["Fcurrentrole"].ToString();
                        string doc = reader["FreelancerDoc"].ToString();

                        if (!string.IsNullOrEmpty(doc))
                        {
                            lnkdoc.NavigateUrl = "~/User/Documents/" + doc;
                            lnkdoc.Text = "View Document";
                            lnkdoc.Target = "_blank";
                        }
                        else
                        {
                            lnkdoc.Text = "No Document";
                            lnkdoc.NavigateUrl = "#";
                        }
                        if (!string.IsNullOrEmpty(reader["PortfolioLink"].ToString()))
                        {
                            lnkPortfolio.NavigateUrl = reader["PortfolioLink"].ToString();
                            lnkPortfolio.Text = "View Portfolio";
                            lnkPortfolio.Target = "_blank";

                          
                        }
                        else
                        {
                            lnkPortfolio.Text = "No Portfolio Provided";
                            lnkPortfolio.NavigateUrl = "#";
                        }

                        // Example link to view freelancer bids
                        HyperLink1.NavigateUrl = "/Admin/ManageUsers.aspx?UserId=" + reader["UserId"].ToString();

                        // Photo
                        string photo = reader["Photo"].ToString();
                        imgPhoto.ImageUrl = string.IsNullOrEmpty(photo)
                            ? "~/Uploads/Freelancerphoto/admin.png"
                            : "~/Uploads/Freelancerphoto/" + photo;
                    }
                    else
                    {
                        lblName.Text = "❌ No freelancer found.";
                    }
                }
            }
        }
    }

}