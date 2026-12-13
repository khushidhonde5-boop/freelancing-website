using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

public partial class Freelancer_SubmitProposal : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string idStr = Request.QueryString["ProjectId"];

            if (!string.IsNullOrEmpty(idStr))
            {
                int projectId = Convert.ToInt32(idStr);
                loadprojecttitle(projectId);


            }
            else
            {
                Response.Redirect("~/Freelancer/ViewProjectsList.aspx");
            }

        }
    }

    protected void loadprojecttitle(int projectId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"select Title from Projects where ProjectId = @projectId";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            con.Open();
            object title = cmd.ExecuteScalar();
            lblProjectTitle.Text = "Project: " + title?.ToString();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int projectId = int.Parse(Request.QueryString["ProjectId"]);
        int influencerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"INSERT INTO Proposals (ProjectId, FreelancerId, BidAmount, Timeline, Message, SubmittedAt,Status)
                             VALUES (@ProjectId, @InfluencerId, @BidAmount, @Timeline, @Message, GETDATE(),@status)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@InfluencerId", influencerId);
            cmd.Parameters.AddWithValue("@BidAmount", txtBidAmount.Text.Trim());
            cmd.Parameters.AddWithValue("@Timeline", txtTimeline.Text.Trim());
            cmd.Parameters.AddWithValue("@Message", txtProposalMessage.Text.Trim());
            cmd.Parameters.AddWithValue("@status", "Pending");

            con.Open();
            int rows = cmd.ExecuteNonQuery();

            if (rows > 0)
            {
                ScriptManager.RegisterStartupScript(
     this,
     GetType(),
     "alertSuccess",
     @"
    Swal.fire({
        icon: 'success',
        title: '✅ Proposal submitted successfully!',
        text: 'It is Pending, wait for Approval.',
        allowOutsideClick: false,
        allowEscapeKey: false
    }).then((result) => {
        window.location = 'ViewRequests.aspx';
    });
    ",
     true
 );

                txtBidAmount.Text = "";
                txtTimeline.Text = "";
                txtProposalMessage.Text = "";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alertError", "alert('❌ Failed to submit proposal. Try again.');", true);
            }

        }
    }
}
