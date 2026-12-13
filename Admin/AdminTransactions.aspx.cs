using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_AdminTransactions : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTransactions();
        }
    }

    private void LoadTransactions()
    {
        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
SELECT 
    t.TransactionId,
    p.Title AS ProjectTitle,
    c.UserName AS ClientName,
    f.UserName AS FreelancerName,
    t.Amount,
    t.PaymentType,
    t.Gateway,
    t.Status,
    t.CreatedAt
FROM Transactions t
INNER JOIN Projects p ON t.ProjectId = p.ProjectId
INNER JOIN Users c ON t.FromUserId = c.UserId
INNER JOIN Users f ON t.ToUserId = f.UserId
ORDER BY t.CreatedAt DESC
";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }

        gvTransactions.DataSource = dt;
        gvTransactions.DataBind();
    }
}
