using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Freelancer_ViewProjectDetails : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int projectId = 0;

            if (Request.QueryString["ProjectId"] != null)
            {
                projectId = Convert.ToInt32(Request.QueryString["ProjectId"]);

                using (SqlConnection con = new SqlConnection(constr))
                {
                    string query = @"
                        SELECT 
                            P.ProjectId, P.Title, P.Description, P.Budget, P.Status, P.CreatedAt,
                            U.UserName, U.Email, U.Mobile, U.Photo, U.Role,
                            U.CompanyName, U.Address, U.Cdescription, U.Fdescription
                        FROM Projects P
                        INNER JOIN Users U ON P.UserId = U.UserId
                        WHERE P.ProjectId = @ProjectId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblTitle.Text = reader["Title"].ToString();
                            lblDescription.Text = reader["Description"].ToString();
                            lblBudget.Text = reader["Budget"].ToString();
                            lblStatus.Text = reader["Status"].ToString();
                            lblCreatedAt.Text = Convert.ToDateTime(reader["CreatedAt"]).ToString("dd-MMM-yyyy");

                            lblClientName.Text = reader["UserName"].ToString();
                            lblClientEmail.Text = reader["Email"].ToString();
                            lblMobile.Text = reader["Mobile"].ToString();

                            lblCompanyName.Text = reader["CompanyName"] != DBNull.Value ? reader["CompanyName"].ToString() : "N/A";
                            lblCompanyAddress.Text = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : "N/A";
                            lblAboutClient.Text = reader["Cdescription"] != DBNull.Value ? reader["Cdescription"].ToString() : "N/A";

                            if (reader["Photo"] != DBNull.Value && !string.IsNullOrEmpty(reader["Photo"].ToString()))
                                imgProfile.ImageUrl = "~/uploads/ClientPhoto/" + reader["Photo"].ToString();
                            else
                                imgProfile.ImageUrl = "~/uploads/ClientPhoto/admin.png";
                        }
                    }
                }

                // ✅ Check if freelancer already gave bid
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string checkQuery = "SELECT COUNT(*) FROM Proposals WHERE ProjectId=@ProjectId AND FreelancerId=@UserId";
                    using (SqlCommand cmd = new SqlCommand(checkQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);
                        cmd.Parameters.AddWithValue("@UserId", Session["UserId"]); // assuming logged-in freelancer UserId is in Session
                        con.Open();
                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            // Show center popup message
                            ScriptManager.RegisterStartupScript(this, GetType(), "alreadyBid",
                                "Swal.fire({title: '⚠️ Already Given Bid', text: 'You have already submitted a bid for this project.', icon: 'warning', confirmButtonText: 'OK', allowOutsideClick: false});",
                                true);

                            // Disable navigation
                            btnnext.Visible = false;
                        }
                        else
                        {
                            // Allow bid submission
                            btnnext.NavigateUrl = "~/Freelancer/SubmitProposal.aspx?ProjectId=" + projectId;
                        }
                    }
                }
            }
        }
    }
}
