using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class Admin_ProjectDetails : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Request.QueryString["ProjectId"] != null)
        {

            
                HyperLink1.NavigateUrl = "~/Admin/ProjectManage.aspx";
            
            LoadProjectDetails(Convert.ToInt32(Request.QueryString["ProjectId"]));
        }
    }

    private void LoadProjectDetails(int projectId)
    {
        using (SqlConnection con = new SqlConnection(constr))
        {
            string query = @"
                SELECT P.ProjectId, P.Title, P.Description, P.Budget, P.Status, P.CreatedAt,
                       U.UserName, U.Email, U.Mobile, U.Photo,U.Cdescription, U.CompanyName, U.Address
                FROM Projects P
                INNER JOIN Users U ON P.UserId = U.UserId
                WHERE P.ProjectId = @ProjectId";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                lblTitle.Text = reader["Title"].ToString();
                lblDescription.Text = reader["Description"].ToString();
                lblBudget.Text = reader["Budget"].ToString();
                lblStatus.Text = reader["Status"].ToString();
                lblCreatedAt.Text = Convert.ToDateTime(reader["CreatedAt"]).ToString("dd-MMM-yyyy");
                lbldetails.Text = reader["Cdescription"].ToString();
                lblClientName.Text = reader["UserName"].ToString();
                lblClientEmail.Text = reader["Email"].ToString();
                lblClientMobile.Text = reader["Mobile"].ToString();
                lblCompanyName.Text = reader["CompanyName"] != DBNull.Value ? reader["CompanyName"].ToString() : "N/A";
                lblCompanyAddress.Text = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : "N/A";

                if (!(reader["Photo"] is DBNull) && !string.IsNullOrEmpty(reader["Photo"].ToString()))
                    imgClientPhoto.ImageUrl = "~/uploads/ClientPhoto/" + reader["Photo"].ToString();
                else
                    imgClientPhoto.ImageUrl = "~/uploads/ClientPhoto/admin.png";
            }
           
        }
    }
}
