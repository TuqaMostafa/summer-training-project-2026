using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern.Teams
{
    public partial class MyTeam : System.Web.UI.Page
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
                int fileNo;

                if (!TryGetCurrentFileNo(
                    out fileNo))
                {
                    Session.Clear();

                    Response.Redirect(
                        "~/login.aspx");

                    return;
                }

                int? teamID =
                    GetUserTeamID(fileNo);

                if (!teamID.HasValue)
                {
                    Response.Redirect(
                        "NoTeam.aspx");

                    return;
                }

                LoadTeam();

                LoadRequests();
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


        private int? GetUserTeamID(
            int fileNo)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT I.TeamID
                        FROM Intern I

                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID

                        WHERE I.FileNo = @FileNo
                          AND T.IsArchived = 0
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
                    return null;
                }

                int teamID;

                if (!int.TryParse(
                    result.ToString(),
                    out teamID) ||
                    teamID <= 0)
                {
                    return null;
                }

                return teamID;
            }
        }


        private void LoadTeam()
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                int teamID = 0;
                int leaderFileNo = 0;
                int memberCount = 0;


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT
                               T.TeamID,
                               T.TeamName,
                               T.LeaderFileNo,

                               L.FirstName + N' ' +
                               L.SecondName + N' ' +
                               L.ThirdName + N' ' +
                               L.LastName AS LeaderName

                           FROM Teams T

                           INNER JOIN Intern L
                               ON T.LeaderFileNo =
                                  L.FileNo

                           INNER JOIN Intern Me
                               ON Me.TeamID =
                                  T.TeamID

                           WHERE Me.FileNo = @FileNo
                             AND T.IsArchived = 0
                           ",
                           con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            Response.Redirect(
                                "NoTeam.aspx");

                            return;
                        }

                        teamID =
                            Convert.ToInt32(
                                reader["TeamID"]);

                        leaderFileNo =
                            Convert.ToInt32(
                                reader["LeaderFileNo"]);

                        TextTeamName.Text =
                            reader["TeamName"]
                                .ToString();

                        TextLeader.Text =
                            reader["LeaderName"]
                                .ToString();

                        ButAddMember.Visible =
                            leaderFileNo == fileNo;
                    }
                }


                using (SqlCommand countCmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)
                           FROM TeamMembers
                           WHERE TeamID = @TeamID
                           ",
                           con))
                {
                    countCmd.Parameters.AddWithValue(
                        "@TeamID",
                        teamID);

                    memberCount =
                        Convert.ToInt32(
                            countCmd.ExecuteScalar());
                }


                if (leaderFileNo == fileNo)
                {
                    using (SqlCommand pendingCmd =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM TeamRequests
                               WHERE TeamID = @TeamID
                                 AND RequestType = 1
                                 AND Status = 0
                               ",
                               con))
                    {
                        pendingCmd.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        int pendingInvitations =
                            Convert.ToInt32(
                                pendingCmd.ExecuteScalar());

                        LabInvitationStatus.Visible =
                            true;

                        if (pendingInvitations > 0)
                        {
                            LabInvitationStatus.Text =
                                "هناك " +
                                pendingInvitations +
                                " دعوة معلقة بانتظار موافقة أصحابها.";
                        }
                        else
                        {
                            LabInvitationStatus.Text =
                                "لا توجد دعوات معلقة حاليًا.";
                        }
                    }
                }
                else
                {
                    LabInvitationStatus.Visible =
                        false;
                }


                if (leaderFileNo == fileNo)
                {
                    ButAddMember.Visible =
                        memberCount < 5;

                    if (memberCount >= 5)
                    {
                        LabInvitationStatus.Visible =
                            true;

                        LabInvitationStatus.Text =
                            "الفريق مكتمل ولا يمكن إضافة أعضاء جدد.";
                    }
                }


                using (SqlCommand membersCmd =
                       new SqlCommand(
                           @"
                           SELECT
                               FirstName + N' ' +
                               SecondName + N' ' +
                               ThirdName + N' ' +
                               LastName AS MemberName

                           FROM Intern

                           WHERE TeamID = @TeamID
                             AND FileNo <> @LeaderFile

                           ORDER BY FileNo
                           ",
                           con))
                {
                    membersCmd.Parameters.AddWithValue(
                        "@TeamID",
                        teamID);

                    membersCmd.Parameters.AddWithValue(
                        "@LeaderFile",
                        leaderFileNo);

                    using (SqlDataReader reader =
                           membersCmd.ExecuteReader())
                    {
                        TextMembers1.Text = "";
                        TextMembers2.Text = "";
                        TextMembers3.Text = "";
                        TextMembers4.Text = "";

                        int index = 0;

                        while (reader.Read() &&
                               index < 4)
                        {
                            string memberName =
                                reader["MemberName"]
                                    .ToString();

                            switch (index)
                            {
                                case 0:
                                    TextMembers1.Text =
                                        memberName;
                                    break;

                                case 1:
                                    TextMembers2.Text =
                                        memberName;
                                    break;

                                case 2:
                                    TextMembers3.Text =
                                        memberName;
                                    break;

                                case 3:
                                    TextMembers4.Text =
                                        memberName;
                                    break;
                            }

                            index++;
                        }
                    }
                }
            }
        }


        private void LoadRequests()
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT TeamID
                        FROM Teams
                        WHERE LeaderFileNo = @FileNo
                          AND IsArchived = 0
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
                    PanelRequests.Visible =
                        false;

                    RepeaterRequests.DataSource = null;
                    RepeaterRequests.DataBind();

                    return;
                }

                int teamID;

                if (!int.TryParse(
                    teamResult.ToString(),
                    out teamID) ||
                    teamID <= 0)
                {
                    PanelRequests.Visible =
                        false;

                    return;
                }


                using (SqlCommand requestCmd =
                       new SqlCommand(
                           @"
                           SELECT
                               TR.RequestID,

                               I.FirstName + N' ' +
                               I.SecondName + N' ' +
                               I.ThirdName + N' ' +
                               I.LastName AS MemberName

                           FROM TeamRequests TR

                           INNER JOIN Intern I
                               ON TR.FileNo =
                                  I.FileNo

                           INNER JOIN Teams T
                               ON TR.TeamID =
                                  T.TeamID

                           WHERE TR.TeamID = @TeamID
                             AND TR.RequestType = 0
                             AND TR.Status = 0
                             AND T.IsArchived = 0

                           ORDER BY TR.RequestID
                           ",
                           con))
                {
                    requestCmd.Parameters.AddWithValue(
                        "@TeamID",
                        teamID);

                    using (SqlDataReader reader =
                           requestCmd.ExecuteReader())
                    {
                        RepeaterRequests.DataSource =
                            reader;

                        RepeaterRequests.DataBind();
                    }
                }

                PanelRequests.Visible =
                    RepeaterRequests.Items.Count > 0;
            }
        }
        protected void RepeaterRequests_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            int requestID;

            if (!int.TryParse(
                e.CommandArgument.ToString(),
                out requestID) ||
                requestID <= 0)
            {
                LabTeamMessage.Text =
                    "رقم الطلب غير صحيح.";

                return;
            }

            int leaderFileNo;

            if (!TryGetCurrentFileNo(
                out leaderFileNo))
            {
                Response.Redirect(
                    "~/login.aspx");

                return;
            }

            try
            {
                if (e.CommandName == "Reject")
                {
                    RejectRequest(
                        requestID,
                        leaderFileNo);
                }
                else if (e.CommandName == "Accept")
                {
                    AcceptRequest(
                        requestID,
                        leaderFileNo);
                }

                LoadTeam();
                LoadRequests();
            }
            catch (Exception ex)
            {
                LabTeamMessage.ForeColor =
                    System.Drawing.Color.Red;

                LabTeamMessage.Text =
                    ex.Message;
            }
        }


        private void RejectRequest(
            int requestID,
            int leaderFileNo)
        {
            int memberFileNo = 0;

            string teamName = "";
            string leaderName = "";
            string memberEmail = "";

            int notificationID = 0;


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction trans =
                    con.BeginTransaction();

                try
                {

                    using (SqlCommand requestInfoCmd =
                           new SqlCommand(
                               @"
                               SELECT
                                   TR.FileNo,
                                   T.TeamName,

                                   L.FirstName + N' ' +
                                   L.SecondName + N' ' +
                                   L.ThirdName + N' ' +
                                   L.LastName AS LeaderName,

                                   M.Email AS MemberEmail

                               FROM TeamRequests TR

                               INNER JOIN Teams T
                                   ON TR.TeamID =
                                      T.TeamID

                               INNER JOIN Intern L
                                   ON T.LeaderFileNo =
                                      L.FileNo

                               INNER JOIN Intern M
                                   ON TR.FileNo =
                                      M.FileNo

                               WHERE TR.RequestID =
                                     @RequestID

                                 AND TR.Status = 0

                                 AND TR.RequestType = 0

                                 AND T.LeaderFileNo =
                                     @LeaderFileNo

                                 AND T.IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        requestInfoCmd.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        requestInfoCmd.Parameters.AddWithValue(
                            "@LeaderFileNo",
                            leaderFileNo);

                        using (SqlDataReader reader =
                               requestInfoCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "الطلب غير موجود أو عولج مسبقًا أو أن الفريق مؤرشف.");
                            }

                            memberFileNo =
                                Convert.ToInt32(
                                    reader["FileNo"]);

                            teamName =
                                reader["TeamName"]
                                    .ToString();

                            leaderName =
                                reader["LeaderName"]
                                    .ToString();

                            memberEmail =
                                reader["MemberEmail"] ==
                                DBNull.Value
                                    ? ""
                                    : reader["MemberEmail"]
                                        .ToString();
                        }
                    }


                    using (SqlCommand rejectCmd =
                           new SqlCommand(
                               @"
                               UPDATE TeamRequests

                               SET Status = 2

                               WHERE RequestID =
                                     @RequestID

                                 AND Status = 0

                                 AND RequestType = 0

                                 AND TeamID IN
                                 (
                                     SELECT TeamID
                                     FROM Teams
                                     WHERE LeaderFileNo =
                                           @LeaderFileNo
                                       AND IsArchived = 0
                                 )
                               ",
                               con,
                               trans))
                    {
                        rejectCmd.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        rejectCmd.Parameters.AddWithValue(
                            "@LeaderFileNo",
                            leaderFileNo);

                        int affected =
                            rejectCmd.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "تعذر رفض الطلب.");
                        }
                    }


                    string message =
                        "رفض قائد فريق " +
                        "<strong>" +
                        System.Web.HttpUtility.HtmlEncode(
                            teamName) +
                        "</strong>" +
                        " طلب انضمامك إلى الفريق." +
                        "<br /><br />" +
                        "القائد: " +
                        System.Web.HttpUtility.HtmlEncode(
                            leaderName);


                    notificationID =
                        NotificationHelper
                            .CreateNotificationRecord(
                                con,
                                trans,
                                memberFileNo,
                                "رُفض طلب الانضمام",
                                message,
                                "TeamJoinRequestRejected");


                    trans.Commit();
                }
                catch
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }

                    throw;
                }
            }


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

        private void AcceptRequest(
            int requestID,
            int leaderFileNo)
        {
            int notificationID = 0;

            int memberFileNo = 0;

            string memberEmail = "";


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction trans =
                    con.BeginTransaction();

                try
                {
                    int teamID;

                    string teamName;
                    string leaderName;

                    int memberBatchID;
                    int memberDuration;
                    int memberStatus;
                    int? memberCurrentTeam;

                    int leaderBatchID;
                    int leaderDuration;
                    int leaderStatus;


                    using (SqlCommand requestCmd =
                           new SqlCommand(
                               @"
                               SELECT
                                   TR.TeamID,
                                   TR.FileNo,

                                   T.TeamName,

                                   L.FirstName + N' ' +
                                   L.SecondName + N' ' +
                                   L.ThirdName + N' ' +
                                   L.LastName AS LeaderName,

                                   M.Email AS MemberEmail,

                                   M.BatchID AS MemberBatchID,
                                   M.TrainDuration AS MemberDuration,
                                   M.Status AS MemberStatus,
                                   M.TeamID AS MemberTeamID,

                                   L2.BatchID AS LeaderBatchID,
                                   L2.TrainDuration AS LeaderDuration,
                                   L2.Status AS LeaderStatus

                               FROM TeamRequests TR

                               INNER JOIN Teams T
                                   ON TR.TeamID =
                                      T.TeamID

                               INNER JOIN Intern L
                                   ON T.LeaderFileNo =
                                      L.FileNo

                               INNER JOIN Intern M
                                   ON TR.FileNo =
                                      M.FileNo

                               INNER JOIN Intern L2
                                   ON T.LeaderFileNo =
                                      L2.FileNo

                               WHERE TR.RequestID =
                                     @RequestID

                                 AND TR.Status = 0

                                 AND TR.RequestType = 0

                                 AND T.LeaderFileNo =
                                     @LeaderFileNo

                                 AND T.IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        requestCmd.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        requestCmd.Parameters.AddWithValue(
                            "@LeaderFileNo",
                            leaderFileNo);

                        using (SqlDataReader reader =
                               requestCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "الطلب غير موجود أو عولج مسبقًا أو أن الفريق مؤرشف.");
                            }

                            teamID =
                                Convert.ToInt32(
                                    reader["TeamID"]);

                            memberFileNo =
                                Convert.ToInt32(
                                    reader["FileNo"]);

                            teamName =
                                reader["TeamName"]
                                    .ToString();

                            leaderName =
                                reader["LeaderName"]
                                    .ToString();

                            memberEmail =
                                reader["MemberEmail"] ==
                                DBNull.Value
                                    ? ""
                                    : reader["MemberEmail"]
                                        .ToString();


                            if (reader["MemberBatchID"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberBatchID"]
                                        .ToString(),
                                    out memberBatchID))
                            {
                                throw new Exception(
                                    "بيانات دفعة المتدرب غير صحيحة.");
                            }

                            if (reader["MemberDuration"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberDuration"]
                                        .ToString(),
                                    out memberDuration))
                            {
                                throw new Exception(
                                    "مدة تدريب المتدرب غير صحيحة.");
                            }

                            if (reader["MemberStatus"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberStatus"]
                                        .ToString(),
                                    out memberStatus))
                            {
                                throw new Exception(
                                    "حالة تدريب المتدرب غير صحيحة.");
                            }


                            if (reader["MemberTeamID"] !=
                                DBNull.Value)
                            {
                                int parsedTeamID;

                                if (int.TryParse(
                                    reader["MemberTeamID"]
                                        .ToString(),
                                    out parsedTeamID) &&
                                    parsedTeamID > 0)
                                {
                                    memberCurrentTeam =
                                        parsedTeamID;
                                }
                                else
                                {
                                    memberCurrentTeam = null;
                                }
                            }
                            else
                            {
                                memberCurrentTeam = null;
                            }


                            if (reader["LeaderBatchID"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["LeaderBatchID"]
                                        .ToString(),
                                    out leaderBatchID))
                            {
                                throw new Exception(
                                    "بيانات دفعة الفريق غير صحيحة.");
                            }

                            if (reader["LeaderDuration"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["LeaderDuration"]
                                        .ToString(),
                                    out leaderDuration))
                            {
                                throw new Exception(
                                    "مدة تدريب قائد الفريق غير صحيحة.");
                            }

                            if (reader["LeaderStatus"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["LeaderStatus"]
                                        .ToString(),
                                    out leaderStatus))
                            {
                                throw new Exception(
                                    "حالة تدريب قائد الفريق غير صحيحة.");
                            }
                        }
                    }


                    if (leaderStatus != 1)
                    {
                        throw new Exception(
                            "لا يمكن قبول العضو لأن تدريبك ليس نشطًا.");
                    }



                    if (memberStatus != 1)
                    {
                        throw new Exception(
                            "لا يمكن قبول هذا المتدرب لأن حالته ليست نشطة.");
                    }


                    if (memberBatchID !=
                        leaderBatchID)
                    {
                        throw new Exception(
                            "لا يمكن قبول المتدرب لأنه من دفعة مختلفة.");
                    }


                    if (memberDuration !=
                        leaderDuration)
                    {
                        throw new Exception(
                            "لا يمكن قبول المتدرب لأن مدة تدريبه مختلفة.");
                    }


                    if (memberCurrentTeam.HasValue)
                    {
                        throw new Exception(
                            "هذا المتدرب منضم إلى فريق.");
                    }


                    using (SqlCommand teamExistsCmd =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM Teams
                               WHERE TeamID = @TeamID
                                 AND IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        teamExistsCmd.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        int teamExists =
                            Convert.ToInt32(
                                teamExistsCmd
                                    .ExecuteScalar());

                        if (teamExists != 1)
                        {
                            throw new Exception(
                                "الفريق غير موجود أو مؤرشف.");
                        }
                    }

                    using (SqlCommand leaderBatchCmd =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM Batches
                               WHERE BatchID = @BatchID
                                 AND IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        leaderBatchCmd.Parameters.AddWithValue(
                            "@BatchID",
                            leaderBatchID);

                        int activeBatch =
                            Convert.ToInt32(
                                leaderBatchCmd
                                    .ExecuteScalar());

                        if (activeBatch != 1)
                        {
                            throw new Exception(
                                "دفعة الفريق مؤرشفة.");
                        }
                    }



                    using (SqlCommand memberBatchCmd =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM Batches
                               WHERE BatchID = @BatchID
                                 AND IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        memberBatchCmd.Parameters.AddWithValue(
                            "@BatchID",
                            memberBatchID);

                        int activeBatch =
                            Convert.ToInt32(
                                memberBatchCmd
                                    .ExecuteScalar());

                        if (activeBatch != 1)
                        {
                            throw new Exception(
                                "دفعة المتدرب مؤرشفة.");
                        }
                    }

                    using (SqlCommand countCmd =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM TeamMembers
                               WHERE TeamID = @TeamID
                               ",
                               con,
                               trans))
                    {
                        countCmd.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        int members =
                            Convert.ToInt32(
                                countCmd.ExecuteScalar());

                        if (members >= 5)
                        {
                            throw new Exception(
                                "الفريق مكتمل.");
                        }
                    }




                    using (SqlCommand addMember =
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
                               trans))
                    {
                        addMember.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        addMember.Parameters.AddWithValue(
                            "@FileNo",
                            memberFileNo);

                        addMember.ExecuteNonQuery();
                    }




                    using (SqlCommand updateIntern =
                           new SqlCommand(
                               @"
                               UPDATE Intern

                               SET TeamID =
                                   @TeamID

                               WHERE FileNo =
                                     @FileNo

                                 AND TeamID IS NULL
                               ",
                               con,
                               trans))
                    {
                        updateIntern.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        updateIntern.Parameters.AddWithValue(
                            "@FileNo",
                            memberFileNo);

                        int affected =
                            updateIntern.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "تعذر ربط المتدرب بالفريق.");
                        }
                    }


                    using (SqlCommand updateRequest =
                           new SqlCommand(
                               @"
                               UPDATE TeamRequests

                               SET Status = 1

                               WHERE RequestID =
                                     @RequestID

                                 AND Status = 0

                                 AND RequestType = 0
                               ",
                               con,
                               trans))
                    {
                        updateRequest.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        int affected =
                            updateRequest.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "تعذر قبول الطلب؛ ربما عولج مسبقًا.");
                        }
                    }

                    using (SqlCommand cancelOtherRequests =
                           new SqlCommand(
                               @"
                               UPDATE TeamRequests

                               SET Status = 2

                               WHERE FileNo = @FileNo

                                 AND RequestID <> @RequestID

                                 AND Status = 0
                               ",
                               con,
                               trans))
                    {
                        cancelOtherRequests.Parameters.AddWithValue(
                            "@FileNo",
                            memberFileNo);

                        cancelOtherRequests.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        cancelOtherRequests.ExecuteNonQuery();
                    }


                    string message =
                        "وافق قائد فريق " +
                        "<strong>" +
                        System.Web.HttpUtility.HtmlEncode(
                            teamName) +
                        "</strong>" +
                        " على طلب انضمامك إلى الفريق." +
                        "<br /><br />" +
                        "القائد: " +
                        System.Web.HttpUtility.HtmlEncode(
                            leaderName) +
                        "<br /><br />" +
                        "انضممت إلى الفريق.";


                    notificationID =
                        NotificationHelper
                            .CreateNotificationRecord(
                                con,
                                trans,
                                memberFileNo,
                                "قًبل طلب الانضمام",
                                message,
                                "TeamJoinRequestAccepted");



                    trans.Commit();
                }
                catch
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }

                    throw;
                }
            }


            if (!string.IsNullOrWhiteSpace(
                memberEmail))
            {
                NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        memberEmail);
            }


            LabTeamMessage.ForeColor =
                System.Drawing.Color.Green;

            LabTeamMessage.Text =
                "قًبل طلب الانضمام وأُضيف المتدرب إلى الفريق.";
        }


        protected void ButAddMember_Click(
            object sender,
            EventArgs e)
        {
            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                Response.Redirect(
                    "~/login.aspx");

                return;
            }

            int? teamID =
                GetUserTeamID(fileNo);

            if (!teamID.HasValue)
            {
                Response.Redirect(
                    "NoTeam.aspx");

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand leaderCmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Teams
                        WHERE TeamID = @TeamID
                          AND LeaderFileNo = @FileNo
                          AND IsArchived = 0
                        ",
                        con);

                leaderCmd.Parameters.AddWithValue(
                    "@TeamID",
                    teamID.Value);

                leaderCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                int isLeader =
                    Convert.ToInt32(
                        leaderCmd.ExecuteScalar());

                if (isLeader != 1)
                {
                    LabTeamMessage.Text =
                        "لا تملك صلاحية إضافة أعضاء.";

                    return;
                }
            }

            Response.Redirect(
                "JoinTeam.aspx");
        }
    }
}