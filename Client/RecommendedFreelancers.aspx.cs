using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Client_RecommendedFreelancers : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadRecommendedFreelancers();
        }
    }

    private void LoadRecommendedFreelancers()
    {
        int clientId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            // User-Based Collaborative Filtering using Users table
            string userBasedQuery = @"
                SELECT DISTINCT u.UserId AS FreelancerId, u.UserName AS Name, u.Skills
                FROM Proposals p
                INNER JOIN Users u ON p.FreelancerId = u.UserId
                WHERE p.ClientId IN (
                    SELECT DISTINCT ClientId
                    FROM Proposals
                    WHERE FreelancerId IN (
                        SELECT FreelancerId FROM Proposals WHERE ClientId = @ClientId
                    )
                    AND ClientId != @ClientId
                )
                AND u.UserId NOT IN (
                    SELECT FreelancerId FROM Proposals WHERE ClientId = @ClientId
                )
                AND u.Role='Freelancer'";

            SqlCommand cmd = new SqlCommand(userBasedQuery, conn);
            cmd.Parameters.AddWithValue("@ClientId", clientId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptFreelancers.DataSource = dt;
            rptFreelancers.DataBind();
        }
    }
}
