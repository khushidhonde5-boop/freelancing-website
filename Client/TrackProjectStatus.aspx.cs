using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;

public partial class Client_TrackProjectStatus : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadProjects();
        }
    }

    private void LoadProjects()
    {
        int clientId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"SELECT ProjectId, Title, Description, Status, Approval 
                             FROM Projects WHERE UserId=@ClientId ORDER BY CreatedAt DESC";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ClientId", clientId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dtProjects = new DataTable();
                da.Fill(dtProjects);

                List<ProjectWithMessages> projects = new List<ProjectWithMessages>();
                foreach (DataRow row in dtProjects.Rows)
                {
                    projects.Add(new ProjectWithMessages
                    {
                        ProjectId = Convert.ToInt32(row["ProjectId"]),
                        Title = row["Title"].ToString(),
                        Description = row["Description"].ToString(),
                        //Budget = Convert.ToDecimal(row["Budget"]),
                        Status = row["Status"].ToString(),
                        Approval = row["Approval"].ToString(),
                        Messages = LoadMessages(Convert.ToInt32(row["ProjectId"]))
                    });
                }

                rptProjects.DataSource = projects;
                rptProjects.DataBind();
            }
        }
    }
    private int GetApprovedFreelancerId(int projectId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"SELECT TOP 1 FreelancerId 
                         FROM Proposals 
                         WHERE ProjectId=@ProjectId AND Status='Approved'";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }

    private DataTable LoadMessages(int projectId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"SELECT SenderRole, SenderName, MessageText, SentAt 
                             FROM ProjectMessages WHERE ProjectId=@ProjectId ORDER BY SentAt ASC";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    protected void btnSendMessage_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        RepeaterItem item = (RepeaterItem)btn.NamingContainer;

        int projectId = Convert.ToInt32(btn.CommandArgument);
        TextBox txtMessage = (TextBox)item.FindControl("txtMessage");

        if (!string.IsNullOrWhiteSpace(txtMessage.Text))
        {
            int freelancerId = GetApprovedFreelancerId(projectId);
            if (freelancerId == 0)
            {
                // No approved freelancer yet
                return;
            }

            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = @"INSERT INTO ProjectMessages 
                             (ProjectId, SenderRole, SenderName, MessageText, SentAt, ToUserId) 
                             VALUES (@ProjectId, @SenderRole, @SenderName, @MessageText, GETDATE(), @ToUserId)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@SenderRole", "Client");
                    cmd.Parameters.AddWithValue("@SenderName", Session["UserName"].ToString());
                    cmd.Parameters.AddWithValue("@MessageText", txtMessage.Text.Trim());
                    cmd.Parameters.AddWithValue("@ToUserId", freelancerId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            txtMessage.Text = "";
            LoadProjects(); // refresh chat
        }
    }

    public string GetStatusClass(string status)
    {
        switch (status.ToLower())
        {
            case "pending": return "status-pending";
            case "approved": return "status-approved";
            case "inprogress": return "status-inprogress";
            case "completed": return "status-completed";
            default: return "";
        }
    }

    public class ProjectWithMessages
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Budget { get; set; }
        public string Status { get; set; }
        public string Approval { get; set; }
        public DataTable Messages { get; set; }
    }
}
