using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

public partial class Client_RateFreelancer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Client")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (Request.QueryString["freelancerId"] != null)
            {
                int freelancerId;
                if (int.TryParse(Request.QueryString["freelancerId"], out freelancerId))
                {
                    LoadFreelancerInfo(freelancerId);
                    CheckIfAlreadyRated(freelancerId);
                }
                else
                {
                    ShowMessage("Invalid freelancer ID.", false);
                    btnSubmitRating.Enabled = false;
                }
            }
            else
            {
                ShowMessage("Freelancer ID not provided.", false);
                btnSubmitRating.Enabled = false;
            }
        }
    }

    private void LoadFreelancerInfo(int freelancerId)
    {
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT UserName FROM Users WHERE UserId = @UserId AND Role = 'freelancer'";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", freelancerId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    lblFreelancerName.Text = "Freelancer: " + result.ToString();
                }
                else
                {
                    ShowMessage("Freelancer not found.", false);
                    btnSubmitRating.Enabled = false;
                }
            }
        }
    }

    private void CheckIfAlreadyRated(int freelancerId)
    {
        int clientId = Convert.ToInt32(Session["UserId"]);
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string checkQuery = "SELECT COUNT(*) FROM Ratings WHERE ClientId = @ClientId AND FreelancerId = @FreelancerId";
            using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    ShowMessage("You have already rated this freelancer.", false);
                    btnSubmitRating.Enabled = false;
                }
            }
        }
    }

    protected void btnSubmitRating_Click(object sender, EventArgs e)
    {
        int rating = 0;

        if (star5.Checked) rating = 5;
        else if (star4.Checked) rating = 4;
        else if (star3.Checked) rating = 3;
        else if (star2.Checked) rating = 2;
        else if (star1.Checked) rating = 1;

        if (rating == 0)
        {
            ShowMessage("Please select a rating.", false);
            return;
        }

        string comment = txtComment.Text.Trim();
        if (string.IsNullOrWhiteSpace(comment))
        {
            ShowMessage("Please provide a comment.", false);
            return;
        }

        int freelancerId;
        if (!int.TryParse(Request.QueryString["freelancerId"], out freelancerId))
        {
            ShowMessage("Invalid freelancer ID.", false);
            return;
        }

        int clientId = Convert.ToInt32(Session["UserId"]);

        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            string insertQuery = @"
                INSERT INTO Ratings (ClientId, FreelancerId, Rate, Comment)
                VALUES (@ClientId, @FreelancerId, @Rate, @Comment)";

            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);
                cmd.Parameters.AddWithValue("@Rate", rating);
                cmd.Parameters.AddWithValue("@Comment", comment);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    ShowMessage("Thank you for rating the freelancer!", true);
                    txtComment.Text = "";
                    star1.Checked = star2.Checked = star3.Checked = star4.Checked = star5.Checked = false;
                    btnSubmitRating.Enabled = false;
                }
                else
                {
                    ShowMessage("Error saving rating. Please try again.", false);
                }
            }
        }
    }

    private void ShowMessage(string message, bool isSuccess)
    {
        lblMessage.Text = message;
        lblMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        lblMessage.Visible = true;
    }
}
