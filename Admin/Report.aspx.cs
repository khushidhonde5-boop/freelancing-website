using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Report : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadClients();
            LoadFreelancers();
            LoadReport();
        }
    }

    private void LoadClients()
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT UserId, UserName FROM Users WHERE Role='Client'";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ddlClient.DataSource = dt;
            ddlClient.DataTextField = "UserName";
            ddlClient.DataValueField = "UserId";
            ddlClient.DataBind();
            ddlClient.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All Clients", "0"));
        }
    }

    private void LoadFreelancers()
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT UserId, UserName FROM Users WHERE Role='Freelancer'";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            ddlFreelancer.DataSource = dt;
            ddlFreelancer.DataTextField = "UserName";
            ddlFreelancer.DataValueField = "UserId";
            ddlFreelancer.DataBind();
            ddlFreelancer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All Freelancers", "0"));
        }
    }

    private void LoadReport()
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
WHERE 1=1
";

            if (ddlClient.SelectedValue != "0")
                query += " AND c.UserId = @ClientId";
            if (ddlFreelancer.SelectedValue != "0")
                query += " AND f.UserId = @FreelancerId";
            if (!string.IsNullOrEmpty(ddlPaymentType.SelectedValue))
                query += " AND t.PaymentType = @PaymentType";
            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                query += " AND t.Status = @Status";

            query += " ORDER BY t.CreatedAt DESC";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (ddlClient.SelectedValue != "0")
                    cmd.Parameters.AddWithValue("@ClientId", ddlClient.SelectedValue);
                if (ddlFreelancer.SelectedValue != "0")
                    cmd.Parameters.AddWithValue("@FreelancerId", ddlFreelancer.SelectedValue);
                if (!string.IsNullOrEmpty(ddlPaymentType.SelectedValue))
                    cmd.Parameters.AddWithValue("@PaymentType", ddlPaymentType.SelectedValue);
                if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }

        gvReport.DataSource = dt;
        gvReport.DataBind();

        // Calculate totals
        decimal totalAdvance = 0, totalFinal = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (row["PaymentType"].ToString() == "Advance")
                totalAdvance += Convert.ToDecimal(row["Amount"]);
            else if (row["PaymentType"].ToString() == "Final")
                totalFinal += Convert.ToDecimal(row["Amount"]);
        }

        lblTotalAdvance.Text = "Total Advance: " + totalAdvance.ToString("C");
        lblTotalFinal.Text = "Total Final: " + totalFinal.ToString("C");
    }

    protected void FilterChanged(object sender, EventArgs e)
    {
        LoadReport();
    }
}
