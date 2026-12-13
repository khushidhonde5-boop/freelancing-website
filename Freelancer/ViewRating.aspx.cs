using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class Freelancer_ViewRating : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadRatings();
    }

    private void LoadRatings()
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        int freelancerId = Convert.ToInt32(Session["UserId"]);
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT R.Rate, R.Comment, R.RatedAt, 
                       U.UserName AS ClientName     -- 👈 change column name if needed
                FROM Ratings R
                INNER JOIN Users U ON R.ClientId = U.UserId
                WHERE R.FreelancerId = @FreelancerId
                ORDER BY R.RatedAt DESC";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    rptRatings.DataSource = reader;
                    rptRatings.DataBind();
                    pnlNoRatings.Visible = false;
                }
                else
                {
                    pnlNoRatings.Visible = true;
                }
            }
        }
    }

    protected string GetStars(object rateObj)
    {
        int rating = Convert.ToInt32(rateObj);
        return new string('★', rating) + new string('☆', 5 - rating);
    }
}
