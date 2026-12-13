using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Web.UI;

public partial class Register : System.Web.UI.Page
{
    protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFreelancer.Visible = ddlRole.SelectedValue == "Freelancer";
        pnlClient.Visible = ddlRole.SelectedValue == "Client";
    }
    protected void btnVerifyOTP_Click(object sender, EventArgs e)
    {
        if (Session["UserOTP"] == null)
        {
            lblmsg.Text = "Please request OTP first.";
            return;
        }

        if (txtOTP.Text.Trim() == Session["UserOTP"].ToString())
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "otpVerified",
            "Swal.fire({icon:'success',title:'OTP Verified!',text:'OTP Verified Successfully!',confirmButtonColor:'#18c1d6'});", true); Session["OTPVerified"] = true;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "otpInvalid",
            "Swal.fire({icon:'error',title:'Invalid OTP!',text:'Please enter correct OTP.',confirmButtonColor:'#d33'});", true);
        }
    }
    protected void btnSendOTP_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtEmail.Text))
        {
            lblmsg.Text = "Please enter email first.";
            return;
        }

        string otp = GenerateOTP();
        Session["UserOTP"] = otp;   // Store OTP in session

        try
        {

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("mycollegeproject02@gmail.com", "FreeLancer Pro");

            mail.To.Add(txtEmail.Text.Trim());
            mail.Subject = "Your Registration OTP";
            mail.Body = "Your OTP is: " + otp;
            mail.IsBodyHtml = false;

            SmtpClient smtp = new SmtpClient();
            smtp.Send(mail);

            ScriptManager.RegisterStartupScript(this, GetType(), "otpSuccess",
 "Swal.fire({icon:'success',title:'OTP Sent!',text:'OTP sent to your email successfully.',confirmButtonColor:'#18c1d6'});", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "otpError",
            "Swal.fire({icon:'error',title:'Error!',text:'Failed to send OTP. Please try again.',confirmButtonColor:'#d33'});", true);
        }
    }
    // Generate Random 6 Digit OTP
    private string GenerateOTP()
    {
        Random rnd = new Random();
        return rnd.Next(100000, 999999).ToString();
    }
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;


        using (SqlConnection con = new SqlConnection(connStr))
        {
            
            string photoPath = null;

            // PROFILE PHOTO UPLOAD
            if (fuProfilePhoto.HasFile)
            {
                string role = ddlRole.SelectedValue;
                string filename = Path.GetFileName(fuProfilePhoto.PostedFile.FileName);
                string folder = role == "Freelancer" ? "~/Uploads/Freelancerphoto/" : "~/Uploads/ClientPhoto/";

                string serverFolder = Server.MapPath(folder);

                if (!Directory.Exists(serverFolder))
                    Directory.CreateDirectory(serverFolder);

                string savePath = Path.Combine(serverFolder, filename);
                fuProfilePhoto.SaveAs(savePath);

                photoPath = filename;
            }
            
            con.Open();

            // INSERT USER AND RETURN USERID
            string query = @"
        INSERT INTO Users 
        (Email, PasswordHash, UserName, Role, Photo, Mobile, CreatedAt, IsApproved,
         Skills, ExperienceYears, FcurrentRole, PortfolioLink, CompanyName, Address, 
         Cdescription, Fdescription)
        OUTPUT INSERTED.UserId
        VALUES
        (@Email, @Password, @UserName, @Role, @Photo, @Mobile, GETDATE(), 0,
         @Skills, @ExperienceYears, @FcurrentRole, @PortfolioLink, @CompanyName, @Address,
         @Cdescription, @Fdescription)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
            cmd.Parameters.AddWithValue("@UserName", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@Role", ddlRole.SelectedValue);
            cmd.Parameters.AddWithValue("@Photo", (object)photoPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());

            cmd.Parameters.AddWithValue("@Skills", ddlRole.SelectedValue == "Freelancer" ? txtSkills.Text.Trim() : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ExperienceYears", ddlRole.SelectedValue == "Freelancer" ? txtExperienceyear.Text.Trim() : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FcurrentRole", ddlRole.SelectedValue == "Freelancer" ? txtFcurrentrole.Text.Trim() : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PortfolioLink", ddlRole.SelectedValue == "Freelancer" ? txtPortfolio.Text.Trim() : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Fdescription", ddlRole.SelectedValue == "Freelancer" ? txtFdescription.Text.Trim() : (object)DBNull.Value);
            //cmd.Parameters.AddWithValue("@Fexperience", ddlRole.SelectedValue == "Freelancer" ? txtexperience.Text.Trim() : (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@CompanyName", ddlRole.SelectedValue == "Client" ? txtCompanyName.Text.Trim() : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Cdescription", ddlRole.SelectedValue == "Client" ? txtCdescription.Text.Trim() : (object)DBNull.Value);

            string address = ddlRole.SelectedValue == "Freelancer" ? txtAddressF.Text.Trim()
                           : ddlRole.SelectedValue == "Client" ? txtAddress.Text.Trim()
                           : null;

            cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);

            // GET USERID
            int userId = Convert.ToInt32(cmd.ExecuteScalar());

            // DOCUMENT UPLOAD AFTER USERID
            if (ddlRole.SelectedValue == "Freelancer" && fudoc.HasFile)
            {
                string ext = Path.GetExtension(fudoc.FileName);
                string fileName = userId + "_FreelancerDoc" + ext;

                string folder = "~/User/Documents/";
                string serverFolder = Server.MapPath(folder);

                if (!Directory.Exists(serverFolder))
                    Directory.CreateDirectory(serverFolder);

                string savePath = Path.Combine(serverFolder, fileName);

                fudoc.SaveAs(savePath);

                string updateQuery = "UPDATE Users SET FreelancerDoc=@Doc WHERE UserId=@UserId";

                SqlCommand updateCmd = new SqlCommand(updateQuery, con);

                updateCmd.Parameters.AddWithValue("@Doc", fileName);
                updateCmd.Parameters.AddWithValue("@UserId", userId);

                updateCmd.ExecuteNonQuery();
            }

            con.Close();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "popup",
            "Swal.fire({icon:'success',title:'Registered Successfully!',timer:2000,showConfirmButton:false});", true);

            clear();
        }
    }
    //    protected void btnRegister_Click(object sender, EventArgs e)
    //    {
    //        string connStr = ConfigurationManager.ConnectionStrings["LIS"].ConnectionString;

    //        using (SqlConnection con = new SqlConnection(connStr))
    //        {
    //            string docPath = null;

    //            if (ddlRole.SelectedValue == "Freelancer" && fudoc.HasFile)
    //            {
    //                string ext = Path.GetExtension(fudoc.FileName);
    //                string fileName = userId + "_FreelancerDoc" + ext;

    //                string folder = "~/User/Documents/";
    //                string serverFolder = Server.MapPath(folder);

    //                if (!Directory.Exists(serverFolder))
    //                    Directory.CreateDirectory(serverFolder);

    //                string savePath = Path.Combine(serverFolder, fileName);

    //                fudoc.SaveAs(savePath);

    //                docPath = fileName;

    //                // Update document path in database
    //                string updateQuery = "UPDATE Users SET FreelancerDoc=@Doc WHERE UserId=@UserId";

    //                SqlCommand updateCmd = new SqlCommand(updateQuery, con);
    //                updateCmd.Parameters.AddWithValue("@Doc", docPath);
    //                updateCmd.Parameters.AddWithValue("@UserId", userId);
    //                updateCmd.ExecuteNonQuery();
    //            }
    //            string photoPath = null;

    //            // ✅ Handle profile photo upload
    //            if (fuProfilePhoto.HasFile)
    //            {
    //                string role = ddlRole.SelectedValue;
    //                string filename = Path.GetFileName(fuProfilePhoto.PostedFile.FileName);
    //                string folder = role == "Freelancer" ? "~/Uploads/Freelancerphoto/" : "~/Uploads/ClientPhoto/";

    //                string serverFolder = Server.MapPath(folder);
    //                if (!Directory.Exists(serverFolder))
    //                    Directory.CreateDirectory(serverFolder);

    //                string savePath = Path.Combine(serverFolder, filename);
    //                fuProfilePhoto.SaveAs(savePath);

    //                photoPath = filename; // Save only filename
    //            }

    //            // ✅ INSERT query — includes Photo column
    //            string query = @"
    //INSERT INTO Users 
    //(Email, PasswordHash, UserName, Role, Photo, Mobile, CreatedAt, IsApproved,
    // Skills, ExperienceYears, FcurrentRole, PortfolioLink, CompanyName, Address, Cdescription, Fdescription, Fexperience,FreelancerDoc)
    //VALUES
    //(@Email, @Password, @UserName, @Role, @Photo, @Mobile, GETDATE(), 0,
    // @Skills, @ExperienceYears, @FcurrentRole, @PortfolioLink, @CompanyName, @Address, @Cdescription, @Fdescription, @Fexperience,@FreelancerDoc)";

    //            using (SqlCommand cmd = new SqlCommand(query, con))
    //            {
    //                // Common fields
    //                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
    //                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim()); // ⚠️ Hash this if needed
    //                cmd.Parameters.AddWithValue("@UserName", txtName.Text.Trim());
    //                cmd.Parameters.AddWithValue("@Role", ddlRole.SelectedValue);
    //                cmd.Parameters.AddWithValue("@Photo", (object)photoPath ?? DBNull.Value);
    //                cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
    //                cmd.Parameters.AddWithValue("@Fexperience", ddlRole.SelectedValue == "Freelancer" ? txtexperience.Text.Trim() : (object)DBNull.Value);

    //                // Freelancer fields
    //                cmd.Parameters.AddWithValue("@Skills", ddlRole.SelectedValue == "Freelancer" ? txtSkills.Text.Trim() : (object)DBNull.Value);
    //                cmd.Parameters.AddWithValue("@ExperienceYears", ddlRole.SelectedValue == "Freelancer" ? txtExperienceyear.Text.Trim() : (object)DBNull.Value);
    //                cmd.Parameters.AddWithValue("@FcurrentRole", ddlRole.SelectedValue == "Freelancer" ? txtFcurrentrole.Text.Trim() : (object)DBNull.Value);
    //                cmd.Parameters.AddWithValue("@PortfolioLink", ddlRole.SelectedValue == "Freelancer" ? txtPortfolio.Text.Trim() : (object)DBNull.Value);
    //                cmd.Parameters.AddWithValue("@Fdescription", ddlRole.SelectedValue == "Freelancer" ? txtFdescription.Text.Trim() : (object)DBNull.Value);

    //                // Client fields
    //                cmd.Parameters.AddWithValue("@CompanyName", ddlRole.SelectedValue == "Client" ? txtCompanyName.Text.Trim() : (object)DBNull.Value);
    //                cmd.Parameters.AddWithValue("@Cdescription", ddlRole.SelectedValue == "Client" ? txtCdescription.Text.Trim() : (object)DBNull.Value);

    //                // Address field (used by both)
    //                string address = ddlRole.SelectedValue == "Freelancer" ? txtAddressF.Text.Trim()
    //                               : ddlRole.SelectedValue == "Client" ? txtAddress.Text.Trim()
    //                               : null;
    //                cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
    //                cmd.Parameters.AddWithValue("@FreelancerDoc",
    //    ddlRole.SelectedValue == "Freelancer" ? (object)docPath ?? DBNull.Value : DBNull.Value);
    //                // ✅ Execute
    //                con.Open();
    //                cmd.ExecuteNonQuery();
    //                con.Close();

    //                // ✅ Success alert
    //                string script = @"
    //Swal.fire({
    //    icon: 'success',
    //    title: 'Registered Successfully!',
    //    text: 'Successful Attempt...',
    //    showConfirmButton: false,
    //    timer: 2000
    //});";

    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "popupRedirect", script, true);

    //                clear(); // Reset form
    //            }
    //        }
    //    }

    private void clear()
    {
        txtAddress.Text = "";
       // txtexperience.Text = "";
        txtFcurrentrole.Text = "";
        txtExperienceyear.Text = "";
        txtEmail.Text = "";
        txtAddressF.Text = "";
        txtCdescription.Text = "";
        txtMobile.Text = "";
        txtPassword.Text = "";
        txtPortfolio.Text = "";
        txtSkills.Text = "";
        txtName.Text = "";
        txtCompanyName.Text = "";
        ddlRole.SelectedIndex = 0;
        txtFdescription.Text = "";
    }
}
