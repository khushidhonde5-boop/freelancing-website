using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;



public partial class Client_ViewFreelancerInfo : System.Web.UI.Page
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
Fexperience,

                Address,
                Fdescription,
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
                        lblNameMain.Text = reader["UserName"].ToString();
                        lblRoleMain.Text = reader["Role"].ToString();

                        lblName.Text = reader["UserName"].ToString();
                        lblRole.Text = reader["Role"].ToString();
                        lblEmail.Text = reader["Email"].ToString();
                        lblMobile.Text = reader["Mobile"].ToString();
                        lblSkills.Text = reader["Skills"].ToString();

                        // Use separate labels
                        lblExperienceYears.Text = reader["ExperienceYears"].ToString();
                        lbldescription.Text = reader["Fdescription"].ToString();
                        lbladdress.Text = reader["Address"].ToString();
                        lblFdescription.Text = reader["Fexperience"].ToString();
                        // Portfolio link
                        string portfolio = reader["PortfolioLink"] == DBNull.Value ? "" : reader["PortfolioLink"].ToString();
                        if (!string.IsNullOrEmpty(portfolio))
                        {
                            lnkPortfolio.NavigateUrl = portfolio;
                            lnkPortfolio.Text = "View Portfolio";
                            lnkPortfolio.Target = "_blank";
                        }
                        else
                        {
                            lnkPortfolio.Text = "No Portfolio Provided";
                            lnkPortfolio.NavigateUrl = "#";
                        }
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

                        // Photo
                        string photo = reader["Photo"] == DBNull.Value ? "" : reader["Photo"].ToString();
                        imgPhoto.ImageUrl = string.IsNullOrEmpty(photo)
                            ? "~/Uploads/Freelancerphoto/admin.png"
                            : "~/Uploads/Freelancerphoto/" + photo;
                        HyperLink1.NavigateUrl = "/Client/ViewBids.aspx?UserId=" + reader["UserId"].ToString();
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