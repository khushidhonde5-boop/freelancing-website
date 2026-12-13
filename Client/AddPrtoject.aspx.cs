using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

public partial class Client_AddPrtoject : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //LoadProjects(); // Load data only once on first load
        }
    }

    protected void btnAddProject_Click(object sender, EventArgs e)
    {
        try
        {
            string userRole = Session["Role"] != null ? Session["Role"].ToString() : "";

            if (userRole != "Client")
            {
                throw new Exception("Only clients can add projects.");
            }

            string clientIdStr = Session["UserId"] != null ? Session["UserId"].ToString() : "";
            int clientId;
            if (!int.TryParse(clientIdStr, out clientId))
            {
                throw new Exception("Invalid client UserId in session.");
            }

            string budgetStr = txtBudget.Text.Trim();
            decimal budget;
            if (!decimal.TryParse(budgetStr, out budget))
            {
                throw new Exception("Please enter a valid budget.");
            }

            string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

            string insertQuery = @"
            INSERT INTO Projects 
            (UserId, Title, Description, Budget, Status, CreatedAt,Approval)
            VALUES (@UserId, @Title, @Description, @Budget, @Status, @CreatedAt,@approval)";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(insertQuery, con))
            {
                cmd.Parameters.AddWithValue("@UserId", clientId);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Budget", budget);
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                cmd.Parameters.AddWithValue("@approval", "Pending");

                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtTitle.Text = "";
            txtDescription.Text = "";
            txtBudget.Text = "";
            ddlStatus.SelectedIndex = 0;

            //LoadProjects();
            ScriptManager.RegisterStartupScript(this, GetType(), "popupRedirect",
     "Swal.fire({ " +
     "icon: 'success', " +
     "title: 'Project Added Successfully!', " +
     "text: 'Redirecting to your projects...', " +
     "showConfirmButton: false, " +
     "timer: 2000, " +   // 2 seconds
     "timerProgressBar: true " +
     "}).then(() => { window.location='ViewProjects.aspx'; });", true);

        }
        catch (Exception ex)
        {
            throw new Exception("Error adding project: " + ex.Message);
        }

    }
}
