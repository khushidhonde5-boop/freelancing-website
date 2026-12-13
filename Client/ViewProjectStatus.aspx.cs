using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_ViewProjectStatus : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null || Session["Role"].ToString() != "Client")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProjectStatus();
        }
    }

    private void LoadProjectStatus()
    {
        int clientId = Convert.ToInt32(Session["UserId"]);
        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT 
                    pr.ProjectId,
                    pr.Title,
                    pr.Status,
                    p.FreelancerId,
                    u.UserName AS FreelancerName,
                    u.Email AS FreelancerEmail,
                    p.BidAmount,
                    p.Timeline
                FROM Projects pr
                LEFT JOIN Proposals p ON pr.ProjectId = p.ProjectId AND p.Status = 'Approved'
                LEFT JOIN Users u ON p.FreelancerId = u.UserId
                WHERE pr.UserId = @ClientId
                ORDER BY pr.ProjectId DESC";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        gvProjects.DataSource = dt;
        gvProjects.DataBind();
    }

    protected void gvProjects_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status = DataBinder.Eval(e.Row.DataItem, "Status").ToString().ToLower();
            HyperLink hlPayment = (HyperLink)e.Row.FindControl("hlViewPayment");

            if (status == "completed")
            {
                // Make the "View Payment Details" button visible
                hlPayment.Visible = true;

                // Optional auto-redirect
                string projectId = DataBinder.Eval(e.Row.DataItem, "ProjectId").ToString();
                string freelancerId = DataBinder.Eval(e.Row.DataItem, "FreelancerId").ToString();

                string redirectUrl = "http://localhost:63847/Client/ViewPaymentDetails.aspx?ProjectId="
                                     + projectId +
                                     "&FreelancerId=" + freelancerId;

                // Auto redirect after 2 seconds
                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "redirectToPayment('" + redirectUrl + "');", true);

                // Auto redirect after 2 seconds
                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", $"redirectToPayment('{redirectUrl}');", true);
            }

            // Add badge color for status column
            TableCell statusCell = e.Row.Cells[5]; // assuming Status is the 6th column
            switch (status)
            {
                case "pending":
                    statusCell.CssClass = "status-badge status-pending";
                    break;
                case "in progress":
                    statusCell.CssClass = "status-badge status-inprogress";
                    break;
                case "completed":
                    statusCell.CssClass = "status-badge status-completed";
                    break;
            }
        }
    }
}
