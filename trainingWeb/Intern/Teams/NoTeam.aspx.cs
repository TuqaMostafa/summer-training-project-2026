using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern.Teams
{
    public partial class NoTeam : System.Web.UI.Page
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
                LoadTeamRequest();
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
        private void LoadTeamRequest()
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

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand teamCheck =
                    new SqlCommand(
                        @"
                        SELECT
                            I.TeamID
                        FROM Intern I
                        LEFT JOIN Teams T
                            ON I.TeamID = T.TeamID
                        WHERE I.FileNo = @FileNo
                          AND T.TeamID IS NOT NULL
                          AND T.IsArchived = 0
                        ",
                        con);

                teamCheck.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                object team =
                    teamCheck.ExecuteScalar();

                if (team != null &&
                    team != DBNull.Value)
                {
                    Response.Redirect(
                        "MyTeam.aspx");

                    return;
                }

                SqlCommand invitationCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            TR.RequestID,
                            TR.TeamID,

                            T.TeamName,
                            T.LeaderFileNo,

                            L.FirstName + N' ' +
                            L.SecondName + N' ' +
                            L.ThirdName + N' ' +
                            L.LastName AS LeaderName

                        FROM TeamRequests TR

                        INNER JOIN Teams T
                            ON TR.TeamID = T.TeamID

                        INNER JOIN Intern L
                            ON T.LeaderFileNo = L.FileNo

                        WHERE TR.FileNo = @FileNo

                          AND TR.RequestType = 1

                          AND TR.Status = 0

                          AND T.IsArchived = 0

                        ORDER BY TR.RequestID DESC
                        ",
                        con);

                invitationCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                using (SqlDataReader reader =
                       invitationCmd.ExecuteReader())
                {
                    RepeaterInvitations.DataSource =
                        reader;

                    RepeaterInvitations.DataBind();
                }

                PanelInvitations.Visible =
                    RepeaterInvitations.Items.Count > 0;

                SqlCommand outgoing =
                    new SqlCommand(
                        @"
                        SELECT TOP 1

                            T.TeamName,

                            I.FirstName + N' ' +
                            I.SecondName + N' ' +
                            I.ThirdName + N' ' +
                            I.LastName AS LeaderName

                        FROM TeamRequests TR

                        INNER JOIN Teams T
                            ON TR.TeamID = T.TeamID

                        INNER JOIN Intern I
                            ON T.LeaderFileNo = I.FileNo

                        WHERE TR.FileNo = @FileNo

                          AND TR.RequestType = 0

                          AND TR.Status = 0

                          AND T.IsArchived = 0

                        ORDER BY TR.RequestID DESC
                        ",
                        con);

                outgoing.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                using (SqlDataReader reader =
                       outgoing.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        PanelPendingRequest.Visible =
                            true;

                        LabPendingRequest.Text =
                            "لديك طلب انضمام بانتظار موافقة قائد فريق " +
                            reader["TeamName"] +
                            ".";

                        ButImLeader.Visible =
                            false;

                        ButImMember.Visible =
                            false;
                    }
                    else
                    {
                        PanelPendingRequest.Visible =
                            false;

                        ButImLeader.Visible =
                            true;

                        ButImMember.Visible =
                            true;
                    }
                }



                if (RepeaterInvitations.Items.Count > 0)
                {
                    LabMessage.Text =
                        "أنت غير منضم إلى أي فريق حاليًا، ولديك دعوات للانضمام.";
                }
                else
                {
                    LabMessage.Text =
                        "أنت غير منضم إلى أي فريق حاليًا.";
                }
            }
        }

        protected void RepeaterInvitations_ItemCommand(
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
                    "رقم الدعوة غير صحيح.";

                return;
            }

            int fileNo;

            if (!TryGetCurrentFileNo(
                out fileNo))
            {
                Response.Redirect(
                    "~/login.aspx");

                return;
            }

            try
            {
                if (e.CommandName == "Reject")
                {
                    RejectInvitation(
                        requestID,
                        fileNo);
                }
                else if (e.CommandName == "Accept")
                {
                    AcceptInvitation(
                        requestID,
                        fileNo);
                }
            }
            catch (Exception ex)
            {
                LabTeamMessage.ForeColor =
                    System.Drawing.Color.Red;

                LabTeamMessage.Text =
                    ex.Message;
            }

            LoadTeamRequest();
        }

        private void RejectInvitation(
            int requestID,
            int fileNo)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                int leaderFileNo;
                string leaderName;
                string teamName;
                string leaderEmail;


                using (SqlCommand requestInfoCmd =
                       new SqlCommand(
                           @"
                           SELECT

                               T.LeaderFileNo,
                               T.TeamName,

                               L.FirstName + N' ' +
                               L.SecondName + N' ' +
                               L.ThirdName + N' ' +
                               L.LastName AS LeaderName,

                               L.Email AS LeaderEmail

                           FROM TeamRequests TR

                           INNER JOIN Teams T
                               ON TR.TeamID = T.TeamID

                           INNER JOIN Intern L
                               ON T.LeaderFileNo = L.FileNo

                           WHERE TR.RequestID = @RequestID

                             AND TR.FileNo = @FileNo

                             AND TR.RequestType = 1

                             AND TR.Status = 0

                             AND T.IsArchived = 0
                           ",
                           con))
                {
                    requestInfoCmd.Parameters.AddWithValue(
                        "@RequestID",
                        requestID);

                    requestInfoCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    using (SqlDataReader reader =
                           requestInfoCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "الدعوة غير موجودة أو عولجت مسبقًا.");
                        }

                        leaderFileNo =
                            Convert.ToInt32(
                                reader["LeaderFileNo"]);

                        leaderName =
                            reader["LeaderName"]
                                .ToString();

                        teamName =
                            reader["TeamName"]
                                .ToString();

                        leaderEmail =
                            reader["LeaderEmail"] ==
                            DBNull.Value
                                ? ""
                                : reader["LeaderEmail"]
                                    .ToString();
                    }
                }


                SqlCommand rejectCmd =
                    new SqlCommand(
                        @"
                        UPDATE TeamRequests

                        SET Status = 2

                        WHERE RequestID = @RequestID

                          AND FileNo = @FileNo

                          AND RequestType = 1

                          AND Status = 0

                          AND TeamID IN
                          (
                              SELECT TeamID
                              FROM Teams
                              WHERE IsArchived = 0
                          )
                        ",
                        con);

                rejectCmd.Parameters.AddWithValue(
                    "@RequestID",
                    requestID);

                rejectCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                int affected =
                    rejectCmd.ExecuteNonQuery();

                if (affected != 1)
                {
                    throw new Exception(
                        "تعذر رفض الدعوة.");
                }


                string message =
                    "رفض المتدرب دعوة الانضمام إلى فريق " +
                    "<strong>" +
                    System.Web.HttpUtility.HtmlEncode(
                        teamName) +
                    "</strong>" +
                    "." +
                    "<br /><br />" +
                    "القائد: " +
                    System.Web.HttpUtility.HtmlEncode(
                        leaderName);

                int notificationID =
                    NotificationHelper
                        .CreateNotificationRecord(
                            cs,
                            leaderFileNo,
                            "رُفضت دعوة الفريق",
                            message,
                            "TeamInvitationRejected");

                if (!string.IsNullOrWhiteSpace(
                    leaderEmail))
                {
                    NotificationHelper
                        .SendNotificationEmail(
                            cs,
                            notificationID,
                            leaderEmail);
                }

                LabTeamMessage.ForeColor =
                    System.Drawing.Color.Green;

                LabTeamMessage.Text =
                    "رفضت الدعوة.";
            }
        }

        private void AcceptInvitation(
            int requestID,
            int fileNo)
        {
            int notificationID = 0;
            int leaderFileNo = 0;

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



                    using (SqlCommand getRequest =
                           new SqlCommand(
                               @"
                               SELECT

                                   TR.TeamID,
                                   T.LeaderFileNo,
                                   T.TeamName,

                                   L.FirstName + N' ' +
                                   L.SecondName + N' ' +
                                   L.ThirdName + N' ' +
                                   L.LastName AS LeaderName,

                                   M.BatchID AS MemberBatchID,
                                   M.TrainDuration AS MemberDuration,
                                   M.Status AS MemberStatus,
                                   M.TeamID AS MemberTeamID,

                                   L.BatchID AS LeaderBatchID,
                                   L.TrainDuration AS LeaderDuration,
                                   L.Status AS LeaderStatus

                               FROM TeamRequests TR

                               INNER JOIN Teams T
                                   ON TR.TeamID = T.TeamID

                               INNER JOIN Intern L
                                   ON T.LeaderFileNo = L.FileNo

                               INNER JOIN Intern M
                                   ON TR.FileNo = M.FileNo

                               WHERE TR.RequestID = @RequestID

                                 AND TR.FileNo = @FileNo

                                 AND TR.RequestType = 1

                                 AND TR.Status = 0

                                 AND T.IsArchived = 0
                               ",
                               con,
                               trans))
                    {
                        getRequest.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        getRequest.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        using (SqlDataReader reader =
                               getRequest.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "هذه الدعوة لم تعد متاحة أو أن الفريق مؤرشف.");
                            }

                            teamID =
                                Convert.ToInt32(
                                    reader["TeamID"]);

                            leaderFileNo =
                                Convert.ToInt32(
                                    reader["LeaderFileNo"]);

                            teamName =
                                reader["TeamName"]
                                    .ToString();

                            leaderName =
                                reader["LeaderName"]
                                    .ToString();


                            if (reader["MemberBatchID"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberBatchID"]
                                        .ToString(),
                                    out memberBatchID))
                            {
                                throw new Exception(
                                    "بيانات دفعة تدريبك غير صحيحة.");
                            }

                            if (reader["MemberDuration"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberDuration"]
                                        .ToString(),
                                    out memberDuration))
                            {
                                throw new Exception(
                                    "مدة تدريبك غير صحيحة.");
                            }

                            if (reader["MemberStatus"] ==
                                DBNull.Value ||
                                !int.TryParse(
                                    reader["MemberStatus"]
                                        .ToString(),
                                    out memberStatus))
                            {
                                throw new Exception(
                                    "حالة تدريبك غير صحيحة.");
                            }

                            if (reader["MemberTeamID"] !=
                                DBNull.Value)
                            {
                                int parsedTeamID;

                                if (int.TryParse(
                                    reader["MemberTeamID"].ToString(),
                                    out parsedTeamID) &&
                                    parsedTeamID > 0)
                                {
                                    memberCurrentTeam =
                                        parsedTeamID;
                                }
                                else
                                {
                                    memberCurrentTeam =
                                        null;
                                }
                            }
                            else
                            {
                                memberCurrentTeam =
                                    null;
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
                            "لا يمكن قبول الدعوة لأن حالة تدريب قائد الفريق ليست نشطة.");
                    }



                    if (memberStatus != 1)
                    {
                        throw new Exception(
                            "لا يمكنك قبول الدعوة لأن تدريبك ليس نشطًا.");
                    }



                    if (memberBatchID !=
                        leaderBatchID)
                    {
                        throw new Exception(
                            "لا يمكنك الانضمام إلى هذا الفريق لأنه من دفعة مختلفة.");
                    }


                    if (memberDuration !=
                        leaderDuration)
                    {
                        throw new Exception(
                            "لا يمكنك الانضمام إلى هذا الفريق لأن مدة التدريب مختلفة.");
                    }

                    if (memberCurrentTeam.HasValue)
                    {
                        int currentActiveTeamCount;

                        using (SqlCommand activeTeamCmd =
                               new SqlCommand(
                                   @"
                                   SELECT COUNT(*)
                                   FROM Teams
                                   WHERE TeamID = @CurrentTeamID
                                     AND IsArchived = 0
                                   ",
                                   con,
                                   trans))
                        {
                            activeTeamCmd.Parameters.AddWithValue(
                                "@CurrentTeamID",
                                memberCurrentTeam.Value);

                            currentActiveTeamCount =
                                Convert.ToInt32(
                                    activeTeamCmd.ExecuteScalar());
                        }

                        if (currentActiveTeamCount > 0)
                        {
                            throw new Exception(
                                "أنت منضم إلى فريق.");
                        }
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
                                teamExistsCmd.ExecuteScalar());

                        if (teamExists != 1)
                        {
                            throw new Exception(
                                "الفريق لم يعد نشطًا أو أُرشف.");
                        }
                    }


                    using (SqlCommand countMembers =
                           new SqlCommand(
                               @"
                               SELECT COUNT(*)
                               FROM TeamMembers
                               WHERE TeamID = @TeamID
                               ",
                               con,
                               trans))
                    {
                        countMembers.Parameters.AddWithValue(
                            "@TeamID",
                            teamID);

                        int members =
                            Convert.ToInt32(
                                countMembers.ExecuteScalar());

                        if (members >= 5)
                        {
                            throw new Exception(
                                "عذرًا، الفريق أصبح مكتملًا.");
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
                            fileNo);

                        addMember.ExecuteNonQuery();
                    }

                    using (SqlCommand updateIntern =
                           new SqlCommand(
                               @"
                               UPDATE Intern
                               SET TeamID = @TeamID
                               WHERE FileNo = @FileNo
                               ",
                               con,
                               trans))
                    {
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
                                "تعذر ربطك بالفريق.");
                        }
                    }
                    using (SqlCommand updateRequest =
                           new SqlCommand(
                               @"
                               UPDATE TeamRequests
                               SET Status = 1
                               WHERE RequestID = @RequestID
                                 AND FileNo = @FileNo
                                 AND RequestType = 1
                                 AND Status = 0
                               ",
                               con,
                               trans))
                    {
                        updateRequest.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        updateRequest.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        int affected =
                            updateRequest.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception(
                                "تعذر قبول الدعوة؛ ربما عولجت مسبقًا.");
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
                            fileNo);

                        cancelOtherRequests.Parameters.AddWithValue(
                            "@RequestID",
                            requestID);

                        cancelOtherRequests.ExecuteNonQuery();
                    }


                    string message =
                        "قبل المتدرب دعوتك للانضمام إلى فريق " +
                        "<strong>" +
                        System.Web.HttpUtility.HtmlEncode(
                            teamName) +
                        "</strong>" +
                        "." +
                        "<br /><br />" +
                        "أصبح المتدرب عضوًا في فريقك.";

                    notificationID =
                        NotificationHelper
                            .CreateNotificationRecord(
                                con,
                                trans,
                                leaderFileNo,
                                "قُبلت دعوة الفريق",
                                message,
                                "TeamInvitationAccepted");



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


            string leaderEmail =
                GetEmail(
                    leaderFileNo);

            if (!string.IsNullOrWhiteSpace(
                leaderEmail))
            {
                NotificationHelper
                    .SendNotificationEmail(
                        cs,
                        notificationID,
                        leaderEmail);
            }


            LabTeamMessage.ForeColor =
                System.Drawing.Color.Green;

            LabTeamMessage.Text =
                "قُبلت الدعوة وانضممت إلى الفريق.";

            Response.Redirect(
                "MyTeam.aspx");
        }


        private string GetEmail(
            int fileNo)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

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
        }

        protected void ButImLeader_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "CreateTeam.aspx");
        }



        protected void ButImMember_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "JoinTeam.aspx");
        }
    }
}