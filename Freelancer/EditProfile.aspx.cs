using System;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class Freelancer_EditProfile : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Session["UserId"] != null)
        {
            LoadUserProfile();
        }
    }

    private void LoadUserProfile()
    {
        int userId = Convert.ToInt32(Session["UserId"]);

        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
    "SELECT UserName, Email, Mobile, PasswordHash, Skills, ExperienceYears, PortfolioLink, Fdescription, Photo, FreelancerDoc " +
    "FROM Users WHERE UserId=@UserId AND Role='Freelancer'", con);
            cmd.Parameters.AddWithValue("@UserId", userId);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtFullName.Text = dr["UserName"].ToString();
                txtEmail.Text = dr["Email"].ToString();
                txtMobile.Text = dr["Mobile"].ToString();
                txtPassword.Text = dr["PasswordHash"].ToString();

                txtSkills.Text = dr["Skills"].ToString();
                txtExperience.Text = dr["ExperienceYears"].ToString();
                txtPortfolio.Text = dr["PortfolioLink"].ToString();
                txtAboutMe.Text = dr["Fdescription"].ToString();
                string doc = dr["FreelancerDoc"].ToString();

                if (!string.IsNullOrEmpty(doc))
                {
                    lnkdoc.NavigateUrl = "~/User/Documents/" + doc;
                    lnkdoc.Text = "View Document";
                    lnkdoc.Target = "_blank";
                }
                else
                {
                    lnkdoc.Text = "No Document";
                    lnkdoc.NavigateUrl = "#";
                }
                if (!(dr["Photo"] is DBNull) && !string.IsNullOrEmpty(dr["Photo"].ToString()))
                {
                    imgPreview.ImageUrl = "~/uploads/FreelancerPhoto/" + dr["Photo"].ToString();
                }
                else
                {
                    imgPreview.ImageUrl = "~/uploads/FreelancerPhoto/admin.png";
                }
            }
            dr.Close();
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        int userId = Convert.ToInt32(Session["UserId"]);
        string photoFileName = "";
        string docFileName = "";

        // --- Save photo if uploaded ---
        if (fuPhoto.HasFile)
        {
            photoFileName = userId + "_FreelancerPhoto" + Path.GetExtension(fuPhoto.FileName);
            string path = Server.MapPath("~/uploads/FreelancerPhoto/") + photoFileName;
            fuPhoto.SaveAs(path);
        }

        // --- Save document if uploaded ---
        if (fuDocument.HasFile)
        {
            string ext = Path.GetExtension(fuDocument.FileName); // should be .pdf
            docFileName = userId + "_FreelancerDoc" + ext; // e.g., 3045_FreelancerDoc.pdf
            string docPath = Server.MapPath("~/User/Documents/") + docFileName;

            // Delete previous file if exists
            if (File.Exists(docPath))
                File.Delete(docPath);

            fuDocument.SaveAs(docPath);
        }

        using (SqlConnection con = new SqlConnection(constr))
        {
            con.Open();

            string query = @"
            UPDATE Users
            SET UserName=@UserName,
                Email=@Email,
                Mobile=@Mobile,
                PasswordHash=@Password,
                Skills=@Skills,
                ExperienceYears=@ExperienceYears,
                PortfolioLink=@Portfolio,
                Fdescription=@Fdescription";

            if (fuPhoto.HasFile)
                query += ", Photo=@Photo";
            if (fuDocument.HasFile)
                query += ", FreelancerDoc=@FreelancerDoc";

            query += " WHERE UserId=@UserId AND Role='Freelancer'";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserName", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
            cmd.Parameters.AddWithValue("@Skills", txtSkills.Text.Trim());
            cmd.Parameters.AddWithValue("@ExperienceYears", txtExperience.Text.Trim());
            cmd.Parameters.AddWithValue("@Portfolio", txtPortfolio.Text.Trim());
            cmd.Parameters.AddWithValue("@Fdescription", txtAboutMe.Text.Trim());
            cmd.Parameters.AddWithValue("@UserId", userId);

            if (fuPhoto.HasFile)
                cmd.Parameters.AddWithValue("@Photo", photoFileName);
            if (fuDocument.HasFile)
                cmd.Parameters.AddWithValue("@FreelancerDoc", docFileName);

            cmd.ExecuteNonQuery();
        }

        lblMessage.Text = "Profile updated successfully!";
        LoadUserProfile(); // refresh to show updated link
    }    //protected void btnUpdate_Click(object sender, EventArgs e)
    //{
    //    int userId = Convert.ToInt32(Session["UserId"]);
    //    string fileName = "";

    //    if (fuPhoto.HasFile)
    //    {
    //        fileName = Path.GetFileName(fuPhoto.PostedFile.FileName);
    //        string path = Server.MapPath("~/uploads/FreelancerPhoto/") + fileName;
    //        fuPhoto.SaveAs(path);
    //    }

    //    using (SqlConnection con = new SqlConnection(constr))
    //    {
    //        con.Open();

    //        SqlCommand cmd = new SqlCommand(@"
    //            UPDATE Users 
    //            SET UserName=@UserName, 
    //                Email=@Email, 
    //                Mobile=@Mobile, 
    //                PasswordHash=@Password, 
    //                Skills=@Skills, 
    //                ExperienceYears=@ExperienceYears, 
    //                PortfolioLink=@Portfolio, 
    //                Fdescription=@Fdescription " +
    //                (fuPhoto.HasFile ? ", Photo=@Photo" : "") + @"
    //            WHERE UserId=@UserId AND Role='Freelancer'", con);

    //        cmd.Parameters.AddWithValue("@UserName", txtFullName.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Skills", txtSkills.Text.Trim());
    //        cmd.Parameters.AddWithValue("@ExperienceYears", txtExperience.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Portfolio", txtPortfolio.Text.Trim());
    //        cmd.Parameters.AddWithValue("@Fdescription", txtAboutMe.Text.Trim());
    //        cmd.Parameters.AddWithValue("@UserId", userId);

    //        if (fuPhoto.HasFile)
    //            cmd.Parameters.AddWithValue("@Photo", fileName);

    //        cmd.ExecuteNonQuery();

    //        lblMessage.Text = "Profile updated successfully!";
    //    }
    //}
}
