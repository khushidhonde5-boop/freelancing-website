using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_AdminDashboard : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDashboard();
        }
    }

    private void LoadDashboard()
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            // Total Freelancers
            SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Freelancer'", conn);
            lblFreelancers.Text = cmd1.ExecuteScalar().ToString();

            // Total Clients
            SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Client'", conn);
            lblClients.Text = cmd2.ExecuteScalar().ToString();

            // Total Projects
            SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Projects", conn);
            lblProjects.Text = cmd3.ExecuteScalar().ToString();

            // Total Transactions
            SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Transactions", conn);
            lblTransactions.Text = cmd4.ExecuteScalar().ToString();

            // Approved Freelancers
            SqlCommand cmd5 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Freelancer' AND IsApproved=1", conn);
            lblApproved.Text = cmd5.ExecuteScalar().ToString();

            // Rejected Freelancers
            SqlCommand cmd6 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Freelancer' AND IsApproved=0 AND Comment IS NOT NULL", conn);
            lblRejected.Text = cmd6.ExecuteScalar().ToString();

            // Pending Freelancers
            SqlCommand cmd7 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Freelancer' AND IsApproved=0 AND Comment IS NULL", conn);
            lblPending.Text = cmd7.ExecuteScalar().ToString();

            // Approved Clients
            SqlCommand cmd8 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Client' AND IsApproved=1", conn);
            lblApprovedClients.Text = cmd8.ExecuteScalar().ToString();

            // Rejected Clients
            SqlCommand cmd9 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Client' AND IsApproved=0 AND Comment IS NOT NULL", conn);
            lblRejectedClients.Text = cmd9.ExecuteScalar().ToString();

            // Advance Payments
            SqlCommand cmd10 = new SqlCommand("SELECT COUNT(*) FROM Transactions WHERE PaymentType='Advance'", conn);
            lblAdvancePayments.Text = cmd10.ExecuteScalar().ToString();
            // Pending Clients
            SqlCommand cmd12 = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Client' AND IsApproved=0 AND Comment IS NULL", conn);
            lblPendingClients.Text = cmd10.ExecuteScalar().ToString();

            // Final Payments
            SqlCommand cmd11 = new SqlCommand("SELECT COUNT(*) FROM Transactions WHERE PaymentType='Final'", conn);
            lblFinalPayments.Text = cmd11.ExecuteScalar().ToString();
        }
    }
}
