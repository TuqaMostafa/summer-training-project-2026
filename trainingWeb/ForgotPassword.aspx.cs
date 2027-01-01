using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private string cs =
            ConfigurationManager
                .ConnectionStrings["tuqa13724"]
                .ConnectionString;


        protected void Page_Load(
            object sender,
            EventArgs e)
        {
        }


        protected void ButSendNewPass_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("Forgot");

            if (!Page.IsValid)
            {
                return;
            }


            string email =
                TextGetEmail.Text.Trim();


            if (string.IsNullOrWhiteSpace(email))
            {
                LabForgotInfo.Text =
                    "أدخل البريد الإلكتروني.";

                return;
            }


            if (email.Length > 150)
            {
                LabForgotInfo.Text =
                    "البريد الإلكتروني طويل جدًا.";

                return;
            }


            if (!Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                LabForgotInfo.Text =
                    "أدخل بريدًا إلكترونيًا صحيحًا.";

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlTransaction transaction =
                    con.BeginTransaction();


                try
                {
                    int internFileNo = 0;
                    int supervisorID = 0;

                    bool isIntern = false;
                    bool isSupervisor = false;



                    SqlCommand internCmd =
                        new SqlCommand(
                            @"
                            SELECT TOP 1
                                FileNo
                            FROM Intern
                            WHERE Email = @Email
                            ",
                            con,
                            transaction);

                    internCmd.Parameters.AddWithValue(
                        "@Email",
                        email);


                    object internResult =
                        internCmd.ExecuteScalar();


                    if (internResult != null &&
                        internResult != DBNull.Value)
                    {
                        internFileNo =
                            Convert.ToInt32(
                                internResult);

                        isIntern = true;
                    }


                    SqlCommand supervisorCmd =
                        new SqlCommand(
                            @"
                            SELECT TOP 1
                                SupervisorID
                            FROM Supervisor
                            WHERE Email = @Email
                            ",
                            con,
                            transaction);

                    supervisorCmd.Parameters.AddWithValue(
                        "@Email",
                        email);


                    object supervisorResult =
                        supervisorCmd.ExecuteScalar();


                    if (supervisorResult != null &&
                        supervisorResult != DBNull.Value)
                    {
                        supervisorID =
                            Convert.ToInt32(
                                supervisorResult);

                        isSupervisor = true;
                    }



                    if (!isIntern &&
                        !isSupervisor)
                    {
                        transaction.Rollback();

                        LabForgotInfo.Text =
                            "البريد الإلكتروني غير مسجل.";

                        return;
                    }


                    if (isIntern &&
                        isSupervisor)
                    {
                        transaction.Rollback();

                        LabForgotInfo.Text =
                            "هذا البريد الإلكتروني مرتبط بأكثر من حساب. يرجى التواصل مع الإدارة.";

                        return;
                    }



                    string newPassword =
                        GenerateTemporaryPassword();


                    string passwordHash =
                        PasswordHelper.HashPassword(
                            newPassword);



                    SqlCommand updateCmd;


                    if (isSupervisor)
                    {
                        updateCmd =
                            new SqlCommand(
                                @"
                                UPDATE Supervisor
                                SET Password = @Password
                                WHERE SupervisorID = @UserID
                                ",
                                con,
                                transaction);

                        updateCmd.Parameters.AddWithValue(
                            "@UserID",
                            supervisorID);
                    }
                    else
                    {
                        updateCmd =
                            new SqlCommand(
                                @"
                                UPDATE Intern
                                SET Password = @Password
                                WHERE FileNo = @UserID
                                ",
                                con,
                                transaction);

                        updateCmd.Parameters.AddWithValue(
                            "@UserID",
                            internFileNo);
                    }


                    updateCmd.Parameters.AddWithValue(
                        "@Password",
                        passwordHash);


                    int affected =
                        updateCmd.ExecuteNonQuery();


                    if (affected != 1)
                    {
                        throw new Exception(
                            "تعذر تحديث كلمة السر.");
                    }


                    SendTemporaryPasswordEmail(
                        email,
                        newPassword);


                    transaction.Commit();


                    LabForgotInfo.ForeColor =
                        System.Drawing.Color.Green;

                    LabForgotInfo.Text =
                        " أُرسلت كلمة السر المؤقتة إلى بريدك الإلكتروني.";

                    TextGetEmail.Text = "";


                    Response.Redirect(
                        "login.aspx");
                }
                catch
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }


                    LabForgotInfo.ForeColor =
                        System.Drawing.Color.Red;

                    LabForgotInfo.Text =
                        "تعذر إرسال كلمة السر المؤقتة. لم تُغيَّر كلمة السر.";
                }
            }
        }

        private string GenerateTemporaryPassword()
        {
            const string letters =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz";

            const string all =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "0123456789";


            using (var rng =
                   System.Security.Cryptography
                       .RandomNumberGenerator.Create())
            {
                byte[] bytes =
                    new byte[8];

                rng.GetBytes(bytes);


                StringBuilder result =
                    new StringBuilder();

                result.Append(
                    letters[
                        bytes[0] %
                        letters.Length]);

                for (int i = 1;
                     i < 8;
                     i++)
                {
                    result.Append(
                        all[
                            bytes[i] %
                            all.Length]);
                }


                return result.ToString();
            }
        }



        private void SendTemporaryPasswordEmail(
            string email,
            string password)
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


            string smtpPortValue =
                ConfigurationManager
                    .AppSettings["SmtpPort"];


            if (string.IsNullOrWhiteSpace(
                senderEmail))
            {
                throw new Exception(
                    "EmailAddress غير موجود في Web.config.");
            }


            if (string.IsNullOrWhiteSpace(
                senderPassword))
            {
                throw new Exception(
                    "EmailPassword غير موجود في Web.config.");
            }


            if (string.IsNullOrWhiteSpace(
                smtpHost))
            {
                throw new Exception(
                    "SmtpHost غير موجود في Web.config.");
            }


            int smtpPort;

            if (!int.TryParse(
                smtpPortValue,
                out smtpPort))
            {
                throw new Exception(
                    "SmtpPort غير صحيح في Web.config.");
            }


            using (MailMessage mail =
                   new MailMessage())
            {
                mail.From =
                    new MailAddress(
                        senderEmail);

                mail.To.Add(
                    email);

                mail.Subject =
                    "كلمة السر المؤقتة";


                mail.Body =
                    "مرحبًا،\r\n\r\n" +
                    "أنشئت كلمة سر مؤقتة لحسابك.\r\n\r\n" +
                    "كلمة السر المؤقتة هي:\r\n" +
                    password +
                    "\r\n\r\n" +
                    "يرجى تسجيل الدخول بها ثم تغييرها من صفحة تغيير كلمة السر.";


                mail.IsBodyHtml =
                    false;


                using (SmtpClient smtp =
                       new SmtpClient(
                           smtpHost,
                           smtpPort))
                {
                    smtp.EnableSsl =
                        true;


                    smtp.Credentials =
                        new NetworkCredential(
                            senderEmail,
                            senderPassword);


                    smtp.Send(mail);
                }
            }
        }
    }
}