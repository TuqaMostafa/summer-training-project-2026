using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb
{
    public partial class login : System.Web.UI.Page
    {
        private string cs =
            ConfigurationManager
                .ConnectionStrings["tuqa13724"]
                .ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void ButLoginClick(
            object sender,
            EventArgs e)
        {
            LabLoginMessage.Text = "";

            Page.Validate("Login");

            if (!Page.IsValid)
            {
                return;
            }


            string username =
                TextUser.Text.Trim();

            if (!Regex.IsMatch(
    username,
    @"^[A-Za-z0-9_]+$"))
            {
                LabLoginMessage.Text =
                    "اسم المستخدم يحتوي على رموز غير مسموحة.";

                return;
            }

            string password =
                TextPass.Text;


            if (string.IsNullOrWhiteSpace(password))
            {
                LabLoginMessage.Text =
                    "أدخل كلمة السر.";

                return;
            }

            if (!Regex.IsMatch(
                password,
                @"^[A-Za-z0-9]+$"))
            {
                LabLoginMessage.Text =
                    "كلمة السر يجب أن تحتوي على حروف إنجليزية وأرقام فقط.";

                return;
            }


            int userID = 0;

            string role = "";

            string dbPassword = "";

            string email = "";



            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand internCmd =
    new SqlCommand(
        @"
        SELECT TOP 1
            FileNo,
            Password,
            Email
        FROM Intern
        WHERE Username = @Username
        AND Status = 1
        ",
        con);

                internCmd.Parameters.AddWithValue(
                    "@Username",
                    username);


                using (SqlDataReader reader =
                       internCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        userID =
                            Convert.ToInt32(
                                reader["FileNo"]);

                        dbPassword =
                            reader["Password"] == DBNull.Value
                                ? ""
                                : reader["Password"].ToString();

                        email =
                            reader["Email"] == DBNull.Value
                                ? ""
                                : reader["Email"].ToString();

                        role = "Intern";
                    }
                }


                if (role == "")
                {
                    SqlCommand supervisorCmd =
                        new SqlCommand(
                            @"
                            SELECT TOP 1
                                SupervisorID,
                                Password,
                                Email
                            FROM Supervisor
                            WHERE Username = @Username
                            ",
                            con);

                    supervisorCmd.Parameters.AddWithValue(
                        "@Username",
                        username);


                    using (SqlDataReader reader =
                           supervisorCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userID =
                                Convert.ToInt32(
                                    reader["SupervisorID"]);

                            dbPassword =
                                reader["Password"] == DBNull.Value
                                    ? ""
                                    : reader["Password"].ToString();

                            email =
                                reader["Email"] == DBNull.Value
                                    ? ""
                                    : reader["Email"].ToString();

                            role = "Supervisor";
                        }
                    }
                }
            }



            if (role == "")
            {
                LabLoginMessage.Text =
                    "اسم المستخدم أو كلمة السر غير صحيحة.";

                return;
            }

            bool passwordValid = false;

            if (dbPassword.StartsWith(
                "PBKDF2|",
                StringComparison.Ordinal))
            {
                passwordValid =
                    PasswordHelper.VerifyPassword(
                        password,
                        dbPassword);
            }

            else
            {
                passwordValid =
                    string.Equals(
                        dbPassword,
                        password,
                        StringComparison.Ordinal);

                if (passwordValid)
                {
                    string passwordHash =
                        PasswordHelper.HashPassword(
                            password);


                    using (SqlConnection updateCon =
                           new SqlConnection(cs))
                    {
                        updateCon.Open();

                        SqlCommand updateCmd;

                        if (role == "Intern")
                        {
                            updateCmd =
                                new SqlCommand(
                                    @"
                                    UPDATE Intern
                                    SET Password = @Password
                                    WHERE FileNo = @UserID
                                    ",
                                    updateCon);
                        }
                        else
                        {
                            updateCmd =
                                new SqlCommand(
                                    @"
                                    UPDATE Supervisor
                                    SET Password = @Password
                                    WHERE SupervisorID = @UserID
                                    ",
                                    updateCon);
                        }

                        updateCmd.Parameters.AddWithValue(
                            "@Password",
                            passwordHash);

                        updateCmd.Parameters.AddWithValue(
                            "@UserID",
                            userID);

                        updateCmd.ExecuteNonQuery();
                    }
                }
            }


            if (!passwordValid)
            {
                LabLoginMessage.Text =
                    "اسم المستخدم أو كلمة السر غير صحيحة.";

                return;
            }



            if (string.IsNullOrWhiteSpace(email))
            {
                LabLoginMessage.Text =
                    "لا يوجد بريد إلكتروني مرتبط بهذا الحساب.";

                return;
            }


            string otp =
                GenerateOTP();


            Session["Pending2FA_ID"] =
                userID;

            Session["Pending2FA_Role"] =
                role;

            Session["Pending2FA_Email"] =
                email;

            Session["Pending2FA_OTP"] =
                otp;

            Session["Pending2FA_Expires"] =
                DateTime.Now.AddMinutes(5);

            Session["Pending2FA_Attempts"] =
                0;



            try
            {
                SendOTPEmail(
                    email,
                    otp);
            }
            catch
            {
                Clear2FASession();

                LabLoginMessage.Text =
                    "تعذر إرسال رمز التحقق إلى بريدك الإلكتروني.";

                return;
            }



            Response.Redirect(
                "TwoFactor.aspx");
        }



        private string GenerateOTP()
        {
            byte[] bytes = new byte[4];

            using (RandomNumberGenerator rng =
                   RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            uint number =
                BitConverter.ToUInt32(bytes, 0);

            uint otp =
                100000 + (number % 900000);

            return otp.ToString();
        }



        private void SendOTPEmail(
            string email,
            string otp)
        {
            string senderEmail =
                ConfigurationManager
                .AppSettings["EmailAddress"];

            string senderPassword =
                ConfigurationManager
                .AppSettings["EmailPassword"];

            string smtpHost =
                ConfigurationManager
                .AppSettings["SmtpHost"];

            int smtpPort =
                Convert.ToInt32(
                    ConfigurationManager
                    .AppSettings["SmtpPort"]);


            using (MailMessage mail =
                   new MailMessage())
            {
                mail.From =
                    new MailAddress(
                        senderEmail);

                mail.To.Add(
                    email);

                mail.Subject =
                    "رمز التحقق لتسجيل الدخول";

                mail.Body =
                    "مرحبًا،\r\n\r\n" +
                    "رمز التحقق لتسجيل الدخول هو:\r\n\r\n" +
                    otp +
                    "\r\n\r\n" +
                    "صلاحية الرمز 5 دقائق.";

                mail.IsBodyHtml =
                    false;


                using (SmtpClient smtp =
                       new SmtpClient(
                           smtpHost,
                           smtpPort))
                {
                    smtp.EnableSsl = true;

                    smtp.Credentials =
                        new NetworkCredential(
                            senderEmail,
                            senderPassword);

                    smtp.Send(mail);
                }
            }
        }


        private void Clear2FASession()
        {
            Session.Remove(
                "Pending2FA_ID");

            Session.Remove(
                "Pending2FA_Role");

            Session.Remove(
                "Pending2FA_Email");

            Session.Remove(
                "Pending2FA_OTP");

            Session.Remove(
                "Pending2FA_Expires");

            Session.Remove(
                "Pending2FA_Attempts");
        }
    }
}