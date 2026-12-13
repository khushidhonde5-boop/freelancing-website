using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Client_ViewFreelancerlist : System.Web.UI.Page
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
                Fdescription,
                ExperienceYears,
                PortfolioLink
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
                        lblExperience.Text = reader["ExperienceYears"].ToString();
                        lbldescription.Text = reader["Fdescription"].ToString();
                        // Portfolio link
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
                        HyperLink1.NavigateUrl = "/Client/ViewBids.aspx?UserId=" + reader["UserId"].ToString();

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
