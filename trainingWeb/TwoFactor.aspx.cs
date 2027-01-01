using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace tuqa13724App.trainingWeb
{
    public partial class TwoFactor : System.Web.UI.Page
    {
        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            

            if (Session["Pending2FA_OTP"] == null ||
                Session["Pending2FA_ID"] == null ||
                Session["Pending2FA_Role"] == null ||
                Session["Pending2FA_Email"] == null ||
                Session["Pending2FA_Expires"] == null)
            {
                Response.Redirect(
                    "login.aspx");

                return;
            }


            if (!IsPostBack)
            {
                TextOTP.Text = "";

                LabMessage.Text =
                    "أُرسل رمز التحقق إلى بريدك الإلكتروني.";
            }
        }


        protected void ButVerifyOTP_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("OTP");

            if (!Page.IsValid)
            {
                return;
            }



            if (Session["Pending2FA_OTP"] == null ||
                Session["Pending2FA_ID"] == null ||
                Session["Pending2FA_Role"] == null ||
                Session["Pending2FA_Expires"] == null)
            {
                LabMessage.Text =
                    "انتهت جلسة التحقق. أعد تسجيل الدخول.";

                return;
            }



            DateTime expires =
                Convert.ToDateTime(
                    Session["Pending2FA_Expires"]);


            if (DateTime.Now > expires)
            {
                LabMessage.Text =
                    "انتهت صلاحية رمز التحقق. أرسل رمزًا جديدًا.";

                return;
            }



            int attempts =
                Session["Pending2FA_Attempts"] == null
                    ? 0
                    : Convert.ToInt32(
                        Session["Pending2FA_Attempts"]);


            if (attempts >= 5)
            {
                LabMessage.Text =
                    " تجاوزت عدد المحاولات المسموح بها.";

                return;
            }


            string enteredOTP =
                TextOTP.Text.Trim();


            string actualOTP =
                Session["Pending2FA_OTP"]
                .ToString();



            if (!string.Equals(
                enteredOTP,
                actualOTP,
                StringComparison.Ordinal))
            {
                attempts++;

                Session["Pending2FA_Attempts"] =
                    attempts;

                LabMessage.Text =
                    "رمز التحقق غير صحيح.";

                return;
            }


            int userID =
                Convert.ToInt32(
                    Session["Pending2FA_ID"]);


            string role =
                Session["Pending2FA_Role"]
                .ToString();



            if (role == "Intern")
            {
                Session["FileNo"] =
                    userID;

                Session["Role"] =
                    "Intern";

                Clear2FASession();

                Response.Redirect(
                    "Intern/Home.aspx");

                return;
            }


            if (role == "Supervisor")
            {
                Session["SupervisorID"] =
                    userID;

                Session["Role"] =
                    "Supervisor";

                Clear2FASession();

                Response.Redirect(
                    "Supervisor/Home.aspx");

                return;
            }


            Clear2FASession();

            Response.Redirect(
                "login.aspx");
        }



        protected void ButResendOTP_Click(
            object sender,
            EventArgs e)
        {
            if (Session["Pending2FA_Email"] == null ||
                Session["Pending2FA_ID"] == null ||
                Session["Pending2FA_Role"] == null)
            {
                Response.Redirect(
                    "login.aspx");

                return;
            }


            string email =
                Session["Pending2FA_Email"]
                .ToString();


            string newOTP =
                GenerateOTP();


            Session["Pending2FA_OTP"] =
                newOTP;

            Session["Pending2FA_Expires"] =
                DateTime.Now.AddMinutes(5);

            Session["Pending2FA_Attempts"] =
                0;


            try
            {
                SendOTPEmail(
                    email,
                    newOTP);

                LabMessage.Text =
                    "أُرسل رمز تحقق جديد إلى بريدك الإلكتروني.";
            }
            catch
            {
                LabMessage.Text =
                    "تعذر إرسال رمز التحقق.";
            }
        }



        private string GenerateOTP()
        {
            byte[] bytes =
                new byte[4];


            using (RandomNumberGenerator rng =
                   RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }


            int number =
                Math.Abs(
                    BitConverter.ToInt32(
                        bytes,
                        0));


            int otp =
                100000 +
                (number % 900000);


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