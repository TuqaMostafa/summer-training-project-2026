using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern
{
    public partial class MyProject : System.Web.UI.Page
    {
        private string cs =
            ConfigurationManager
                .ConnectionStrings["tuqa13724"]
                .ConnectionString;



        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (Session["FileNo"] == null)
            {
                Response.Redirect("~/trainingWeb/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                HandleJoiningTeam();

                LoadProject();
            }
        }



        private bool TryGetCurrentFileNo(
            out int fileNo)
        {
            fileNo = 0;

            if (Session["FileNo"] == null)
            {
                return false;
            }

            if (!int.TryParse(
                Session["FileNo"].ToString(),
                out fileNo))
            {
                return false;
            }

            return fileNo > 0;
        }

        private int GetCurrentProject()
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                return 1;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            TrainStartDate,
                            TrainDuration
                        FROM Intern
                        WHERE FileNo = @FileNo
                        ",
                        con);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                using (SqlDataReader reader =
                       cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return 1;
                    }

                    if (reader["TrainStartDate"] ==
                        DBNull.Value ||
                        reader["TrainDuration"] ==
                        DBNull.Value)
                    {
                        return 1;
                    }

                    DateTime startDate;

                    if (!DateTime.TryParse(
                        reader["TrainStartDate"].ToString(),
                        out startDate))
                    {
                        return 1;
                    }

                    int duration;

                    if (!int.TryParse(
                        reader["TrainDuration"].ToString(),
                        out duration))
                    {
                        return 1;
                    }

                    startDate =
                        startDate.Date;

                    int currentProject = 1;

                   
                    if (duration == 3)
                    {
                        if (DateTime.Today >=
                            startDate.AddMonths(2))
                        {
                            currentProject = 2;
                        }
                    }

                   
                    else if (duration == 6)
                    {
                        if (DateTime.Today >=
                            startDate.AddMonths(4))
                        {
                            currentProject = 3;
                        }
                        else if (DateTime.Today >=
                                 startDate.AddMonths(2))
                        {
                            currentProject = 2;
                        }
                    }

                    return currentProject;
                }
            }
        }



        private int GetProjectOwnerFileNo()
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                return 0;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            ISNULL(
                                (
                                    SELECT LeaderFileNo
                                    FROM Teams
                                    WHERE TeamID = I.TeamID
                                      AND IsArchived = 0
                                ),
                                I.FileNo
                            )
                        FROM Intern I
                        WHERE I.FileNo = @FileNo
                        ",
                        con);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                object result =
                    cmd.ExecuteScalar();

                if (result == null ||
                    result == DBNull.Value)
                {
                    return fileNo;
                }

                return Convert.ToInt32(result);
            }
        }


        private string GetUserProjectRole(
            out int? teamID,
            out string teamName,
            out int? leaderFileNo)
        {
            teamID = null;
            teamName = "";
            leaderFileNo = null;

            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                return "unknown";
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            I.TeamID,
                            T.TeamName,
                            T.LeaderFileNo

                        FROM Intern I

                        LEFT JOIN Teams T
                            ON I.TeamID = T.TeamID
                           AND T.IsArchived = 0

                        WHERE I.FileNo = @FileNo
                        ",
                        con);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                using (SqlDataReader reader =
                       cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return "unknown";
                    }

                    if (reader["TeamID"] ==
                        DBNull.Value)
                    {
                        return "solo";
                    }

                    teamID =
                        Convert.ToInt32(
                            reader["TeamID"]);

                    if (reader["TeamName"] !=
                        DBNull.Value)
                    {
                        teamName =
                            reader["TeamName"]
                                .ToString();
                    }

                    if (reader["LeaderFileNo"] !=
                        DBNull.Value)
                    {
                        leaderFileNo =
                            Convert.ToInt32(
                                reader["LeaderFileNo"]);
                    }

                    if (leaderFileNo.HasValue &&
                        leaderFileNo.Value == fileNo)
                    {
                        return "leader";
                    }

                    return "member";
                }
            }
        }


        private bool IsCurrentUserTeamLeader()
        {
            int? teamID;
            string teamName;
            int? leaderFileNo;

            string role =
                GetUserProjectRole(
                    out teamID,
                    out teamName,
                    out leaderFileNo);

            return
                role == "solo" ||
                role == "leader";
        }

        private void HandleJoiningTeam()
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                return;
            }

            int currentProject =
                GetCurrentProject();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT TeamID
                        FROM Intern
                        WHERE FileNo = @FileNo
                        ",
                        con);

                teamCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                object teamResult =
                    teamCmd.ExecuteScalar();

                if (teamResult == null ||
                    teamResult == DBNull.Value)
                {
                    return;
                }

                int teamID =
                    Convert.ToInt32(teamResult);

                SqlCommand leaderCmd =
                    new SqlCommand(
                        @"
                        SELECT LeaderFileNo
                        FROM Teams
                        WHERE TeamID = @TeamID
                          AND IsArchived = 0
                        ",
                        con);

                leaderCmd.Parameters.AddWithValue(
                    "@TeamID",
                    teamID);

                object leaderResult =
                    leaderCmd.ExecuteScalar();

                if (leaderResult == null ||
                    leaderResult == DBNull.Value)
                {
                    return;
                }

                int leaderFileNo =
                    Convert.ToInt32(
                        leaderResult);

                if (leaderFileNo == fileNo)
                {
                    return;
                }


                SqlCommand oldProjectCmd =
                    new SqlCommand(
                        @"
                        SELECT SubmissionFile
                        FROM Projects
                        WHERE FileNo = @FileNo
                          AND ProjectNumber = @ProjectNumber
                          AND IsArchived = 0
                        ",
                        con);

                oldProjectCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                oldProjectCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                object oldFileResult =
                    oldProjectCmd.ExecuteScalar();

                string oldFileName = null;

                if (oldFileResult != null &&
                    oldFileResult != DBNull.Value)
                {
                    oldFileName =
                        oldFileResult.ToString();
                }


                SqlCommand deleteCmd =
                    new SqlCommand(
                        @"
                        DELETE FROM Projects
                        WHERE FileNo = @FileNo
                          AND ProjectNumber =
                              @ProjectNumber
                          AND IsArchived = 0
                        ",
                        con);

                deleteCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                deleteCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                deleteCmd.ExecuteNonQuery();

                if (!string.IsNullOrWhiteSpace(
                    oldFileName))
                {
                    string oldPath =
                        Server.MapPath(
                            "~/ProjectFiles/" +
                            oldFileName);

                    if (File.Exists(oldPath))
                    {
                        File.Delete(oldPath);
                    }
                }
            }
        }

        private void LoadProject()
        {
            int ownerFileNo =
                GetProjectOwnerFileNo();

            int currentProject =
                GetCurrentProject();

            if (ownerFileNo <= 0)
            {
                LabProjectMessage.Text =
                    "تعذر تحديد صاحب المشروع.";

                return;
            }

            int? teamID;
            string teamName;
            int? leaderFileNo;

            string userRole =
                GetUserProjectRole(
                    out teamID,
                    out teamName,
                    out leaderFileNo);

            bool canEdit =
                userRole == "solo" ||
                userRole == "leader";


            if (userRole == "solo")
            {
                LabUserProjectRole.Text =
                    "👤 أنت تعمل على المشروع بشكل فردي.";

                LabProjectStatus.Text =
                    "يمكنك إضافة بيانات المشروع ورفع ملفه.";
            }
            else if (userRole == "leader")
            {
                LabUserProjectRole.Text =
                    "👑 أنت قائد الفريق: " +
                    Server.HtmlEncode(teamName);

                LabProjectStatus.Text =
                    "يمكنك إدارة بيانات مشروع الفريق ورفع الملف.";
            }
            else if (userRole == "member")
            {
                LabUserProjectRole.Text =
                    "👥 أنت عضو في الفريق: " +
                    Server.HtmlEncode(teamName);

                LabProjectStatus.Text =
                    "المشروع يُدار من قائد الفريق. " +
                    "لا يمكنك تعديل بيانات المشروع أو رفع الملف.";
            }
            else
            {
                LabUserProjectRole.Text =
                    "تعذر تحديد حالة الفريق.";

                LabProjectStatus.Text =
                    "تعذر تحديد صلاحية المشروع.";
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            ProjectTitle,
                            ProjectDescription,
                            SubmissionFile,
                            Grade,
                            FullGrade,
                            Notes,
                            Status,
                            UploadDate

                        FROM Projects

                        WHERE FileNo = @FileNo
                          AND ProjectNumber = @ProjectNumber
                          AND IsArchived = 0
                        ",
                        con);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    ownerFileNo);

                cmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                using (SqlDataReader reader =
                       cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TextProjectName.Text =
                            reader["ProjectTitle"] ==
                            DBNull.Value
                                ? ""
                                : reader["ProjectTitle"]
                                    .ToString();

                        TextProjectDescription.Text =
                            reader["ProjectDescription"] ==
                            DBNull.Value
                                ? ""
                                : reader["ProjectDescription"]
                                    .ToString();

                        TextGrade.Text =
                            reader["Grade"] ==
                            DBNull.Value
                                ? ""
                                : reader["Grade"]
                                    .ToString();

                        TextProjectNotes.Text =
                            reader["Notes"] ==
                            DBNull.Value
                                ? ""
                                : reader["Notes"]
                                    .ToString();

                        TextProjectName.ReadOnly =
                            !canEdit;

                        TextProjectDescription.ReadOnly =
                            !canEdit;

                        ButUpdateProject.Enabled =
                            canEdit;

                        bool hasFile =
                            reader["SubmissionFile"] !=
                            DBNull.Value &&
                            !string.IsNullOrWhiteSpace(
                                reader["SubmissionFile"]
                                    .ToString());

                        if (canEdit)
                        {
                            if (hasFile)
                            {
                                FileUpPrpject.Enabled =
                                    false;

                                ButUploadProject.Enabled =
                                    false;

                                LabUploadFile.Text =
                                    "✅  رُفع ملف المشروع بالفعل. " +
                                    "لا يمكن رفعه مرة أخرى.";
                            }
                            else
                            {
                                FileUpPrpject.Enabled =
                                    true;

                                ButUploadProject.Enabled =
                                    true;

                                LabUploadFile.Text =
                                    "📁 لم يُرفع المشروع بعد.";
                            }
                        }
                        else
                        {
                            FileUpPrpject.Enabled =
                                false;

                            ButUploadProject.Enabled =
                                false;

                            if (hasFile)
                            {
                                LabUploadFile.Text =
                                    "✅ رفع قائد الفريق المشروع.";
                            }
                            else
                            {
                                LabUploadFile.Text =
                                    "⏳ بانتظار قائد الفريق لرفع المشروع.";
                            }
                        }

                        SetGradeStatus(
                            reader["Status"],
                            reader["Grade"]);
                    }
                    else
                    {
                        TextProjectName.Text = "";
                        TextProjectDescription.Text = "";
                        TextGrade.Text = "";
                        TextProjectNotes.Text = "";

                        TextProjectName.ReadOnly =
                            !canEdit;

                        TextProjectDescription.ReadOnly =
                            !canEdit;

                        ButUpdateProject.Enabled =
                            canEdit;

                        if (canEdit)
                        {
                            FileUpPrpject.Enabled =
                                true;

                            ButUploadProject.Enabled =
                                true;

                            LabUploadFile.Text =
                                "📁 يمكنك إضافة مشروعك ورفع الملف.";
                        }
                        else
                        {
                            FileUpPrpject.Enabled =
                                false;

                            ButUploadProject.Enabled =
                                false;

                            LabUploadFile.Text =
                                "⏳ بانتظار قائد الفريق لإضافة المشروع.";
                        }

                        LabGradeStatus.Text =
                            "لم يُضف المشروع بعد.";
                    }
                }
            }
        }


        private void SetGradeStatus(
            object statusValue,
            object gradeValue)
        {
            int status = 2;

            if (statusValue != null &&
                statusValue != DBNull.Value)
            {
                int.TryParse(
                    statusValue.ToString(),
                    out status);
            }

            if (status == 1 &&
                gradeValue != null &&
                gradeValue != DBNull.Value)
            {
                LabGradeStatus.Text =
                    "✅ قُيِّم المشروع.";
            }
            else if (status == 0)
            {
                LabGradeStatus.Text =
                    "⏳  رُفع المشروع وهو بانتظار التقييم.";
            }
            else
            {
                LabGradeStatus.Text =
                    "لم يُرفع المشروع بعد.";
            }
        }

        private bool IsValidProjectName(
            string projectName)
        {
            if (string.IsNullOrWhiteSpace(
                projectName))
            {
                return false;
            }

            if (projectName.Length > 150)
            {
                return false;
            }

            return Regex.IsMatch(
                projectName,
                @"^[A-Za-z\u0600-\u06FF0-9\s\-_]+$");
        }


        private bool IsValidProjectDescription(
            string description)
        {
            if (string.IsNullOrWhiteSpace(
                description))
            {
                return false;
            }

            if (description.Length > 2000)
            {
                return false;
            }

            return true;
        }

        protected void ButUploadProject_Click(
            object sender,
            EventArgs e)
        {
            LabProjectMessage.Text = "";

            if (!IsCurrentUserTeamLeader())
            {
                LabUploadFile.Text =
                    "⛔ رفع المشروع متاح للمتدرب المنفرد أو لقائد الفريق فقط.";

                return;
            }

            if (!FileUpPrpject.HasFile)
            {
                LabUploadFile.Text =
                    "اختر ملف المشروع أولًا.";

                return;
            }

            string projectName =
                TextProjectName.Text.Trim();

            string projectDescription =
                TextProjectDescription.Text.Trim();

            if (!IsValidProjectName(
                projectName))
            {
                LabProjectMessage.Text =
                    "اسم المشروع غير صحيح. استخدم حروفًا وأرقامًا ومسافات فقط، وبحد أقصى 150 حرفًا.";

                return;
            }

            if (!IsValidProjectDescription(
                projectDescription))
            {
                LabProjectMessage.Text =
                    "وصف المشروع مطلوب وبحد أقصى 2000 حرف.";

                return;
            }

            int ownerFileNo =
                GetProjectOwnerFileNo();

            int currentProject =
                GetCurrentProject();

            if (ownerFileNo <= 0)
            {
                LabUploadFile.Text =
                    "تعذر تحديد صاحب المشروع.";

                return;
            }


            using (SqlConnection checkCon =
                   new SqlConnection(cs))
            {
                checkCon.Open();

                SqlCommand checkCmd =
                    new SqlCommand(
                        @"
                        SELECT SubmissionFile
                        FROM Projects
                        WHERE FileNo = @FileNo
                          AND ProjectNumber = @ProjectNumber
                          AND IsArchived = 0
                        ",
                        checkCon);

                checkCmd.Parameters.AddWithValue(
                    "@FileNo",
                    ownerFileNo);

                checkCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                object existingFile =
                    checkCmd.ExecuteScalar();

                if (existingFile != null &&
                    existingFile != DBNull.Value &&
                    !string.IsNullOrWhiteSpace(
                        existingFile.ToString()))
                {
                    LabUploadFile.Text =
                        "لا يمكن رفع المشروع أكثر من مرة.";

                    return;
                }
            }

            string extension =
                Path.GetExtension(
                    FileUpPrpject.FileName);

            if (string.IsNullOrWhiteSpace(
                extension) ||
                !extension.Equals(
                    ".zip",
                    StringComparison.OrdinalIgnoreCase))
            {
                LabUploadFile.Text =
                    "يجب رفع ملف بصيغة ZIP فقط.";

                return;
            }


            const int maxSize =
                20 * 1024 * 1024;

            if (FileUpPrpject.PostedFile ==
                null ||
                FileUpPrpject.PostedFile.ContentLength <= 0)
            {
                LabUploadFile.Text =
                    "الملف المحدد غير صالح.";

                return;
            }

            if (FileUpPrpject.PostedFile.ContentLength >
                maxSize)
            {
                LabUploadFile.Text =
                    "حجم الملف يجب ألا يتجاوز 20MB.";

                return;
            }


            Stream inputStream =
                FileUpPrpject.PostedFile.InputStream;

            inputStream.Position = 0;

            byte[] header =
                new byte[2];

            int bytesRead =
                inputStream.Read(
                    header,
                    0,
                    2);

            inputStream.Position = 0;

            if (bytesRead < 2 ||
                header[0] != 0x50 ||
                header[1] != 0x4B)
            {
                LabUploadFile.Text =
                    "الملف المحدد ليس ملف ZIP صالحًا.";

                return;
            }


            string fileName =
                ownerFileNo +
                "_Project" +
                currentProject +
                ".zip";

            string folder =
                Server.MapPath(
                    "~/ProjectFiles/");


            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string fullPath =
                Path.Combine(
                    folder,
                    fileName);

            try
            {
                FileUpPrpject.SaveAs(
                    fullPath);

                using (SqlConnection con =
                       new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand projectExistsCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Projects
                            WHERE FileNo = @FileNo
                              AND ProjectNumber = @ProjectNumber
                              AND IsArchived = 0
                            ",
                            con);

                    projectExistsCmd.Parameters.AddWithValue(
                        "@FileNo",
                        ownerFileNo);

                    projectExistsCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    int projectExists =
                        Convert.ToInt32(
                            projectExistsCmd
                                .ExecuteScalar());

                    SqlCommand saveCmd;

                    if (projectExists > 0)
                    {
                        saveCmd =
                            new SqlCommand(
                                @"
                                UPDATE Projects
                                SET
                                    ProjectTitle =
                                        @ProjectTitle,

                                    ProjectDescription =
                                        @ProjectDescription,

                                    SubmissionFile =
                                        @SubmissionFile,

                                    UploadDate =
                                        @UploadDate,

                                    Status = 0,

                                    IsArchived = 0

                                WHERE FileNo = @FileNo

                                  AND ProjectNumber =
                                      @ProjectNumber

                                  AND IsArchived = 0
                                ",
                                con);
                    }
                    else
                    {
                        saveCmd =
                            new SqlCommand(
                                @"
                                INSERT INTO Projects
                                (
                                    FileNo,
                                    ProjectTitle,
                                    ProjectDescription,
                                    SubmissionFile,
                                    ProjectNumber,
                                    FullGrade,
                                    Status,
                                    UploadDate,
                                    IsArchived
                                )
                                VALUES
                                (
                                    @FileNo,
                                    @ProjectTitle,
                                    @ProjectDescription,
                                    @SubmissionFile,
                                    @ProjectNumber,
                                    100,
                                    0,
                                    @UploadDate,
                                    0
                                )
                                ",
                                con);
                    }

                    saveCmd.Parameters.AddWithValue(
                        "@FileNo",
                        ownerFileNo);

                    saveCmd.Parameters.AddWithValue(
                        "@ProjectTitle",
                        projectName);

                    saveCmd.Parameters.AddWithValue(
                        "@ProjectDescription",
                        projectDescription);

                    saveCmd.Parameters.AddWithValue(
                        "@SubmissionFile",
                        fileName);

                    saveCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    saveCmd.Parameters.AddWithValue(
                        "@UploadDate",
                        DateTime.Now);

                    int affected =
                        saveCmd.ExecuteNonQuery();

                    if (affected != 1)
                    {
                        throw new Exception(
                            "تعذر حفظ بيانات المشروع.");
                    }
                }
            }
            catch
            {
                try
                {
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }
                catch
                {
                }

                LabUploadFile.Text =
                    "تعذر حفظ المشروع. لم تُسجل عملية الرفع.";

                return;
            }


            SendProjectSubmittedNotifications(
                ownerFileNo,
                projectName);

            LabUploadFile.Text =
                "✅ !رُفع المشروع .";

            LabProjectMessage.ForeColor =
                System.Drawing.Color.Green;

            LabProjectMessage.Text =
                "حُفظ المشروع!.";

            LoadProject();
        }



        private void SendProjectSubmittedNotifications(
            int ownerFileNo,
            string projectTitle)
        {
            string projectLink =
                Request.Url.GetLeftPart(
                    UriPartial.Authority)
                +
                ResolveUrl(
                    "~/trainingWeb/Intern/MyProject.aspx");

            string submissionMessage =
                " رُفع مشروع " +
                "<strong>" +
                System.Web.HttpUtility.HtmlEncode(
                    projectTitle) +
                "</strong>" +
                "  وهو الآن بانتظار تقييم المشرف." +
                "<br /><br />" +
                "<a href=\"" +
                projectLink +
                "\">عرض المشروع</a>";

            int? teamID = null;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            I.TeamID
                        FROM Intern I
                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID
                           AND T.IsArchived = 0
                        WHERE I.FileNo = @FileNo
                        ",
                        con);

                teamCmd.Parameters.AddWithValue(
                    "@FileNo",
                    ownerFileNo);

                object teamResult =
                    teamCmd.ExecuteScalar();

                if (teamResult != null &&
                    teamResult != DBNull.Value)
                {
                    teamID =
                        Convert.ToInt32(
                            teamResult);
                }
            }


            if (!teamID.HasValue)
            {
                string email = "";

                using (SqlConnection con =
                       new SqlConnection(cs))
                {
                    con.Open();

                    SqlCommand emailCmd =
                        new SqlCommand(
                            @"
                            SELECT Email
                            FROM Intern
                            WHERE FileNo = @FileNo
                            ",
                            con);

                    emailCmd.Parameters.AddWithValue(
                        "@FileNo",
                        ownerFileNo);

                    object emailResult =
                        emailCmd.ExecuteScalar();

                    if (emailResult != null &&
                        emailResult != DBNull.Value)
                    {
                        email =
                            emailResult.ToString();
                    }
                }

                int notificationID =
                    NotificationHelper
                        .CreateNotificationRecord(
                            cs,
                            ownerFileNo,
                            "رُفع المشروع",
                            submissionMessage,
                            "ProjectSubmitted");

                if (!string.IsNullOrWhiteSpace(email))
                {
                    NotificationHelper
                        .SendNotificationEmail(
                            cs,
                            notificationID,
                            email);
                }

                return;
            }


            List<Tuple<int, string>> members =
                new List<Tuple<int, string>>();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand membersCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            I.FileNo,
                            I.Email
                        FROM Intern I

                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID
                           AND T.IsArchived = 0

                        WHERE I.TeamID = @TeamID
                        ",
                        con);

                membersCmd.Parameters.AddWithValue(
                    "@TeamID",
                    teamID.Value);

                using (SqlDataReader reader =
                       membersCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int memberFileNo =
                            Convert.ToInt32(
                                reader["FileNo"]);

                        string memberEmail =
                            reader["Email"] ==
                            DBNull.Value
                                ? ""
                                : reader["Email"]
                                    .ToString();

                        members.Add(
                            new Tuple<int, string>(
                                memberFileNo,
                                memberEmail));
                    }
                }
            }

            foreach (Tuple<int, string> member
                     in members)
            {
                int notificationID =
                    NotificationHelper
                        .CreateNotificationRecord(
                            cs,
                            member.Item1,
                            "رُفع المشروع",
                            submissionMessage,
                            "ProjectSubmitted");

                if (!string.IsNullOrWhiteSpace(
                    member.Item2))
                {
                    NotificationHelper
                        .SendNotificationEmail(
                            cs,
                            notificationID,
                            member.Item2);
                }
            }
        }


        protected void ButUpdateProject_Click(
            object sender,
            EventArgs e)
        {
            LabProjectMessage.Text = "";

            if (!IsCurrentUserTeamLeader())
            {
                LabProjectMessage.Text =
                    "⛔ لا تملك صلاحية تعديل المشروع.";

                LoadProject();
                return;
            }

            string projectName =
                TextProjectName.Text.Trim();

            string projectDescription =
                TextProjectDescription.Text.Trim();

            if (!IsValidProjectName(
                projectName))
            {
                LabProjectMessage.Text =
                    "اسم المشروع غير صحيح. استخدم حروفًا وأرقامًا ومسافات فقط، وبحد أقصى 150 حرفًا.";

                return;
            }

            if (!IsValidProjectDescription(
                projectDescription))
            {
                LabProjectMessage.Text =
                    "وصف المشروع مطلوب وبحد أقصى 2000 حرف.";

                return;
            }

            int ownerFileNo =
                GetProjectOwnerFileNo();

            int currentProject =
                GetCurrentProject();

            if (ownerFileNo <= 0)
            {
                LabProjectMessage.Text =
                    "تعذر تحديد صاحب المشروع.";

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand checkCmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Projects
                        WHERE FileNo = @FileNo
                          AND ProjectNumber = @ProjectNumber
                          AND IsArchived = 0
                        ",
                        con);

                checkCmd.Parameters.AddWithValue(
                    "@FileNo",
                    ownerFileNo);

                checkCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                int exists =
                    Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    SqlCommand updateCmd =
                        new SqlCommand(
                            @"
                            UPDATE Projects
                            SET
                                ProjectTitle =
                                    @ProjectTitle,

                                ProjectDescription =
                                    @ProjectDescription

                            WHERE FileNo = @FileNo

                              AND ProjectNumber =
                                  @ProjectNumber

                              AND IsArchived = 0
                            ",
                            con);

                    updateCmd.Parameters.AddWithValue(
                        "@ProjectTitle",
                        projectName);

                    updateCmd.Parameters.AddWithValue(
                        "@ProjectDescription",
                        projectDescription);

                    updateCmd.Parameters.AddWithValue(
                        "@FileNo",
                        ownerFileNo);

                    updateCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    int affected =
                        updateCmd.ExecuteNonQuery();

                    if (affected != 1)
                    {
                        LabProjectMessage.Text =
                            "لم تُحدَّث بيانات المشروع.";

                        return;
                    }
                }
                else
                {
                    SqlCommand insertCmd =
                        new SqlCommand(
                            @"
                            INSERT INTO Projects
                            (
                                FileNo,
                                ProjectTitle,
                                ProjectDescription,
                                ProjectNumber,
                                FullGrade,
                                Status,
                                IsArchived
                            )
                            VALUES
                            (
                                @FileNo,
                                @ProjectTitle,
                                @ProjectDescription,
                                @ProjectNumber,
                                100,
                                2,
                                0
                            )
                            ",
                            con);

                    insertCmd.Parameters.AddWithValue(
                        "@FileNo",
                        ownerFileNo);

                    insertCmd.Parameters.AddWithValue(
                        "@ProjectTitle",
                        projectName);

                    insertCmd.Parameters.AddWithValue(
                        "@ProjectDescription",
                        projectDescription);

                    insertCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    insertCmd.ExecuteNonQuery();
                }
            }

            LabProjectMessage.ForeColor =
                System.Drawing.Color.Green;

            LabProjectMessage.Text =
                "حُفظت بيانات المشروع!.";

            LoadProject();
        }
    }
}