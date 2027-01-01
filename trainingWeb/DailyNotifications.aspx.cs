using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb
{
    public partial class DailyNotifications : System.Web.UI.Page
    {
        private string cs =
            ConfigurationManager.ConnectionStrings["tuqa13724"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RunDailyTasks();
            }
        }

        private void RunDailyTasks()
        {
            int halfwaySent = 0;
            int oneWeekSent = 0;
            int finishedSent = 0;
          
            int retryCount = 0;

            try
            {
                

                DataTable interns =
                    new DataTable();

                using (SqlConnection con =
                       new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand cmd =
                        new SqlCommand(
                            @"
                            SELECT
                                FileNo,
                                Email,
                                TrainStartDate,
                                TrainEndDate
                            FROM Intern
                            WHERE Status = 1
                            ",
                            con);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd);

                    adapter.Fill(interns);
                }


                // =================================================
                // إعادة محاولة رسائل البريد الفاشلة
                // =================================================

                retryCount =
                    RetryFailedEmails();


               

                foreach (DataRow row
                         in interns.Rows)
                {
                    int fileNo =
                        Convert.ToInt32(
                            row["FileNo"]);


                    string email =
                        row["Email"] == DBNull.Value
                            ? ""
                            : row["Email"].ToString();


                    if (row["TrainStartDate"] ==
                        DBNull.Value ||
                        row["TrainEndDate"] ==
                        DBNull.Value)
                    {
                        continue;
                    }


                    DateTime startDate =
                        Convert.ToDateTime(
                            row["TrainStartDate"]).Date;


                    DateTime endDate =
                        Convert.ToDateTime(
                            row["TrainEndDate"]).Date;


                    DateTime today =
                        DateTime.Today;


               

                    int totalDays =
                        (endDate - startDate).Days;


                    DateTime halfwayDate =
                        startDate.AddDays(
                            totalDays / 2);



                    DateTime oneWeekBefore =
                        endDate.AddDays(-7);



                    if (today == halfwayDate)
                    {
                        bool sent =
                            SendOrCreateNotification(
                                fileNo,
                                email,
                                "تنبيه منتصف التدريب",
                                "لقد وصلت إلى نصف مدة التدريب." +
                                "<br /><br />" +
                                "نرجو المسارعة في إنجاز مشروعك ورفعه، " +
                                "وفي حال الحاجة للمساعدة يرجى التواصل مع المشرف.",
                                "TrainingHalfway");

                        if (sent)
                        {
                            halfwaySent++;
                        }
                    }


                   

                    if (today == oneWeekBefore)
                    {
                        bool sent =
                            SendOrCreateNotification(
                                fileNo,
                                email,
                                "تبقى أسبوع على انتهاء التدريب",
                                "تبقى أسبوع واحد على انتهاء تدريبك." +
                                "<br /><br />" +
                                "نرجو المسارعة في إنجاز مشروعك ورفعه، " +
                                "وفي حال الحاجة للمساعدة يرجى التواصل مع المشرف.",
                                "TrainingOneWeekLeft");

                        if (sent)
                        {
                            oneWeekSent++;
                        }
                    }



                    if (today == endDate)
                    {
                        bool sent =
                            SendOrCreateNotification(
                                fileNo,
                                email,
                                "انتهى تدريبك",
                                "انتهت مدة تدريبك بنجاح." +
                                "<br /><br />" +
                                "نتمنى لك التوفيق والنجاح.",
                                "TrainingFinished");

                        if (sent)
                        {
                            finishedSent++;
                        }


                        
                        using (SqlConnection con =
                               new SqlConnection(cs))
                        {
                            con.Open();

                            SqlCommand finishCmd =
                                new SqlCommand(
                                    @"
                                    UPDATE Intern
                                    SET Status = 0
                                    WHERE FileNo = @FileNo
                                      AND Status = 1
                                    ",
                                    con);

                            finishCmd.Parameters.AddWithValue(
                                "@FileNo",
                                fileNo);

                            finishCmd.ExecuteNonQuery();
                        }
                    }
                }



                LabResult.Text =
                    "تم تنفيذ المهمة اليومية بنجاح." +
                    "<br />" +
                    "تنبيهات نصف المدة: " +
                    halfwaySent +
                    "<br />" +
                    "تنبيهات الأسبوع الأخير: " +
                    oneWeekSent +
                    "<br />" +
                    "تنبيهات انتهاء التدريب: " +
                    finishedSent +
                    "<br />" +
                    "إعادة محاولات البريد: " +
                    retryCount;
                    
            }
            catch (Exception ex)
            {
                LabResult.Text =
                    "حدث خطأ أثناء تنفيذ المهمة اليومية:" +
                    "<br />" +
                    ex.Message;
            }
        }



        private bool SendOrCreateNotification(
            int fileNo,
            string email,
            string title,
            string message,
            string notificationType)
        {
            int notificationID = 0;
            bool emailSent = false;


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand existingCmd =
                    new SqlCommand(
                        @"
                        SELECT TOP 1
                            NotificationID,
                            EmailSent
                        FROM Notifications
                        WHERE FileNo = @FileNo
                          AND NotificationType =
                              @NotificationType
                        ORDER BY NotificationID DESC
                        ",
                        con);


                existingCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                existingCmd.Parameters.AddWithValue(
                    "@NotificationType",
                    notificationType);


                using (SqlDataReader reader =
                       existingCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        notificationID =
                            Convert.ToInt32(
                                reader["NotificationID"]);


                        emailSent =
                            Convert.ToBoolean(
                                reader["EmailSent"]);
                    }
                }


                if (notificationID > 0 &&
                    emailSent)
                {
                    return false;
                }


                if (notificationID > 0 &&
                    !emailSent)
                {
                    return NotificationHelper
                        .SendNotificationEmail(
                            cs,
                            notificationID,
                            email);
                }


                // =================================================
                // لا يوجد إشعار
                // =================================================

                notificationID =
                    NotificationHelper
                    .CreateNotificationRecord(
                        cs,
                        fileNo,
                        title,
                        message,
                        notificationType);


                // =================================================
                // إرسال البريد
                // =================================================

                return NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        email);
            }
        }



        private int RetryFailedEmails()
        {
            int count = 0;


            DataTable failedEmails =
                new DataTable();


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            N.NotificationID,
                            I.Email

                        FROM Notifications N

                        INNER JOIN Intern I
                            ON N.FileNo = I.FileNo

                        WHERE N.EmailSent = 0
                          AND I.Email IS NOT NULL
                          AND I.Email <> ''
                        ",
                        con);


                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);


                adapter.Fill(
                    failedEmails);
            }


            foreach (DataRow row
                     in failedEmails.Rows)
            {
                int notificationID =
                    Convert.ToInt32(
                        row["NotificationID"]);


                string email =
                    row["Email"].ToString();


                bool sent =
                    NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        email);


                if (sent)
                {
                    count++;
                }
            }


            return count;
        }
    }
}