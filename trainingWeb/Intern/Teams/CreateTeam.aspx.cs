using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern.Teams
{
    public partial class CreateTeam : System.Web.UI.Page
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
                Response.Redirect("~/login.aspx");
                return;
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

        private bool IsValidTeamName(
            string teamName)
        {
            if (string.IsNullOrWhiteSpace(
                teamName))
            {
                return false;
            }


            if (teamName.Length > 100)
            {
                return false;
            }


            return Regex.IsMatch(
                teamName,
                @"^[A-Za-z\u0600-\u06FF0-9\s\-_]+$");
        }



        protected void ButCreateTeam_Click(
            object sender,
            EventArgs e)
        {
            LabTeamMessage.Text = "";
            LabTeamMessage.ForeColor =
                System.Drawing.Color.Red;


            Page.Validate("CreateTeam");


            if (!Page.IsValid)
            {
                return;
            }


            int leaderFileNo;


            if (!TryGetCurrentFileNo(
                out leaderFileNo))
            {
                Session.Clear();

                Response.Redirect(
                    "~/login.aspx");

                return;
            }

            string teamName =
                TextTeamName.Text.Trim();


            if (!IsValidTeamName(
                teamName))
            {
                LabTeamMessage.Text =
                    "اسم الفريق غير صحيح. استخدم الحروف والأرقام والمسافات و - و _ فقط، وبحد أقصى 100 حرف.";

                return;
            }

            string[] memberValues =
            {
                TextMember1.Text,
                TextMember2.Text,
                TextMember3.Text,
                TextMember4.Text
            };


            List<int> memberFileNumbers =
                new List<int>();


            foreach (string rawValue
                     in memberValues)
            {
                string value =
                    rawValue == null
                        ? ""
                        : rawValue.Trim();


                if (string.IsNullOrWhiteSpace(
                    value))
                {
                    continue;
                }


                int memberFileNo;


                if (!int.TryParse(
                    value,
                    out memberFileNo) ||
                    memberFileNo <= 0)
                {
                    LabTeamMessage.Text =
                        "جميع أرقام الملفات يجب أن تكون أرقامًا صحيحة موجبة.";

                    return;
                }


                if (memberFileNo ==
                    leaderFileNo)
                {
                    LabTeamMessage.Text =
                        "لا يمكنك إرسال دعوة لنفسك.";

                    return;
                }


                if (memberFileNumbers.Contains(
                    memberFileNo))
                {
                    LabTeamMessage.Text =
                        "لا يمكنك إدخال رقم ملف العضو نفسه أكثر من مرة.";

                    return;
                }


                memberFileNumbers.Add(
                    memberFileNo);
            }


            if (memberFileNumbers.Count == 0)
            {
                LabTeamMessage.Text =
                    "يجب إدخال عضو واحد على الأقل.";

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlTransaction trans =
                    con.BeginTransaction();


                try
                {

                    DateTime leaderStartDate;
                    int leaderDuration;
                    int leaderBatchID;
                    int leaderStatus;


                    SqlCommand leaderCheck =
                        new SqlCommand(
                            @"
                            SELECT
                                TrainStartDate,
                                TrainDuration,
                                BatchID,
                                Status
                            FROM Intern
                            WHERE FileNo = @FileNo
                            ",
                            con,
                            trans);


                    leaderCheck.Parameters.AddWithValue(
                        "@FileNo",
                        leaderFileNo);


                    using (SqlDataReader reader =
                           leaderCheck.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "لم يتم العثور على بياناتك.");
                        }


                        if (reader["TrainStartDate"] ==
                            DBNull.Value ||
                            !DateTime.TryParse(
                                reader["TrainStartDate"].ToString(),
                                out leaderStartDate))
                        {
                            throw new Exception(
                                "تاريخ بداية تدريبك غير صحيح.");
                        }


                        if (reader["TrainDuration"] ==
                            DBNull.Value ||
                            !int.TryParse(
                                reader["TrainDuration"].ToString(),
                                out leaderDuration))
                        {
                            throw new Exception(
                                "مدة تدريبك غير صحيحة.");
                        }


                        if (reader["BatchID"] ==
                            DBNull.Value ||
                            !int.TryParse(
                                reader["BatchID"].ToString(),
                                out leaderBatchID) ||
                            leaderBatchID <= 0)
                        {
                            throw new Exception(
                                "دفعة تدريبك غير صحيحة.");
                        }


                        if (reader["Status"] ==
                            DBNull.Value ||
                            !int.TryParse(
                                reader["Status"].ToString(),
                                out leaderStatus))
                        {
                            throw new Exception(
                                "حالة تدريبك غير صحيحة.");
                        }
                    }


                    if (leaderStatus != 1)
                    {
                        throw new Exception(
                            "لا يمكنك إنشاء فريق لأن تدريبك ليست نشطًا.");
                    }


                    SqlCommand batchCheck =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Batches
                            WHERE BatchID = @BatchID
                              AND IsArchived = 0
                            ",
                            con,
                            trans);


                    batchCheck.Parameters.AddWithValue(
                        "@BatchID",
                        leaderBatchID);


                    int validBatch =
                        Convert.ToInt32(
                            batchCheck.ExecuteScalar());


                    if (validBatch == 0)
                    {
                        throw new Exception(
                            "دفعة تدريبك غير موجودة أو مؤرشفة.");
                    }



                    SqlCommand leaderTeamCmd =
                        new SqlCommand(
                            @"
                            SELECT TeamID
                            FROM Intern
                            WHERE FileNo = @FileNo
                            ",
                            con,
                            trans);


                    leaderTeamCmd.Parameters.AddWithValue(
                        "@FileNo",
                        leaderFileNo);


                    object leaderTeamResult =
                        leaderTeamCmd.ExecuteScalar();


                    if (leaderTeamResult != null &&
                        leaderTeamResult != DBNull.Value)
                    {
                        throw new Exception(
                            "أنت منضم إلى فريق.");
                    }


                    SqlCommand existingLeader =
    new SqlCommand(
        @"
        SELECT COUNT(*)
        FROM Teams
        WHERE LeaderFileNo = @FileNo
          AND IsArchived = 0
        ",
        con,
        trans);


                    existingLeader.Parameters.AddWithValue(
                        "@FileNo",
                        leaderFileNo);


                    int leaderExists =
                        Convert.ToInt32(
                            existingLeader.ExecuteScalar());


                    if (leaderExists > 0)
                    {
                        throw new Exception(
                            "أنت قائد لفريق.");
                    }



                    SqlCommand duplicateTeamNameCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Teams
                            WHERE TeamName = @TeamName
                            ",
                            con,
                            trans);


                    duplicateTeamNameCmd.Parameters.AddWithValue(
                        "@TeamName",
                        teamName);


                    int duplicateTeamName =
                        Convert.ToInt32(
                            duplicateTeamNameCmd
                                .ExecuteScalar());


                    if (duplicateTeamName > 0)
                    {
                        throw new Exception(
                            "اسم الفريق مستخدم . اختر اسمًا آخر.");
                    }



                    foreach (int memberFileNo
                             in memberFileNumbers)
                    {
                        DateTime memberStartDate;
                        int memberDuration;
                        int memberBatchID;
                        int memberStatus;


                        SqlCommand memberCheck =
                            new SqlCommand(
                                @"
                                SELECT
                                    TrainStartDate,
                                    TrainDuration,
                                    BatchID,
                                    Status,
                                    TeamID
                                FROM Intern
                                WHERE FileNo = @FileNo
                                ",
                                con,
                                trans);


                        memberCheck.Parameters.AddWithValue(
                            "@FileNo",
                            memberFileNo);


                        using (SqlDataReader memberReader =
                               memberCheck.ExecuteReader())
                        {
                            if (!memberReader.Read())
                            {
                                throw new Exception(
                                    "رقم الملف " +
                                    memberFileNo +
                                    " غير موجود.");
                            }


                            if (memberReader["TrainStartDate"] ==
                                DBNull.Value ||
                                !DateTime.TryParse(
                                    memberReader["TrainStartDate"]
                                        .ToString(),
                                    out memberStartDate))
                            {
                                throw new Exception(
                                    "تاريخ بداية تدريب المتدرب صاحب رقم الملف " +
                                    memberFileNo +
                                    " غير صحيح.");
                            }


                            if (memberReader["TrainDuration"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    memberReader["TrainDuration"]
                                        .ToString(),
                                    out memberDuration))
                            {
                                throw new Exception(
                                    "مدة تدريب المتدرب صاحب رقم الملف " +
                                    memberFileNo +
                                    " غير صحيحة.");
                            }


                            if (memberReader["BatchID"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    memberReader["BatchID"]
                                        .ToString(),
                                    out memberBatchID) ||
                                memberBatchID <= 0)
                            {
                                throw new Exception(
                                    "دفعة المتدرب صاحب رقم الملف " +
                                    memberFileNo +
                                    " غير صحيحة.");
                            }


                            if (memberReader["Status"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    memberReader["Status"]
                                        .ToString(),
                                    out memberStatus))
                            {
                                throw new Exception(
                                    "حالة تدريب المتدرب صاحب رقم الملف " +
                                    memberFileNo +
                                    " غير صحيحة.");
                            }



                            if (memberReader["TeamID"] !=
                                DBNull.Value)
                            {
                                throw new Exception(
                                    "المتدرب صاحب رقم الملف " +
                                    memberFileNo +
                                    " منضم إلى فريق بالفعل.");
                            }
                        }


                        if (memberStatus != 1)
                        {
                            throw new Exception(
                                "المتدرب صاحب رقم الملف " +
                                memberFileNo +
                                " غير نشط ولا يمكن دعوته.");
                        }



                        if (memberBatchID !=
                            leaderBatchID)
                        {
                            throw new Exception(
                                "المتدرب صاحب رقم الملف " +
                                memberFileNo +
                                " ليس من نفس الدفعة.");
                        }


                        if (memberDuration !=
                            leaderDuration)
                        {
                            throw new Exception(
                                "مدة تدريب المتدرب صاحب رقم الملف " +
                                memberFileNo +
                                " مختلفة عن مدة تدريبك.");
                        }



                        SqlCommand pendingRequest =
                            new SqlCommand(
                                @"
                                SELECT COUNT(*)
                                FROM TeamRequests
                                WHERE FileNo = @FileNo
                                  AND Status = 0
                                ",
                                con,
                                trans);


                        pendingRequest.Parameters.AddWithValue(
                            "@FileNo",
                            memberFileNo);


                        int pending =
                            Convert.ToInt32(
                                pendingRequest
                                    .ExecuteScalar());


                        if (pending > 0)
                        {
                            throw new Exception(
                                "المتدرب صاحب رقم الملف " +
                                memberFileNo +
                                " لديه دعوة أو طلب معلق.");
                        }
                    }


                    SqlCommand createTeam =
    new SqlCommand(
        @"
        INSERT INTO Teams
        (
            TeamName,
            LeaderFileNo,
            CreatedDate,
            BatchID,
            IsArchived
        )
        VALUES
        (
            @TeamName,
            @LeaderFileNo,
            @CreatedDate,
            @BatchID,
            0
        );

        SELECT CAST(
            SCOPE_IDENTITY()
            AS INT);
        ",
        con,
        trans);

                    createTeam.Parameters.AddWithValue(
                        "@TeamName",
                        teamName);

                    createTeam.Parameters.AddWithValue(
                        "@LeaderFileNo",
                        leaderFileNo);

                    createTeam.Parameters.AddWithValue(
                        "@CreatedDate",
                        DateTime.Now);

                    createTeam.Parameters.AddWithValue(
                        "@BatchID",
                        leaderBatchID);



                    int teamID =
                        Convert.ToInt32(
                            createTeam.ExecuteScalar());


                    if (teamID <= 0)
                    {
                        throw new Exception(
                            "تعذر إنشاء الفريق.");
                    }


                    AddMember(
                        con,
                        trans,
                        teamID,
                        leaderFileNo);

                    SqlCommand addRequirements =
                        new SqlCommand(
                            @"
                            INSERT INTO TeamRequirement
                            (
                                TeamID,
                                RequirementID,
                                IsCompleted,
                                CompletedDate
                            )
                            SELECT
                                @TeamID,
                                RequirementID,
                                0,
                                NULL
                            FROM Requirements
                            WHERE ProjectNumber <=
                                CASE
                                    WHEN @TrainDuration = 2
                                        THEN 1
                                    WHEN @TrainDuration = 3
                                        THEN 2
                                    WHEN @TrainDuration = 6
                                        THEN 3
                                    ELSE 0
                                END
                            ",
                            con,
                            trans);


                    addRequirements.Parameters.AddWithValue(
                        "@TeamID",
                        teamID);


                    addRequirements.Parameters.AddWithValue(
                        "@TrainDuration",
                        leaderDuration);


                    addRequirements.ExecuteNonQuery();


                    // =================================================
                    // إرسال الدعوات
                    // =================================================

                    List<int> invitationNotificationIDs =
                        new List<int>();


                    foreach (int memberFileNo
                             in memberFileNumbers)
                    {
                        int notificationID =
                            SendInvitation(
                                con,
                                trans,
                                teamID,
                                leaderFileNo,
                                memberFileNo);


                        invitationNotificationIDs.Add(
                            notificationID);
                    }


                    trans.Commit();


                    for (int i = 0;
                         i < invitationNotificationIDs.Count;
                         i++)
                    {
                        int notificationID =
                            invitationNotificationIDs[i];


                        int memberFileNo =
                            memberFileNumbers[i];


                        string memberEmail =
                            GetMemberEmail(
                                memberFileNo);


                        if (!string.IsNullOrWhiteSpace(
                            memberEmail))
                        {
                            NotificationHelper
                                .SendNotificationEmail(
                                    cs,
                                    notificationID,
                                    memberEmail);
                        }
                    }


                    Response.Redirect(
                        "MyTeam.aspx");
                }
                catch (Exception ex)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }


                    LabTeamMessage.ForeColor =
                        System.Drawing.Color.Red;

                    LabTeamMessage.Text =
                        ex.Message;
                }
            }
        }

        private int SendInvitation(
            SqlConnection con,
            SqlTransaction trans,
            int teamID,
            int leaderFileNo,
            int memberFileNo)
        {

            SqlCommand request =
                new SqlCommand(
                    @"
                    INSERT INTO TeamRequests
                    (
                        TeamID,
                        FileNo,
                        RequestedBy,
                        Status,
                        RequestDate,
                        RequestType
                    )
                    VALUES
                    (
                        @TeamID,
                        @FileNo,
                        @RequestedBy,
                        0,
                        @RequestDate,
                        1
                    )
                    ",
                    con,
                    trans);


            request.Parameters.AddWithValue(
                "@TeamID",
                teamID);


            request.Parameters.AddWithValue(
                "@FileNo",
                memberFileNo);


            request.Parameters.AddWithValue(
                "@RequestedBy",
                leaderFileNo);


            request.Parameters.AddWithValue(
                "@RequestDate",
                DateTime.Now);


            request.ExecuteNonQuery();



            SqlCommand leaderNameCmd =
                new SqlCommand(
                    @"
                    SELECT
                        FirstName + N' ' +
                        SecondName + N' ' +
                        ThirdName + N' ' +
                        LastName
                    FROM Intern
                    WHERE FileNo = @FileNo
                    ",
                    con,
                    trans);


            leaderNameCmd.Parameters.AddWithValue(
                "@FileNo",
                leaderFileNo);


            object leaderNameResult =
                leaderNameCmd.ExecuteScalar();


            string leaderName =
                leaderNameResult == null ||
                leaderNameResult == DBNull.Value
                    ? "قائد الفريق"
                    : leaderNameResult.ToString();


            string invitationLink =
                Request.Url.GetLeftPart(
                    UriPartial.Authority)
                +
                ResolveUrl(
                    "~/trainingWeb/Intern/Teams/NoTeam.aspx");


            string message =
                "أرسل لك قائد الفريق " +
                "<strong>" +
                System.Web.HttpUtility.HtmlEncode(
                    leaderName) +
                "</strong>" +
                " دعوة للانضمام إلى فريقه." +
                "<br /><br />" +
                "يمكنك فتح صفحة الدعوات من الرابط التالي:" +
                "<br />" +
                "<a href=\"" +
                invitationLink +
                "\">عرض الدعوة</a>";


            int notificationID =
                NotificationHelper
                    .CreateNotificationRecord(
                        con,
                        trans,
                        memberFileNo,
                        "دعوة للانضمام إلى فريق",
                        message,
                        "TeamInvitation");


            return notificationID;
        }


        private void AddMember(
            SqlConnection con,
            SqlTransaction trans,
            int teamID,
            int fileNo)
        {

            SqlCommand addMember =
                new SqlCommand(
                    @"
                    INSERT INTO TeamMembers
                    (
                        TeamID,
                        FileNo
                    )
                    VALUES
                    (
                        @TeamID,
                        @FileNo
                    )
                    ",
                    con,
                    trans);


            addMember.Parameters.AddWithValue(
                "@TeamID",
                teamID);


            addMember.Parameters.AddWithValue(
                "@FileNo",
                fileNo);


            addMember.ExecuteNonQuery();


            SqlCommand updateIntern =
                new SqlCommand(
                    @"
                    UPDATE Intern
                    SET TeamID = @TeamID
                    WHERE FileNo = @FileNo
                    ",
                    con,
                    trans);


            updateIntern.Parameters.AddWithValue(
                "@TeamID",
                teamID);


            updateIntern.Parameters.AddWithValue(
                "@FileNo",
                fileNo);


            int affected =
                updateIntern.ExecuteNonQuery();


            if (affected != 1)
            {
                throw new Exception(
                    "تعذر ربط المتدرب بالفريق.");
            }
        }


        private string GetMemberEmail(
            int fileNo)
        {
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
                    fileNo);


                object result =
                    emailCmd.ExecuteScalar();


                if (result == null ||
                    result == DBNull.Value)
                {
                    return "";
                }


                return result.ToString().Trim();
            }
        }
    }
}