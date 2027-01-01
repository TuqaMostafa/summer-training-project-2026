using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace tuqa13724App.trainingWeb.Intern
{
    public partial class ProjectProcess : System.Web.UI.Page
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
                LoadRequirements();
                LoadProgress();
            }
        }


        private bool TryGetFileNo(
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



        private bool TryGetCurrentProject(
            out int currentProject)
        {
            currentProject = 0;

            int fileNo;

            if (!TryGetFileNo(
                out fileNo))
            {
                return false;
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
                        return false;
                    }

                    if (reader["TrainStartDate"] ==
                        DBNull.Value ||
                        reader["TrainDuration"] ==
                        DBNull.Value)
                    {
                        return false;
                    }

                    DateTime startDate;

                    if (!DateTime.TryParse(
                        reader["TrainStartDate"].ToString(),
                        out startDate))
                    {
                        return false;
                    }

                    int duration;

                    if (!int.TryParse(
                        reader["TrainDuration"].ToString(),
                        out duration))
                    {
                        return false;
                    }

                    if (duration != 2 &&
                        duration != 3 &&
                        duration != 6)
                    {
                        return false;
                    }

                    startDate =
                        startDate.Date;

                    currentProject = 1;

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

                    return true;
                }
            }
        }


        private void LoadRequirements()
        {
            CheckProgress.Items.Clear();

            int fileNo;

            if (!TryGetFileNo(
                out fileNo))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            int currentProject;

            if (!TryGetCurrentProject(
                out currentProject))
            {
                LabProgress.Text =
                    "تعذر تحديد بيانات مشروعك.";

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            T.TeamID
                        FROM Intern I

                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID

                        WHERE I.FileNo = @FileNo
                          AND T.IsArchived = 0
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
                    LoadIndividualRequirements(
                        con,
                        fileNo,
                        currentProject);

                    return;
                }

                int teamID;

                if (!int.TryParse(
                    teamResult.ToString(),
                    out teamID) ||
                    teamID <= 0)
                {
                    LabProgress.Text =
                        "بيانات الفريق غير صحيحة.";

                    return;
                }

                LoadTeamRequirements(
                    con,
                    fileNo,
                    teamID,
                    currentProject);
            }
        }


        private void LoadIndividualRequirements(
            SqlConnection con,
            int fileNo,
            int currentProject)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT
                        R.RequirementID,
                        R.RequirementName,

                        ISNULL(
                            IR.IsCompleted,
                            0
                        ) AS IsCompleted

                    FROM Requirements R

                    LEFT JOIN InternRequirement IR
                        ON R.RequirementID =
                           IR.RequirementID

                        AND IR.FileNo =
                            @FileNo

                    WHERE R.ProjectNumber =
                          @ProjectNumber

                    ORDER BY R.RequirementID
                    ",
                    con);

            cmd.Parameters.AddWithValue(
                "@FileNo",
                fileNo);

            cmd.Parameters.AddWithValue(
                "@ProjectNumber",
                currentProject);

            using (SqlDataReader reader =
                   cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ListItem item =
                        new ListItem();

                    item.Text =
                        reader["RequirementName"]
                            .ToString();

                    item.Value =
                        reader["RequirementID"]
                            .ToString();

                    int completed;

                    if (!int.TryParse(
                        reader["IsCompleted"]
                            .ToString(),
                        out completed))
                    {
                        completed = 0;
                    }

                    item.Selected =
                        completed == 1;

                    item.Enabled = true;

                    CheckProgress.Items.Add(
                        item);
                }
            }
        }


        private void LoadTeamRequirements(
            SqlConnection con,
            int fileNo,
            int teamID,
            int currentProject)
        {
            SqlCommand cmd =
                new SqlCommand(
                    @"
                    SELECT
                        R.RequirementID,
                        R.RequirementName,

                        ISNULL(
                            MyIR.IsCompleted,
                            0
                        ) AS MyIsCompleted,

                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1

                                FROM InternRequirement OtherIR

                                INNER JOIN Intern OtherIntern
                                    ON OtherIntern.FileNo =
                                       OtherIR.FileNo

                                WHERE OtherIntern.TeamID =
                                      @TeamID

                                  AND OtherIR.RequirementID =
                                      R.RequirementID

                                  AND OtherIR.FileNo <>
                                      @FileNo

                                  AND OtherIR.IsCompleted = 1
                            )
                            THEN 1
                            ELSE 0
                        END AS OtherIsCompleted

                    FROM Requirements R

                    LEFT JOIN InternRequirement MyIR
                        ON R.RequirementID =
                           MyIR.RequirementID

                        AND MyIR.FileNo =
                            @FileNo

                    WHERE R.ProjectNumber =
                          @ProjectNumber

                    ORDER BY R.RequirementID
                    ",
                    con);

            cmd.Parameters.AddWithValue(
                "@FileNo",
                fileNo);

            cmd.Parameters.AddWithValue(
                "@TeamID",
                teamID);

            cmd.Parameters.AddWithValue(
                "@ProjectNumber",
                currentProject);

            using (SqlDataReader reader =
                   cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ListItem item =
                        new ListItem();

                    item.Text =
                        reader["RequirementName"]
                            .ToString();

                    item.Value =
                        reader["RequirementID"]
                            .ToString();

                    int myCompletedValue;
                    int otherCompletedValue;

                    if (!int.TryParse(
                        reader["MyIsCompleted"]
                            .ToString(),
                        out myCompletedValue))
                    {
                        myCompletedValue = 0;
                    }

                    if (!int.TryParse(
                        reader["OtherIsCompleted"]
                            .ToString(),
                        out otherCompletedValue))
                    {
                        otherCompletedValue = 0;
                    }

                    bool myCompleted =
                        myCompletedValue == 1;

                    bool otherCompleted =
                        otherCompletedValue == 1;

                    if (myCompleted)
                    {
                        item.Selected = true;
                        item.Enabled = true;
                    }
                    else if (otherCompleted)
                    {
                        item.Selected = true;
                        item.Enabled = false;
                    }
                    else
                    {
                        item.Selected = false;
                        item.Enabled = true;
                    }

                    CheckProgress.Items.Add(
                        item);
                }
            }
        }


        private void LoadProgress()
        {
            int fileNo;

            if (!TryGetFileNo(
                out fileNo))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            int currentProject;

            if (!TryGetCurrentProject(
                out currentProject))
            {
                LabProgress.Text =
                    "تعذر تحديد بيانات مشروعك.";

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            T.TeamID
                        FROM Intern I

                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID

                        WHERE I.FileNo = @FileNo
                          AND T.IsArchived = 0
                        ",
                        con);

                teamCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                object teamResult =
                    teamCmd.ExecuteScalar();

                SqlCommand totalCmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Requirements
                        WHERE ProjectNumber =
                              @ProjectNumber
                        ",
                        con);

                totalCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);

                int totalRequirements =
                    Convert.ToInt32(
                        totalCmd.ExecuteScalar());

                int completedRequirements = 0;


                if (teamResult == null ||
                    teamResult == DBNull.Value)
                {
                    SqlCommand completedCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                COUNT(DISTINCT
                                      IR.RequirementID)

                            FROM InternRequirement IR

                            INNER JOIN Requirements R
                                ON R.RequirementID =
                                   IR.RequirementID

                            WHERE IR.FileNo =
                                  @FileNo

                              AND IR.IsCompleted = 1

                              AND R.ProjectNumber =
                                  @ProjectNumber
                            ",
                            con);

                    completedCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    completedCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    completedRequirements =
                        Convert.ToInt32(
                            completedCmd.ExecuteScalar());
                }


                else
                {
                    int teamID;

                    if (!int.TryParse(
                        teamResult.ToString(),
                        out teamID) ||
                        teamID <= 0)
                    {
                        LabProgress.Text =
                            "بيانات الفريق غير صحيحة.";

                        return;
                    }

                    SqlCommand completedCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                COUNT(DISTINCT
                                      IR.RequirementID)

                            FROM InternRequirement IR

                            INNER JOIN Intern I
                                ON I.FileNo =
                                   IR.FileNo

                            INNER JOIN Requirements R
                                ON R.RequirementID =
                                   IR.RequirementID

                            INNER JOIN Teams T
                                ON I.TeamID =
                                   T.TeamID

                            WHERE I.TeamID =
                                  @TeamID

                              AND T.IsArchived = 0

                              AND IR.IsCompleted = 1

                              AND R.ProjectNumber =
                                  @ProjectNumber
                            ",
                            con);

                    completedCmd.Parameters.AddWithValue(
                        "@TeamID",
                        teamID);

                    completedCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    completedRequirements =
                        Convert.ToInt32(
                            completedCmd.ExecuteScalar());
                }


                if (completedRequirements < 0)
                {
                    completedRequirements = 0;
                }

                if (completedRequirements >
                    totalRequirements)
                {
                    completedRequirements =
                        totalRequirements;
                }

                decimal percentage = 0;

                if (totalRequirements > 0)
                {
                    percentage =
                        ((decimal)completedRequirements /
                         totalRequirements) *
                        100;
                }

                LabProgress.Text =
                    "نسبة الإنجاز: " +
                    percentage.ToString("0") +
                    "% (" +
                    completedRequirements +
                    " من " +
                    totalRequirements +
                    ")";
            }
        }


        protected void ButUpdatedProgress_Click(
            object sender,
            EventArgs e)
        {
            int fileNo;

            if (!TryGetFileNo(
                out fileNo))
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            int currentProject;

            if (!TryGetCurrentProject(
                out currentProject))
            {
                LabProgress.Text =
                    "تعذر تحديد مشروعك الحالي.";

                return;
            }

            int updatedCount = 0;

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand teamCmd =
                    new SqlCommand(
                        @"
                        SELECT
                            T.TeamID
                        FROM Intern I

                        INNER JOIN Teams T
                            ON I.TeamID = T.TeamID

                        WHERE I.FileNo = @FileNo
                          AND T.IsArchived = 0
                        ",
                        con);

                teamCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);

                object activeTeamResult =
                    teamCmd.ExecuteScalar();

                bool isActiveTeamMember =
                    activeTeamResult != null &&
                    activeTeamResult != DBNull.Value;

                int activeTeamID = 0;

                if (isActiveTeamMember)
                {
                    int.TryParse(
                        activeTeamResult.ToString(),
                        out activeTeamID);
                }

                foreach (ListItem item
                         in CheckProgress.Items)
                {
                    if (!item.Enabled)
                    {
                        continue;
                    }

                    int requirementID;

                    if (!int.TryParse(
                        item.Value,
                        out requirementID) ||
                        requirementID <= 0)
                    {
                        continue;
                    }


                    SqlCommand validRequirementCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Requirements
                            WHERE RequirementID =
                                  @RequirementID

                              AND ProjectNumber =
                                  @ProjectNumber
                            ",
                            con);

                    validRequirementCmd.Parameters.AddWithValue(
                        "@RequirementID",
                        requirementID);

                    validRequirementCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);

                    int validRequirement =
                        Convert.ToInt32(
                            validRequirementCmd
                                .ExecuteScalar());

                    if (validRequirement == 0)
                    {
                        continue;
                    }

                    int isCompleted =
                        item.Selected ? 1 : 0;

                    if (isActiveTeamMember)
                    {
                        SqlCommand verifyTeamCmd =
                            new SqlCommand(
                                @"
                                SELECT COUNT(*)
                                FROM Intern I

                                INNER JOIN Teams T
                                    ON I.TeamID =
                                       T.TeamID

                                WHERE I.FileNo = @FileNo

                                  AND I.TeamID =
                                      @TeamID

                                  AND T.IsArchived = 0
                                ",
                                con);

                        verifyTeamCmd.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        verifyTeamCmd.Parameters.AddWithValue(
                            "@TeamID",
                            activeTeamID);

                        int verified =
                            Convert.ToInt32(
                                verifyTeamCmd.ExecuteScalar());

                        if (verified != 1)
                        {
                            continue;
                        }
                    }

                    SqlCommand checkCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM InternRequirement

                            WHERE FileNo =
                                  @FileNo

                              AND RequirementID =
                                  @RequirementID
                            ",
                            con);

                    checkCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    checkCmd.Parameters.AddWithValue(
                        "@RequirementID",
                        requirementID);

                    int exists =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        SqlCommand updateCmd =
                            new SqlCommand(
                                @"
                                UPDATE InternRequirement

                                SET
                                    IsCompleted =
                                        @IsCompleted,

                                    CompletedDate =
                                        CASE
                                            WHEN @IsCompleted = 1
                                            THEN GETDATE()
                                            ELSE NULL
                                        END

                                WHERE FileNo =
                                      @FileNo

                                  AND RequirementID =
                                      @RequirementID
                                ",
                                con);

                        updateCmd.Parameters.AddWithValue(
                            "@IsCompleted",
                            isCompleted);

                        updateCmd.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        updateCmd.Parameters.AddWithValue(
                            "@RequirementID",
                            requirementID);

                        updateCmd.ExecuteNonQuery();

                        updatedCount++;
                    }


                    else
                    {
                        if (isCompleted == 0)
                        {
                            continue;
                        }

                        SqlCommand insertCmd =
                            new SqlCommand(
                                @"
                                INSERT INTO InternRequirement
                                (
                                    FileNo,
                                    RequirementID,
                                    IsCompleted,
                                    CompletedDate
                                )
                                VALUES
                                (
                                    @FileNo,
                                    @RequirementID,
                                    1,
                                    GETDATE()
                                )
                                ",
                                con);

                        insertCmd.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        insertCmd.Parameters.AddWithValue(
                            "@RequirementID",
                            requirementID);

                        insertCmd.ExecuteNonQuery();

                        updatedCount++;
                    }
                }
            }

            LabProgress.ForeColor =
                System.Drawing.Color.Green;

            if (updatedCount > 0)
            {
                Response.Redirect(
                    "~/trainingWeb/Intern/Home.aspx",
                    false);

                Context.ApplicationInstance.CompleteRequest();

                return;
            }
            else
            {
                LabProgress.ForeColor =
                    System.Drawing.Color.Red;

                LabProgress.Text =
                    "لا توجد تغييرات.";
            }
        }
    }
}