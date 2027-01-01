using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using tuqa13724App.trainingWeb.Helpers;
using System.Collections.Generic;

namespace tuqa13724App.trainingWeb.Supervisor
{
    public partial class SupervisorProjects : Page
    {
        private readonly string cs =
            ConfigurationManager
                .ConnectionStrings["tuqa13724"]
                .ConnectionString;

        private const int MaxNotesLength = 1000;


        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (Session["SupervisorID"] == null)
            {
                Response.Redirect(
                    "~/trainingWeb/login.aspx");

                return;
            }

            if (!IsPostBack)
            {
                GridProjects.Visible = false;

                LabProjectCount.Text = "0";

                ButDownloadAllProjects.Visible = false;

                ButDownloadUngradedProjects.Visible = false;
            }
        }

        private const int MaxTextLength = 100;

        private const int MaxRequirementDescriptionLength = 500;

        protected void ButShowAllProjects_Click(
            object sender,
            EventArgs e)
        {
            LoadAllProjects();

            ButDownloadAllProjects.Visible =
                GridProjects.Rows.Count > 0;

            ButDownloadUngradedProjects.Visible =
                GridProjects.Rows.Count > 0;

            if (GridProjects.Rows.Count == 0)
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "لا توجد مشاريع نشطة.";

                return;
            }

            LabProjectMessage.CssClass =
                "success-message";

            LabProjectMessage.Text =
                "عُرضت جميع المشاريع النشطة.";
        }



        private void LoadAllProjects()
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            P.ProjectID,

                            CASE
                                WHEN I.TeamID IS NULL
                                    THEN CAST(
                                        P.FileNo AS VARCHAR(20))
                                ELSE
                                    (
                                        SELECT STRING_AGG(
                                            CAST(
                                                M.FileNo
                                                AS VARCHAR(20)),
                                            ', '
                                        )
                                        FROM Intern M
                                        WHERE
                                            M.TeamID =
                                            I.TeamID
                                          AND M.Status = 1
                                    )
                            END AS FileNo,

                            P.ProjectTitle,
                            P.ProjectDescription,
                            P.SubmissionFile,
                            P.ProjectNumber,
                            P.Grade,
                            P.FullGrade,
                            P.Notes,
                            P.Status,
                            P.UploadDate,

                            I.TeamID,

                            I.FirstName + ' ' +
                            I.SecondName + ' ' +
                            I.ThirdName + ' ' +
                            I.LastName AS InternName,

                            T.TeamName,
                            T.LeaderFileNo

                        FROM Projects P

                        INNER JOIN Intern I
                            ON P.FileNo = I.FileNo

                        LEFT JOIN Teams T
                            ON I.TeamID = T.TeamID

                        WHERE
                            P.IsArchived = 0
                            AND I.Status = 1

                        ORDER BY
                            P.ProjectID
                        ",
                        con);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                GridProjects.DataSource =
                    table;

                GridProjects.DataBind();

                GridProjects.Visible =
                    table.Rows.Count > 0;

                LabProjectCount.Text =
                    table.Rows.Count.ToString();
            }
        }

        protected void GridProjects_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            GridProjects.EditIndex =
                e.NewEditIndex;

            LoadAllProjects();
        }

        protected void GridProjects_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            GridProjects.EditIndex = -1;

            LoadAllProjects();
        }


        protected void GridProjects_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int projectID;

            try
            {
                projectID =
                    Convert.ToInt32(
                        GridProjects
                            .DataKeys[e.RowIndex]
                            .Value);
            }
            catch
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "رقم المشروع غير صحيح.";

                return;
            }


            GridViewRow row =
                GridProjects.Rows[e.RowIndex];


            TextBox gradeBox =
                row.FindControl(
                    "TextProjectGrade")
                as TextBox;


            TextBox notesBox =
                row.FindControl(
                    "TextProjectNotes")
                as TextBox;


            if (gradeBox == null ||
                notesBox == null)
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "تعذرت قراءة بيانات التقييم.";

                return;
            }


            string notes =
                notesBox.Text.Trim();


            if (notes.Length >
                MaxNotesLength)
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "الملاحظات يجب ألا تتجاوز 1000 حرف.";

                return;
            }


            decimal grade;


            if (!decimal.TryParse(
                gradeBox.Text.Trim(),
                out grade))
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "الدرجة يجب أن تكون رقمًا صحيحًا أو عشريًا.";

                return;
            }


            if (grade < 0)
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "الدرجة لا يمكن أن تكون سالبة.";

                return;
            }


            string projectTitle = "";

            decimal fullGrade = 0;

            int? teamID = null;

            string ownerEmail = "";

            int ownerFileNo = 0;



            List<Tuple<int, string>> pendingEmails =
                new List<Tuple<int, string>>();


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlTransaction transaction =
                    con.BeginTransaction();


                try
                {

                    SqlCommand infoCmd =
                        new SqlCommand(
                            @"
                    SELECT
                        P.ProjectTitle,
                        P.FullGrade,
                        P.FileNo,
                        P.IsArchived,

                        I.TeamID,
                        I.Email,
                        I.Status AS InternStatus

                    FROM Projects P

                    INNER JOIN Intern I
                        ON P.FileNo = I.FileNo

                    WHERE
                        P.ProjectID = @ProjectID
                    ",
                            con,
                            transaction);


                    infoCmd.Parameters.AddWithValue(
                        "@ProjectID",
                        projectID);


                    using (SqlDataReader reader =
                           infoCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "لم يُعثر على المشروع.");
                        }


                        if (reader["IsArchived"] !=
                            DBNull.Value &&
                            Convert.ToBoolean(
                                reader["IsArchived"]))
                        {
                            throw new Exception(
                                "لا يمكن تقييم مشروع مؤرشف.");
                        }


                        if (reader["InternStatus"] ==
                            DBNull.Value ||
                            Convert.ToInt32(
                                reader["InternStatus"]) != 1)
                        {
                            throw new Exception(
                                "لا يمكن تقييم مشروع متدرب غير نشط.");
                        }


                        projectTitle =
                            reader["ProjectTitle"] ==
                            DBNull.Value
                                ? ""
                                : reader["ProjectTitle"]
                                    .ToString();


                        fullGrade =
                            Convert.ToDecimal(
                                reader["FullGrade"]);


                        ownerFileNo =
                            Convert.ToInt32(
                                reader["FileNo"]);


                        ownerEmail =
                            reader["Email"] ==
                            DBNull.Value
                                ? ""
                                : reader["Email"]
                                    .ToString();


                        if (reader["TeamID"] !=
                            DBNull.Value)
                        {
                            teamID =
                                Convert.ToInt32(
                                    reader["TeamID"]);
                        }
                    }



                    if (grade > fullGrade)
                    {
                        throw new Exception(
                            "الدرجة لا يمكن أن تتجاوز " +
                            fullGrade +
                            ".");
                    }

                    SqlCommand updateCmd =
                        new SqlCommand(
                            @"
                    UPDATE Projects

                    SET
                        Grade = @Grade,
                        Notes = @Notes,
                        Status = 1

                    WHERE
                        ProjectID = @ProjectID
                        AND IsArchived = 0
                    ",
                            con,
                            transaction);


                    updateCmd.Parameters.AddWithValue(
                        "@Grade",
                        grade);


                    updateCmd.Parameters.AddWithValue(
                        "@Notes",
                        string.IsNullOrWhiteSpace(notes)
                            ? (object)DBNull.Value
                            : notes);


                    updateCmd.Parameters.AddWithValue(
                        "@ProjectID",
                        projectID);


                    if (updateCmd.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "لم يُحدَّث التقييم.");
                    }



                    string projectLink =
                        Request.Url.GetLeftPart(
                            UriPartial.Authority)
                        +
                        ResolveUrl(
                            "~/trainingWeb/Intern/MyProject.aspx");


                    string gradeMessage =
                        "قُيّم مشروعك " +
                        "<strong>" +
                        HttpUtility.HtmlEncode(
                            projectTitle) +
                        "</strong>." +
                        "<br /><br />" +
                        "الدرجة: " +
                        grade +
                        " / " +
                        fullGrade +
                        "<br /><br />" +
                        "اضغط على الرابط التالي لقراءة التقييم والملاحظات:" +
                        "<br />" +
                        "<a href=\"" +
                        projectLink +
                        "\">قراءة التقييم</a>";


                    if (!teamID.HasValue)
                    {
                        int notificationID =
                            NotificationHelper
                                .CreateNotificationRecord(
                                    con,
                                    transaction,
                                    ownerFileNo,
                                    "قُيّم المشروع",
                                    gradeMessage,
                                    "ProjectGraded");


                        if (!string.IsNullOrWhiteSpace(
                            ownerEmail))
                        {
                            pendingEmails.Add(
                                new Tuple<int, string>(
                                    notificationID,
                                    ownerEmail));
                        }
                    }

                    else
                    {
                        SqlCommand membersCmd =
                            new SqlCommand(
                                @"
                        SELECT
                            FileNo,
                            Email

                        FROM Intern

                        WHERE
                            TeamID = @TeamID
                            AND Status = 1
                        ",
                                con,
                                transaction);


                        membersCmd.Parameters.AddWithValue(
                            "@TeamID",
                            teamID.Value);


                        List<Tuple<int, string>>
                            members =
                            new List<Tuple<int, string>>();


                        using (
                            SqlDataReader reader =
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


                        foreach (
                            Tuple<int, string> member
                            in members)
                        {
                            int notificationID =
                                NotificationHelper
                                    .CreateNotificationRecord(
                                        con,
                                        transaction,
                                        member.Item1,
                                        "قُيّم المشروع",
                                        gradeMessage,
                                        "ProjectGraded");



                            if (!string.IsNullOrWhiteSpace(
                                member.Item2))
                            {
                                pendingEmails.Add(
                                    new Tuple<int, string>(
                                        notificationID,
                                        member.Item2));
                            }
                        }
                    }


                    transaction.Commit();

                    GridProjects.EditIndex = -1;

                    LoadAllProjects();


                    LabProjectMessage.CssClass =
                        "success-message";

                    LabProjectMessage.Text =
                        " حُفظ تقييم المشروع !.";


                    foreach (
                        Tuple<int, string> email
                        in pendingEmails)
                    {
                        try
                        {
                            NotificationHelper
                                .SendNotificationEmail(
                                    cs,
                                    email.Item1,
                                    email.Item2);
                        }
                        catch
                        {
                           
                        }
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }


                    LabProjectMessage.CssClass =
                        "validation-message";

                    LabProjectMessage.Text =
                        "تعذر حفظ تقييم المشروع: " +
                        ex.Message;
                }
            }
        }


        protected void ButDeleteProject_Click(
            object sender,
            EventArgs e)
        {
            Button button =
                sender as Button;


            if (button == null)
                return;


            int projectID;


            if (!int.TryParse(
                button.CommandArgument,
                out projectID) ||
                projectID <= 0)
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "رقم المشروع غير صحيح.";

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
                    string submissionFile = "";


                    SqlCommand infoCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                SubmissionFile,
                                IsArchived

                            FROM Projects

                            WHERE
                                ProjectID = @ProjectID
                            ",
                            con,
                            transaction);


                    infoCmd.Parameters.AddWithValue(
                        "@ProjectID",
                        projectID);


                    using (SqlDataReader reader =
                           infoCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "لم يُعثر على المشروع.");
                        }


                        if (reader["IsArchived"] !=
                            DBNull.Value &&
                            Convert.ToBoolean(
                                reader["IsArchived"]))
                        {
                            throw new Exception(
                                "لا يمكن حذف مشروع مؤرشف.");
                        }


                        submissionFile =
                            reader["SubmissionFile"] ==
                            DBNull.Value
                                ? ""
                                : reader["SubmissionFile"]
                                    .ToString();
                    }


                    SqlCommand deleteCmd =
                        new SqlCommand(
                            @"
                            DELETE FROM Projects

                            WHERE
                                ProjectID = @ProjectID
                                AND IsArchived = 0
                            ",
                            con,
                            transaction);


                    deleteCmd.Parameters.AddWithValue(
                        "@ProjectID",
                        projectID);


                    int deleted =
                        deleteCmd.ExecuteNonQuery();


                    if (deleted != 1)
                    {
                        throw new Exception(
                            "لم يُحذف المشروع.");
                    }


                    transaction.Commit();


                    if (!string.IsNullOrWhiteSpace(
                        submissionFile))
                    {
                        string safeFileName =
                            Path.GetFileName(
                                submissionFile);


                        string fullPath =
                            Server.MapPath(
                                "~/ProjectFiles/" +
                                safeFileName);


                        if (File.Exists(
                            fullPath))
                        {
                            try
                            {
                                File.Delete(
                                    fullPath);
                            }
                            catch
                            {
                            }
                        }
                    }


                    GridProjects.EditIndex = -1;

                    LoadAllProjects();


                    LabProjectCount.Text =
                        GridProjects.Rows.Count
                        .ToString();


                    LabProjectMessage.CssClass =
                        "success-message";

                    LabProjectMessage.Text =
                        "حُذف المشروع بنجاح.";
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }


                    LabProjectMessage.CssClass =
                        "validation-message";

                    LabProjectMessage.Text =
                        "تعذر حذف المشروع: " +
                        ex.Message;
                }
            }
        }
        protected void ButDownloadProject_Click(
            object sender,
            EventArgs e)
        {
            LinkButton button =
                sender as LinkButton;

            if (button == null)
                return;


            string fileName =
                button.CommandArgument;


            if (string.IsNullOrWhiteSpace(
                fileName))
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "لا يوجد ملف مرفوع لهذا المشروع.";

                return;
            }


            string safeFileName =
                Path.GetFileName(
                    fileName);


            if (string.IsNullOrWhiteSpace(
                safeFileName))
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "اسم الملف غير صالح.";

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
                        FROM Projects P

                        INNER JOIN Intern I
                            ON P.FileNo = I.FileNo

                        WHERE
                            P.SubmissionFile = @FileName
                            AND P.IsArchived = 0
                            AND I.Status = 1
                        ",
                        con);


                checkCmd.Parameters.AddWithValue(
                    "@FileName",
                    safeFileName);


                int valid =
                    Convert.ToInt32(
                        checkCmd.ExecuteScalar());


                if (valid == 0)
                {
                    LabProjectMessage.CssClass =
                        "validation-message";

                    LabProjectMessage.Text =
                        "لا يمكن تنزيل ملف مشروع مؤرشف .";

                    return;
                }
            }


            string fullPath =
                Server.MapPath(
                    "~/ProjectFiles/" +
                    safeFileName);


            if (!File.Exists(
                fullPath))
            {
                LabProjectMessage.CssClass =
                    "validation-message";

                LabProjectMessage.Text =
                    "الملف غير موجود .";

                return;
            }


            Response.Clear();

            Response.Buffer = true;

            Response.ContentType =
                MimeMapping.GetMimeMapping(
                    safeFileName);

            Response.AddHeader(
                "Content-Length",
                new FileInfo(fullPath)
                    .Length
                    .ToString());

            Response.AddHeader(
                "Content-Disposition",
                "attachment; filename=\"" +
                safeFileName +
                "\"");

            Response.TransmitFile(
                fullPath);

            HttpContext.Current
                .ApplicationInstance
                .CompleteRequest();
        }


        protected void ButDownloadAllProjects_Click(
            object sender,
            EventArgs e)
        {
            DownloadProjectFilesAsZip(
                false);
        }
        protected void ButDownloadUngradedProjects_Click(
            object sender,
            EventArgs e)
        {
            DownloadProjectFilesAsZip(
                true);
        }



        private void DownloadProjectFilesAsZip(
    bool ungradedOnly)
        {
            DataTable table =
                new DataTable();

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                string query =
                    @"
            SELECT
                P.ProjectID,
                P.SubmissionFile,
                P.ProjectTitle,
                P.Status

            FROM Projects P

            INNER JOIN Intern I
                ON P.FileNo = I.FileNo

            WHERE
                P.SubmissionFile IS NOT NULL

                AND LTRIM(RTRIM(
                    P.SubmissionFile)) <> ''

                AND P.IsArchived = 0

                AND I.Status = 1
            ";

                if (ungradedOnly)
                {
                    query +=
                        @"
                AND P.Status = 0
                ";
                }


                query +=
                    @"
            ORDER BY P.ProjectID
            ";


                using (SqlCommand cmd =
                       new SqlCommand(
                           query,
                           con))
                {
                    SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd);


                    adapter.Fill(
                        table);
                }
            }

            if (table.Rows.Count == 0)
            {
                LabProjectMessage.ForeColor =
                    System.Drawing.Color.Red;

                LabProjectMessage.Text =
                    ungradedOnly
                        ? "لا توجد مشاريع نشطة غير مقيمة."
                        : "لا توجد ملفات مشاريع نشطة للتنزيل.";

                return;
            }

            using (MemoryStream zipStream =
                   new MemoryStream())
            {
                using (ZipArchive archive =
                       new ZipArchive(
                           zipStream,
                           ZipArchiveMode.Create,
                           true))
                {
                    foreach (DataRow row
                             in table.Rows)
                    {
                        string originalName =
                            row["SubmissionFile"]
                                .ToString()
                                .Trim();


                        string safeName =
                            Path.GetFileName(
                                originalName);


                        if (string.IsNullOrWhiteSpace(
                            safeName))
                        {
                            continue;
                        }


                        string physicalPath =
                            Server.MapPath(
                                "~/ProjectFiles/" +
                                safeName);


                        if (!File.Exists(
                            physicalPath))
                        {
                            continue;
                        }


                        int projectID =
                            Convert.ToInt32(
                                row["ProjectID"]);


                        string projectTitle =
                            row["ProjectTitle"] ==
                            DBNull.Value
                                ? "Project"
                                : row["ProjectTitle"]
                                    .ToString()
                                    .Trim();


                        if (string.IsNullOrWhiteSpace(
                            projectTitle))
                        {
                            projectTitle =
                                "Project";
                        }


                        foreach (
                            char invalidChar
                            in Path.GetInvalidFileNameChars())
                        {
                            projectTitle =
                                projectTitle.Replace(
                                    invalidChar,
                                    '_');
                        }

                        string zipEntryName =
                            "Project_" +
                            projectID +
                            "_" +
                            projectTitle +
                            "_" +
                            safeName;

                        ZipArchiveEntry entry =
                            archive.CreateEntry(
                                zipEntryName,
                                CompressionLevel.Fastest);


                        using (Stream output =
                               entry.Open())
                        {
                            using (FileStream input =
                                   new FileStream(
                                       physicalPath,
                                       FileMode.Open,
                                       FileAccess.Read,
                                       FileShare.Read))
                            {
                                input.CopyTo(
                                    output);
                            }
                        }
                    }
                }


                byte[] zipBytes =
                    zipStream.ToArray();


                if (zipBytes.Length == 0)
                {
                    LabProjectMessage.ForeColor =
                        System.Drawing.Color.Red;

                    LabProjectMessage.Text =
                        "تعذر إنشاء ملف ZIP.";

                    return;
                }

                string downloadFileName =
                    ungradedOnly
                        ? "Active_UngradedProjects.zip"
                        : "Active_AllProjects.zip";


                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();

                Response.Buffer = true;
                Response.BufferOutput = true;

                Response.ContentType =
                    "application/zip";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=\"" +
                    downloadFileName +
                    "\"");

                Response.AddHeader(
                    "Content-Length",
                    zipBytes.Length.ToString());

                Response.BinaryWrite(
                    zipBytes);

                Response.Flush();


                Response.End();
            }
        }


        private bool IsValidProjectNumber(
            int projectNumber)
        {
            return
                projectNumber == 1 ||
                projectNumber == 2 ||
                projectNumber == 3;
        }


        private bool IsValidPositionText(
            string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            if (text.Length > MaxTextLength)
            {
                return false;
            }

            return true;
        }

        private bool IsPositiveId(
            int id)
        {
            return id > 0;
        }

        protected void RadioProjectNumber_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LabRequirementMessage.Text = "";

            TextRequirementName.Text = "";
            TextRequirementDescription.Text = "";

            int projectNumber;

            if (!int.TryParse(
                RadioProjectNumber.SelectedValue,
                out projectNumber) ||
                !IsValidProjectNumber(
                    projectNumber))
            {
                GridRequirements.Visible =
                    false;

                LabRequirementMessage.Text =
                    "اختر رقم مشروع صحيح.";

                return;
            }

            LoadRequirements();
        }


        private void LoadRequirements()
        {
            if (string.IsNullOrEmpty(
                RadioProjectNumber.SelectedValue))
            {
                GridRequirements.Visible =
                    false;

                return;
            }


            int projectNumber;

            if (!int.TryParse(
                RadioProjectNumber.SelectedValue,
                out projectNumber) ||
                !IsValidProjectNumber(
                    projectNumber))
            {
                GridRequirements.Visible =
                    false;

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                SELECT
                    RequirementID,
                    RequirementName,
                    RequirementDescription
                FROM Requirements
                WHERE ProjectNumber =
                      @ProjectNumber
                ORDER BY RequirementID
                ",
                        con);

                cmd.Parameters.Add(
                    "@ProjectNumber",
                    SqlDbType.Int).Value =
                    projectNumber;


                DataTable table =
                    new DataTable();

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }


                GridRequirements.DataSource =
                    table;

                GridRequirements.DataBind();

                GridRequirements.Visible =
                    true;
            }
        }

        protected void ButAddRequirement_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("Requirement");

            LabRequirementMessage.Text = "";

            int projectNumber;

            if (!int.TryParse(
                RadioProjectNumber.SelectedValue,
                out projectNumber) ||
                !IsValidProjectNumber(
                    projectNumber))
            {
                LabRequirementMessage.Text =
                    "اختر رقم مشروع صحيح.";

                return;
            }


            string requirementName =
                TextRequirementName.Text.Trim();

            string requirementDescription =
                TextRequirementDescription.Text.Trim();


            if (string.IsNullOrWhiteSpace(
                requirementName))
            {
                LabRequirementMessage.Text =
                    "اسم المتطلب مطلوب.";

                return;
            }


            if (string.IsNullOrWhiteSpace(
                requirementDescription))
            {
                LabRequirementMessage.Text =
                    "وصف المتطلب مطلوب.";

                return;
            }


            if (!IsValidPositionText(
                requirementName))
            {
                LabRequirementMessage.Text =
                    "اسم المتطلب غير صحيح أو يتجاوز 100 حرف.";

                return;
            }


            if (requirementDescription.Length >
                MaxRequirementDescriptionLength)
            {
                LabRequirementMessage.Text =
                    "وصف المتطلب يجب ألا يتجاوز 500 حرف.";

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand duplicateCmd =
                    new SqlCommand(
                        @"
                SELECT COUNT(*)
                FROM Requirements
                WHERE RequirementName =
                      @RequirementName
                  AND ProjectNumber =
                      @ProjectNumber
                ",
                        con);


                duplicateCmd.Parameters.Add(
                    "@RequirementName",
                    SqlDbType.NVarChar,
                    MaxTextLength).Value =
                    requirementName;

                duplicateCmd.Parameters.Add(
                    "@ProjectNumber",
                    SqlDbType.Int).Value =
                    projectNumber;


                int duplicateCount =
                    Convert.ToInt32(
                        duplicateCmd.ExecuteScalar());


                if (duplicateCount > 0)
                {
                    LabRequirementMessage.Text =
                        "يوجد متطلب بنفس الاسم لهذا المشروع.";

                    return;
                }


                SqlCommand cmd =
                    new SqlCommand(
                        @"
                INSERT INTO Requirements
                (
                    RequirementName,
                    ProjectNumber,
                    RequirementDescription
                )
                VALUES
                (
                    @RequirementName,
                    @ProjectNumber,
                    @RequirementDescription
                )
                ",
                        con);


                cmd.Parameters.Add(
                    "@RequirementName",
                    SqlDbType.NVarChar,
                    MaxTextLength).Value =
                    requirementName;

                cmd.Parameters.Add(
                    "@ProjectNumber",
                    SqlDbType.Int).Value =
                    projectNumber;

                cmd.Parameters.Add(
                    "@RequirementDescription",
                    SqlDbType.NVarChar,
                    MaxRequirementDescriptionLength)
                    .Value =
                    requirementDescription;


                cmd.ExecuteNonQuery();
            }


            TextRequirementName.Text = "";
            TextRequirementDescription.Text = "";

            LabRequirementMessage.ForeColor =
                System.Drawing.Color.Green;

            LabRequirementMessage.Text =
                "أُضيف المتطلب!.";

            LoadRequirements();
        }


        protected void GridRequirements_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            GridRequirements.EditIndex =
                e.NewEditIndex;

            LoadRequirements();
        }

        protected void GridRequirements_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            GridRequirements.EditIndex = -1;

            LoadRequirements();
        }
        protected void GridRequirements_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            Page.Validate("RequirementEdit");

            if (!Page.IsValid)
            {
                return;
            }
            int requirementID;

            try
            {
                requirementID =
                    Convert.ToInt32(
                        GridRequirements
                            .DataKeys[e.RowIndex]
                            .Value);
            }
            catch
            {
                LabRequirementMessage.Text =
                    "رقم المتطلب غير صحيح.";

                return;
            }


            GridViewRow row =
                GridRequirements.Rows[e.RowIndex];


            TextBox textName =
                row.FindControl(
                    "TextRequirementEditName")
                as TextBox;


            TextBox textDescription =
                row.FindControl(
                    "TextRequirementEditDescription")
                as TextBox;


            if (textName == null ||
                textDescription == null)
            {
                LabRequirementMessage.Text =
                    "تعذر قراءة بيانات المتطلب.";

                return;
            }


            string requirementName =
                textName.Text.Trim();

            string requirementDescription =
                textDescription.Text.Trim();


            if (string.IsNullOrWhiteSpace(
                requirementName))
            {
                LabRequirementMessage.Text =
                    "اسم المتطلب مطلوب.";

                return;
            }


            if (string.IsNullOrWhiteSpace(
                requirementDescription))
            {
                LabRequirementMessage.Text =
                    "وصف المتطلب مطلوب.";

                return;
            }


            if (!IsValidPositionText(
                requirementName))
            {
                LabRequirementMessage.Text =
                    "اسم المتطلب غير صحيح أو يتجاوز 100 حرف.";

                return;
            }


            if (requirementDescription.Length >
                MaxRequirementDescriptionLength)
            {
                LabRequirementMessage.Text =
                    "وصف المتطلب يجب ألا يتجاوز 500 حرف.";

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand projectCmd =
                    new SqlCommand(
                        @"
                SELECT ProjectNumber
                FROM Requirements
                WHERE RequirementID =
                      @RequirementID
                ",
                        con);


                projectCmd.Parameters.Add(
                    "@RequirementID",
                    SqlDbType.Int).Value =
                    requirementID;


                object projectResult =
                    projectCmd.ExecuteScalar();


                if (projectResult == null ||
                    projectResult == DBNull.Value)
                {
                    LabRequirementMessage.Text =
                        "لم يُعثر على المتطلب.";

                    return;
                }


                int projectNumber =
                    Convert.ToInt32(projectResult);


                SqlCommand duplicateCmd =
                    new SqlCommand(
                        @"
                SELECT COUNT(*)
                FROM Requirements
                WHERE RequirementName =
                      @RequirementName
                  AND ProjectNumber =
                      @ProjectNumber
                  AND RequirementID <>
                      @RequirementID
                ",
                        con);


                duplicateCmd.Parameters.Add(
                    "@RequirementName",
                    SqlDbType.NVarChar,
                    MaxTextLength).Value =
                    requirementName;

                duplicateCmd.Parameters.Add(
                    "@ProjectNumber",
                    SqlDbType.Int).Value =
                    projectNumber;

                duplicateCmd.Parameters.Add(
                    "@RequirementID",
                    SqlDbType.Int).Value =
                    requirementID;


                int duplicateCount =
                    Convert.ToInt32(
                        duplicateCmd.ExecuteScalar());


                if (duplicateCount > 0)
                {
                    LabRequirementMessage.Text =
                        "يوجد متطلب آخر بنفس الاسم لهذا المشروع.";

                    return;
                }


                SqlCommand cmd =
                    new SqlCommand(
                        @"
                UPDATE Requirements
                SET
                    RequirementName =
                        @RequirementName,

                    RequirementDescription =
                        @RequirementDescription
                WHERE RequirementID =
                    @RequirementID
                ",
                        con);


                cmd.Parameters.Add(
                    "@RequirementName",
                    SqlDbType.NVarChar,
                    MaxTextLength).Value =
                    requirementName;

                cmd.Parameters.Add(
                    "@RequirementDescription",
                    SqlDbType.NVarChar,
                    MaxRequirementDescriptionLength)
                    .Value =
                    requirementDescription;

                cmd.Parameters.Add(
                    "@RequirementID",
                    SqlDbType.Int).Value =
                    requirementID;


                int affected =
                    cmd.ExecuteNonQuery();


                if (affected == 0)
                {
                    LabRequirementMessage.Text =
                        "لم يُعدَّل المتطلب.";

                    return;
                }
            }


            GridRequirements.EditIndex = -1;

            LabRequirementMessage.ForeColor =
                System.Drawing.Color.Green;

            LabRequirementMessage.Text =
                "عُدِّل المتطلب !.";

            LoadRequirements();
        }

        protected void ButDeleteRequirement_Click(
            object sender,
            EventArgs e)
        {
            Button button =
                sender as Button;

            if (button == null)
            {
                return;
            }


            int requirementID;

            if (!int.TryParse(
                button.CommandArgument,
                out requirementID) ||
                !IsPositiveId(requirementID))
            {
                LabRequirementMessage.Text =
                    "رقم المتطلب غير صحيح.";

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
                    SqlCommand deleteInternRequirements =
                        new SqlCommand(
                            @"
                    DELETE FROM InternRequirement
                    WHERE RequirementID =
                          @RequirementID
                    ",
                            con,
                            transaction);


                    deleteInternRequirements
                        .Parameters.Add(
                            "@RequirementID",
                            SqlDbType.Int).Value =
                        requirementID;

                    deleteInternRequirements
                        .ExecuteNonQuery();


                    SqlCommand deleteTeamRequirements =
                        new SqlCommand(
                            @"
                    DELETE FROM TeamRequirement
                    WHERE RequirementID =
                          @RequirementID
                    ",
                            con,
                            transaction);


                    deleteTeamRequirements
                        .Parameters.Add(
                            "@RequirementID",
                            SqlDbType.Int).Value =
                        requirementID;

                    deleteTeamRequirements
                        .ExecuteNonQuery();


                    SqlCommand deleteRequirement =
                        new SqlCommand(
                            @"
                    DELETE FROM Requirements
                    WHERE RequirementID =
                          @RequirementID
                    ",
                            con,
                            transaction);


                    deleteRequirement
                        .Parameters.Add(
                            "@RequirementID",
                            SqlDbType.Int).Value =
                        requirementID;


                    int deletedRows =
                        deleteRequirement
                            .ExecuteNonQuery();


                    if (deletedRows == 0)
                    {
                        throw new Exception(
                            "لم يُعثر على المتطلب.");
                    }


                    transaction.Commit();


                    LabRequirementMessage.ForeColor =
                        System.Drawing.Color.Green;

                    LabRequirementMessage.Text =
                        "حُذف المتطلب!.";

                    GridRequirements.EditIndex =
                        -1;

                    LoadRequirements();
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

                    LabRequirementMessage.ForeColor =
                        System.Drawing.Color.Red;

                    LabRequirementMessage.Text =
                        "تعذر حذف المتطلب.";
                }
            }
        }
    }
    
}
