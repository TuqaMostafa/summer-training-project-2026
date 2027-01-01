using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace tuqa13724App.trainingWeb.Helpers
{
    public static class NotificationHelper
    {


        public static int CreateNotificationRecord(
            SqlConnection con,
            SqlTransaction trans,
            int fileNo,
            string title,
            string message,
            string notificationType)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    INSERT INTO Notifications
                    (
                        FileNo,
                        Title,
                        Message,
                        DateSent,
                        IsRead,
                        NotificationType,
                        EmailSent
                    )
                    VALUES
                    (
                        @FileNo,
                        @Title,
                        @Message,
                        @DateSent,
                        0,
                        @NotificationType,
                        0
                    );

                    SELECT CAST(
                        SCOPE_IDENTITY() AS INT);
                    ",
                    con,
                    trans);

            cmd.Parameters.AddWithValue(
                "@FileNo",
                fileNo);

            cmd.Parameters.AddWithValue(
                "@Title",
                title);

            cmd.Parameters.AddWithValue(
                "@Message",
                message);

            cmd.Parameters.AddWithValue(
                "@DateSent",
                DateTime.Today);

            cmd.Parameters.AddWithValue(
                "@NotificationType",
                notificationType);

            return Convert.ToInt32(
                cmd.ExecuteScalar());
        }

        public static int CreateNotificationRecord(
    string connectionString,
    int fileNo,
    string title,
    string message,
    string notificationType)
        {
            using (SqlConnection con =
                   new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                INSERT INTO Notifications
                (
                    FileNo,
                    Title,
                    Message,
                    DateSent,
                    IsRead,
                    NotificationType,
                    EmailSent
                )
                VALUES
                (
                    @FileNo,
                    @Title,
                    @Message,
                    @DateSent,
                    0,
                    @NotificationType,
                    0
                );

                SELECT CAST(
                    SCOPE_IDENTITY() AS INT);
                ",
                        con);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                cmd.Parameters.AddWithValue(
                    "@Title",
                    title);

                cmd.Parameters.AddWithValue(
                    "@Message",
                    message);

                cmd.Parameters.AddWithValue(
                    "@DateSent",
                    DateTime.Today);

                cmd.Parameters.AddWithValue(
                    "@NotificationType",
                    notificationType);

                return Convert.ToInt32(
                    cmd.ExecuteScalar());
            }
        }
     

        public static bool SendNotificationEmail(
            string connectionString,
            int notificationID,
            string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return false;
                }


                string title;
                string message;
                bool emailSent;


                using (SqlConnection con =
                       new SqlConnection(connectionString))
                {
                    con.Open();


                    SqlCommand getCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                Title,
                                Message,
                                EmailSent
                            FROM Notifications
                            WHERE NotificationID =
                                  @NotificationID
                            ",
                            con);

                    getCmd.Parameters.AddWithValue(
                        "@NotificationID",
                        notificationID);


                    using (SqlDataReader reader =
                           getCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return false;
                        }


                        title =
                            reader["Title"].ToString();


                        message =
                            reader["Message"].ToString();


                        emailSent =
                            Convert.ToBoolean(
                                reader["EmailSent"]);
                    }

                    if (emailSent)
                    {
                        return true;
                    }



                    SendEmail(
                        email,
                        title,
                        message);



                    SqlCommand updateCmd =
                        new SqlCommand(
                            @"
                            UPDATE Notifications
                            SET EmailSent = 1
                            WHERE NotificationID =
                                  @NotificationID
                            ",
                            con);

                    updateCmd.Parameters.AddWithValue(
                        "@NotificationID",
                        notificationID);

                    updateCmd.ExecuteNonQuery();


                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "فشل إرسال البريد: " +
                    ex.Message,
                    ex);
            }
        }



        private static void SendEmail(
            string toEmail,
            string subject,
            string body)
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


            using (MailMessage mail =
                   new MailMessage())
            {
                mail.From =
                    new MailAddress(
                        senderEmail);


                mail.To.Add(
                    toEmail);


                mail.Subject =
                    subject;


                mail.Body =
                    body;


                mail.IsBodyHtml =
                    true;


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
    }
}