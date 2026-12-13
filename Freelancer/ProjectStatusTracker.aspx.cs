using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class Freelancer_ProjectStatusTracker : System.Web.UI.Page
{
    string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Ensure user is a logged-in freelancer
        if (Session["UserId"] == null || Session["Role"].ToString() != "Freelancer")
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    // Load all projects assigned to this freelancer
    private void LoadProjects()
    {
        int freelancerId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT p.ProjectId, p.Title, pr.BidAmount, p.Status, p.UserId AS ClientId
                FROM Projects p
                INNER JOIN Proposals pr ON p.ProjectId = pr.ProjectId
                WHERE pr.FreelancerId=@FreelancerId AND pr.Status='Approved'";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (!dt.Columns.Contains("Messages"))
                dt.Columns.Add("Messages", typeof(object));

            foreach (DataRow row in dt.Rows)
            {
                int projectId = Convert.ToInt32(row["ProjectId"]);
                row["Messages"] = LoadMessages(projectId, freelancerId);
            }

            rptFreelancerProjects.DataSource = dt;
            rptFreelancerProjects.DataBind();
        }
    }

    // Load all messages for a project relevant to this freelancer
    private List<Message> LoadMessages(int projectId, int freelancerId)
    {
        List<Message> messages = new List<Message>();

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = @"
                SELECT SenderRole, SenderName, MessageText, SentAt
                FROM ProjectMessages
                WHERE ProjectId=@ProjectId
                  AND (SenderId=@FreelancerId OR ToUserId=@FreelancerId OR SenderId IS NULL)
                ORDER BY SentAt ASC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            cmd.Parameters.AddWithValue("@FreelancerId", freelancerId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                messages.Add(new Message
                {
                    SenderRole = dr["SenderRole"].ToString(),
                    SenderName = dr["SenderName"].ToString(),
                    MessageText = dr["MessageText"].ToString(),
                    SentAt = Convert.ToDateTime(dr["SentAt"])
                });
            }
        }

        return messages;
    }

    // Send message from freelancer to client
    protected void btnSendMessage_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        int projectId = Convert.ToInt32(btn.CommandArgument);
        RepeaterItem item = (RepeaterItem)btn.NamingContainer;
        TextBox txtMessage = (TextBox)item.FindControl("txtMessage");

        if (!string.IsNullOrWhiteSpace(txtMessage.Text))
        {
            int clientId = GetClientId(projectId);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string insertQuery = @"
                    INSERT INTO ProjectMessages
                    (ProjectId, SenderId, ToUserId, SenderRole, SenderName, MessageText, SentAt)
                    VALUES (@ProjectId, @SenderId, @ToUserId, @SenderRole, @SenderName, @MessageText, GETDATE())";

                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@SenderId", Session["UserId"]); // freelancer
                cmd.Parameters.AddWithValue("@ToUserId", clientId);           // client
                cmd.Parameters.AddWithValue("@SenderRole", "Freelancer");
                cmd.Parameters.AddWithValue("@SenderName", Session["UserName"].ToString());
                cmd.Parameters.AddWithValue("@MessageText", txtMessage.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            txtMessage.Text = "";
            LoadProjects(); // refresh messages
        }
    }

    // Helper to get the client ID for a project
    private int GetClientId(int projectId)
    {
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT UserId FROM Projects WHERE ProjectId=@ProjectId";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);
            conn.Open();
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }

    // Status badge CSS
    protected string GetStatusClass(string status)
    {
        switch (status.ToLower())
        {
            case "pending": return "status-pending";
            case "approved": return "status-approved";
            case "inprogress": return "status-inprogress";
            case "completed": return "status-completed";
            default: return "status-pending";
        }
    }

    // Message model
    public class Message
    {
        public string SenderRole { get; set; }
        public string SenderName { get; set; }
        public string MessageText { get; set; }
        public DateTime SentAt { get; set; }
    }
}
