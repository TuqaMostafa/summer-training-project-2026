using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern.Teams
{
    public partial class JoinTeam : System.Web.UI.Page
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

            if (!IsPostBack)
            {
                UpdateInstruction();
            }
        }


        private void UpdateInstruction()
        {
            int currentFileNo;

            if (!TryGetCurrentFileNo(
                out currentFileNo))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand leaderCheck =
                    new SqlCommand(
                        @"
                        SELECT TeamID
                        FROM Teams
                        WHERE LeaderFileNo = @FileNo
                          AND IsArchived = 0
                        ",
                        con);

                leaderCheck.Parameters.AddWithValue(
                    "@FileNo",
                    currentFileNo);

                object team =
                    leaderCheck.ExecuteScalar();

                if (team != null &&
                    team != DBNull.Value)
                {
                    LabGetLeaderFile.Text =
                        "أدخل رقم ملف المتدرب الذي تريد دعوته:";
                }
                else
                {
                    LabGetLeaderFile.Text =
                        "أدخل رقم ملف قائد الفريق:";
                }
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

        protected void ButJoinLeader_Click(
            object sender,
            EventArgs e)
        {
            LabMessage.Text = "";

            Page.Validate("JoinTeam");

            if (!Page.IsValid)
            {
                return;
            }

            int currentFileNo;

            if (!TryGetCurrentFileNo(
                out currentFileNo))
            {
                Session.Clear();

                Response.Redirect(
                    "~/login.aspx");

                return;
            }

            int enteredFileNo;

            if (!int.TryParse(
                TextLeaderFile.Text.Trim(),
                out enteredFileNo) ||
                enteredFileNo <= 0)
            {
                LabMessage.Text =
                    "رقم الملف يجب أن يكون رقمًا صحيحًا موجبًا.";

                return;
            }


            if (enteredFileNo ==
                currentFileNo)
            {
                LabMessage.Text =
                    "لا يمكنك إرسال طلب أو دعوة لنفسك.";

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                int leaderTeamID = 0;

                SqlCommand currentLeaderCmd =
                    new SqlCommand(
                        @"
                        SELECT TeamID
                        FROM Teams
                        WHERE LeaderFileNo = @FileNo
                          AND IsArchived = 0
                        ",
                        con);

                currentLeaderCmd.Parameters.AddWithValue(
                    "@FileNo",
                    currentFileNo);

                object leaderTeamResult =
                    currentLeaderCmd.ExecuteScalar();

                if (leaderTeamResult != null &&
                    leaderTeamResult != DBNull.Value)
                {
                    leaderTeamID =
                        Convert.ToInt32(
                            leaderTeamResult);
                }


                if (leaderTeamID > 0)
                {
                    SendInvitationToMember(
                        con,
                        leaderTeamID,
                        currentFileNo,
                        enteredFileNo);

                    return;
                }


                SendJoinRequestToLeader(
                    con,
                    currentFileNo,
                    enteredFileNo);
            }
        }


        private void SendInvitationToMember(
            SqlConnection con,
            int teamID,
            int leaderFileNo,
            int memberFileNo)
        {
            SqlCommand activeTeamCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM Teams
                    WHERE TeamID = @TeamID
                      AND LeaderFileNo = @LeaderFileNo
                      AND IsArchived = 0
                    ",
                    con);

            activeTeamCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            activeTeamCmd.Parameters.AddWithValue(
                "@LeaderFileNo",
                leaderFileNo);

            int activeTeam =
                Convert.ToInt32(
                    activeTeamCmd.ExecuteScalar());

            if (activeTeam == 0)
            {
                LabMessage.Text =
                    "الفريق غير موجود أو مؤرشف، ولا يمكن إرسال دعوات جديدة.";

                return;
            }



            int leaderBatchID;
            int leaderDuration;
            int leaderStatus;

            if (!GetInternTrainingData(
                con,
                leaderFileNo,
                out leaderBatchID,
                out leaderDuration,
                out leaderStatus))
            {
                LabMessage.Text =
                    "تعذر قراءة بيانات تدريبك.";

                return;
            }

            if (leaderStatus != 1)
            {
                LabMessage.Text =
                    "لا يمكنك إرسال دعوات لأن تدريبك ليس نشطًا.";

                return;
            }

            if (!IsBatchActive(
                con,
                leaderBatchID))
            {
                LabMessage.Text =
                    "دفعتك التدريبية مؤرشفة ولا يمكنك إرسال دعوات.";

                return;
            }

            int memberBatchID;
            int memberDuration;
            int memberStatus;
            int? memberTeamID;

            if (!GetInternFullTeamData(
                con,
                memberFileNo,
                out memberBatchID,
                out memberDuration,
                out memberStatus,
                out memberTeamID))
            {
                LabMessage.Text =
                    "رقم ملف المتدرب غير صحيح.";

                return;
            }

            if (memberStatus != 1)
            {
                LabMessage.Text =
                    "هذا المتدرب غير نشط ولا يمكن دعوته.";

                return;
            }

            if (memberTeamID.HasValue)
            {
                LabMessage.Text =
                    "هذا المتدرب منضم لفريق بالفعل.";

                return;
            }

            if (!IsBatchActive(
                con,
                memberBatchID))
            {
                LabMessage.Text =
                    "دفعة المتدرب مؤرشفة ولا يمكن دعوته.";

                return;
            }

            if (memberBatchID !=
                leaderBatchID)
            {
                LabMessage.Text =
                    "لا يمكنك دعوة متدرب من دفعة مختلفة.";

                return;
            }



            if (memberDuration !=
                leaderDuration)
            {
                LabMessage.Text =
                    "مدة تدريب المتدرب مختلفة عن مدة تدريبك.";

                return;
            }


            SqlCommand memberCountCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamMembers
                    WHERE TeamID = @TeamID
                    ",
                    con);

            memberCountCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            int currentMembers =
                Convert.ToInt32(
                    memberCountCmd.ExecuteScalar());



            SqlCommand requestCountCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamRequests
                    WHERE TeamID = @TeamID
                      AND RequestType = 1
                      AND Status = 0
                    ",
                    con);

            requestCountCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            int pendingRequests =
                Convert.ToInt32(
                    requestCountCmd.ExecuteScalar());


            if (currentMembers +
                pendingRequests >= 5)
            {
                LabMessage.Text =
                    "الفريق ممتلئ أو لديه دعوات معلقة للحد الأقصى.";

                return;
            }


            SqlCommand duplicateCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamRequests
                    WHERE TeamID = @TeamID
                      AND FileNo = @FileNo
                      AND RequestType = 1
                      AND Status = 0
                    ",
                    con);

            duplicateCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            duplicateCmd.Parameters.AddWithValue(
                "@FileNo",
                memberFileNo);

            int duplicateCount =
                Convert.ToInt32(
                    duplicateCmd.ExecuteScalar());

            if (duplicateCount > 0)
            {
                LabMessage.Text =
                    "يوجد طلب دعوة معلق لهذا المتدرب بالفعل.";

                return;
            }


            SqlCommand pendingAnyCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamRequests
                    WHERE FileNo = @FileNo
                      AND Status = 0
                    ",
                    con);

            pendingAnyCmd.Parameters.AddWithValue(
                "@FileNo",
                memberFileNo);

            int pendingAny =
                Convert.ToInt32(
                    pendingAnyCmd.ExecuteScalar());

            if (pendingAny > 0)
            {
                LabMessage.Text =
                    "هذا المتدرب لديه طلب أو دعوة معلقة بالفعل.";

                return;
            }

            SqlCommand insertRequest =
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
                    con);

            insertRequest.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            insertRequest.Parameters.AddWithValue(
                "@FileNo",
                memberFileNo);

            insertRequest.Parameters.AddWithValue(
                "@RequestedBy",
                leaderFileNo);

            insertRequest.Parameters.AddWithValue(
                "@RequestDate",
                DateTime.Now);

            insertRequest.ExecuteNonQuery();



            string leaderName =
                GetInternFullName(
                    con,
                    leaderFileNo);

            string memberEmail =
                GetInternEmail(
                    con,
                    memberFileNo);

            string invitationLink =
                Request.Url.GetLeftPart(
                    UriPartial.Authority)
                +
                ResolveUrl(
                    "~/trainingWeb/Intern/Teams/NoTeam.aspx");

            string invitationMessage =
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
                        cs,
                        memberFileNo,
                        "دعوة للانضمام إلى فريق",
                        invitationMessage,
                        "TeamInvitation");
            if (!string.IsNullOrWhiteSpace(
                memberEmail))
            {
                NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        memberEmail);
            }

            LabMessage.ForeColor =
                System.Drawing.Color.Green;

            LabMessage.Text =
                "أُرسلت الدعوة للمتدرب، وبانتظار موافقته.";

            TextLeaderFile.Text = "";
        }



        private void SendJoinRequestToLeader(
            SqlConnection con,
            int studentFileNo,
            int leaderFileNo)
        {
            int studentBatchID;
            int studentDuration;
            int studentStatus;
            int? studentTeamID;

            if (!GetInternFullTeamData(
                con,
                studentFileNo,
                out studentBatchID,
                out studentDuration,
                out studentStatus,
                out studentTeamID))
            {
                LabMessage.Text =
                    "تعذر العثور على بياناتك.";

                return;
            }

            if (studentStatus != 1)
            {
                LabMessage.Text =
                    "لا يمكنك طلب الانضمام لأن تدريبك ليس نشطًا.";

                return;
            }

            if (studentTeamID.HasValue)
            {
                LabMessage.Text =
                    "أنت منضم إلى فريق.";

                return;
            }

            if (!IsBatchActive(
                con,
                studentBatchID))
            {
                LabMessage.Text =
                    "دفعتك التدريبية مؤرشفة ولا يمكنك طلب الانضمام.";

                return;
            }


            int leaderBatchID;
            int leaderDuration;
            int leaderStatus;
            int? leaderTeamID;

            if (!GetInternFullTeamData(
                con,
                leaderFileNo,
                out leaderBatchID,
                out leaderDuration,
                out leaderStatus,
                out leaderTeamID))
            {
                LabMessage.Text =
                    "رقم ملف القائد غير صحيح.";

                return;
            }

            if (leaderTeamID == null)
            {
                LabMessage.Text =
                    "هذا المتدرب ليس قائدًا لفريق.";

                return;
            }


            SqlCommand activeLeaderTeamCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM Teams
                    WHERE TeamID = @TeamID
                      AND LeaderFileNo = @LeaderFileNo
                      AND IsArchived = 0
                    ",
                    con);

            activeLeaderTeamCmd.Parameters.AddWithValue(
                "@TeamID",
                leaderTeamID.Value);

            activeLeaderTeamCmd.Parameters.AddWithValue(
                "@LeaderFileNo",
                leaderFileNo);

            int activeLeaderTeam =
                Convert.ToInt32(
                    activeLeaderTeamCmd.ExecuteScalar());

            if (activeLeaderTeam == 0)
            {
                LabMessage.Text =
                    "الفريق غير موجود أو مؤرشف.";

                return;
            }

            if (leaderStatus != 1)
            {
                LabMessage.Text =
                    "قائد الفريق غير نشط.";

                return;
            }

            if (!IsBatchActive(
                con,
                leaderBatchID))
            {
                LabMessage.Text =
                    "دفعة قائد الفريق مؤرشفة.";

                return;
            }


            if (studentBatchID !=
                leaderBatchID)
            {
                LabMessage.Text =
                    "لا يمكنك الانضمام إلى فريق من دفعة مختلفة.";

                return;
            }


            if (studentDuration !=
                leaderDuration)
            {
                LabMessage.Text =
                    "مدة تدريبك مختلفة عن مدة تدريب الفريق.";

                return;
            }


            int teamID =
                leaderTeamID.Value;


            SqlCommand teamCountCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamMembers
                    WHERE TeamID = @TeamID
                    ",
                    con);

            teamCountCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            int teamMembers =
                Convert.ToInt32(
                    teamCountCmd.ExecuteScalar());



            SqlCommand pendingInvitationCmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamRequests
                    WHERE TeamID = @TeamID
                      AND RequestType = 1
                      AND Status = 0
                    ",
                    con);

            pendingInvitationCmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            int pendingInvitations =
                Convert.ToInt32(
                    pendingInvitationCmd
                        .ExecuteScalar());

            if (teamMembers +
                pendingInvitations >= 5)
            {
                LabMessage.Text =
                    "الفريق ممتلئ أو لديه عدد كافٍ من الدعوات المعلقة.";

                return;
            }


            SqlCommand pendingAnyRequest =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM TeamRequests
                    WHERE FileNo = @FileNo
                      AND Status = 0
                    ",
                    con);

            pendingAnyRequest.Parameters.AddWithValue(
                "@FileNo",
                studentFileNo);

            int pendingAny =
                Convert.ToInt32(
                    pendingAnyRequest.ExecuteScalar());

            if (pendingAny > 0)
            {
                LabMessage.Text =
                    "لديك طلب أو دعوة معلقة بالفعل.";

                return;
            }

            SqlCommand insertRequest =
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
                        0
                    )
                    ",
                    con);

            insertRequest.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            insertRequest.Parameters.AddWithValue(
                "@FileNo",
                studentFileNo);

            insertRequest.Parameters.AddWithValue(
                "@RequestedBy",
                studentFileNo);

            insertRequest.Parameters.AddWithValue(
                "@RequestDate",
                DateTime.Now);

            insertRequest.ExecuteNonQuery();


            string memberName =
                GetInternFullName(
                    con,
                    studentFileNo);

            string teamName =
                GetTeamName(
                    con,
                    teamID);

            string leaderEmail =
                GetInternEmail(
                    con,
                    leaderFileNo);

            string requestLink =
                Request.Url.GetLeftPart(
                    UriPartial.Authority)
                +
                ResolveUrl(
                    "~/trainingWeb/Intern/Teams/MyTeam.aspx");

            string requestMessage =
                "طلب منك المتدرب " +
                "<strong>" +
                System.Web.HttpUtility.HtmlEncode(
                    memberName) +
                "</strong>" +
                " الانضمام إلى فريقك " +
                "<strong>" +
                System.Web.HttpUtility.HtmlEncode(
                    teamName) +
                "</strong>" +
                "." +
                "<br /><br />" +
                "يمكنك مراجعة الطلب من صفحة الفريق:" +
                "<br />" +
                "<a href=\"" +
                requestLink +
                "\">عرض طلب الانضمام</a>";

            int notificationID =
                NotificationHelper
                    .CreateNotificationRecord(
                        cs,
                        leaderFileNo,
                        "طلب انضمام إلى فريق",
                        requestMessage,
                        "TeamJoinRequest");

            if (!string.IsNullOrWhiteSpace(
                leaderEmail))
            {
                NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        leaderEmail);
            }

            LabMessage.ForeColor =
                System.Drawing.Color.Green;

            LabMessage.Text =
                "أُرسل طلب الانضمام، وبانتظار موافقة القائد.";

            TextLeaderFile.Text = "";
        }



        private bool IsBatchActive(
            SqlConnection con,
            int batchID)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT COUNT(*)
                    FROM Batches
                    WHERE BatchID = @BatchID
                      AND IsArchived = 0
                    ",
                    con);

            cmd.Parameters.AddWithValue(
                "@BatchID",
                batchID);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        private bool GetInternTrainingData(
            SqlConnection con,
            int fileNo,
            out int batchID,
            out int duration,
            out int status)
        {
            batchID = 0;
            duration = 0;
            status = 0;

            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT
                        BatchID,
                        TrainDuration,
                        Status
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
                    return false;
                }

                if (reader["BatchID"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["BatchID"].ToString(),
                        out batchID))
                {
                    return false;
                }

                if (reader["TrainDuration"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["TrainDuration"].ToString(),
                        out duration))
                {
                    return false;
                }

                if (reader["Status"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["Status"].ToString(),
                        out status))
                {
                    return false;
                }

                return true;
            }
        }


        private bool GetInternFullTeamData(
            SqlConnection con,
            int fileNo,
            out int batchID,
            out int duration,
            out int status,
            out int? teamID)
        {
            batchID = 0;
            duration = 0;
            status = 0;
            teamID = null;

            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT
                        BatchID,
                        TrainDuration,
                        Status,
                        TeamID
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
                    return false;
                }

                if (reader["BatchID"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["BatchID"].ToString(),
                        out batchID))
                {
                    return false;
                }

                if (reader["TrainDuration"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["TrainDuration"].ToString(),
                        out duration))
                {
                    return false;
                }

                if (reader["Status"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        reader["Status"].ToString(),
                        out status))
                {
                    return false;
                }

                if (reader["TeamID"] !=
                    DBNull.Value)
                {
                    int parsedTeamID;

                    if (int.TryParse(
                        reader["TeamID"].ToString(),
                        out parsedTeamID) &&
                        parsedTeamID > 0)
                    {
                        teamID =
                            parsedTeamID;
                    }
                }

                return true;
            }
        }
        private string GetInternFullName(
            SqlConnection con,
            int fileNo)
        {
            SqlCommand cmd =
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
                    con);

            cmd.Parameters.AddWithValue(
                "@FileNo",
                fileNo);

            object result =
                cmd.ExecuteScalar();

            if (result == null ||
                result == DBNull.Value)
            {
                return "المتدرب";
            }

            return result.ToString();
        }

        private string GetInternEmail(
            SqlConnection con,
            int fileNo)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT Email
                    FROM Intern
                    WHERE FileNo = @FileNo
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
                return "";
            }

            return result.ToString().Trim();
        }


        private string GetTeamName(
            SqlConnection con,
            int teamID)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT TeamName
                    FROM Teams
                    WHERE TeamID = @TeamID
                      AND IsArchived = 0
                    ",
                    con);

            cmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            object result =
                cmd.ExecuteScalar();

            if (result == null ||
                result == DBNull.Value)
            {
                return "الفريق";
            }

            return result.ToString();
        }
    }
}