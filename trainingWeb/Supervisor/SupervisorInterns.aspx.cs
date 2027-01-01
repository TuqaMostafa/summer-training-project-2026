using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Supervisor
{
    public partial class SupervisorInterns : Page
    {
        private readonly string cs =
            ConfigurationManager
                .ConnectionStrings["tuqa13724"]
                .ConnectionString;

        private const int MaxTextLength = 100;
        private const int MaxEmailLength = 100;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SupervisorID"] == null)
            {
                Response.Redirect("~/trainingWeb/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                GridInterns.Visible = false;
                LabInternCount.Text = "0";

                GridBatches.Visible = false;
                GridBatches.DataSource = null;
                GridBatches.DataBind();

                SetSearchValidationState();

                DropAddBatch.Items.Clear();

                DropAddBatch.Items.Add(
                    new ListItem(
                        "-- اختر المدة أولًا --",
                        ""));

                TextAddStartDate.Text = "";
            }
        }

        private void ShowSuccess(Label label, string message)
        {
            label.CssClass = "success-message";
            label.Text = message;
        }

        private void ShowError(Label label, string message)
        {
            label.CssClass = "validation-message";
            label.Text = message;
        }

        private bool IsValidName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim();

            if (value.Length < 1 ||
                value.Length > MaxTextLength)
                return false;

            return Regex.IsMatch(
                value,
                @"^[A-Za-z\u0600-\u06FF\s]+$");
        }

        private bool IsValidPositionText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim();

            if (value.Length < 1 ||
                value.Length > MaxTextLength)
                return false;

            return Regex.IsMatch(
                value,
                @"^[A-Za-z\u0600-\u06FF0-9\s\-_]+$");
        }

        private bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim();

            if (value.Length > MaxEmailLength)
                return false;

            return Regex.IsMatch(
                value,
                @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$");
        }

        private bool IsValidMobile(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(
                value.Trim(),
                @"^05[0-9]{8}$");
        }

        private bool IsValidDegree(int degree)
        {
            return degree == 0 || degree == 1;
        }

        private bool IsValidTrainType(int trainType)
        {
            return trainType == 0 || trainType == 1;
        }

        private bool IsValidTrainDuration(int duration)
        {
            return duration == 2 ||
                   duration == 3 ||
                   duration == 6;
        }

        private bool IsPositiveId(int id)
        {
            return id > 0;
        }

        private DateTime CalculateTrainEndDate(
            DateTime startDate,
            int durationMonths)
        {
            return startDate
                .Date
                .AddMonths(durationMonths);
        }

        private string BatchExportMode
        {
            get
            {
                return ViewState["BatchExportMode"] as string ?? "";
            }
            set
            {
                ViewState["BatchExportMode"] = value;
            }
        }

        protected void DropSearchCount_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            SetSearchValidationState();

            LabSearchMessage.Text = "";
        }

        private void SetSearchValidationState()
        {
            int count;

            if (!int.TryParse(
                DropSearchCount.SelectedValue,
                out count))
            {
                count = 0;
            }

            TextBox[] boxes =
            {
                TextSearchFileNo1,
                TextSearchFileNo2,
                TextSearchFileNo3,
                TextSearchFileNo4,
                TextSearchFileNo5
            };

            RequiredFieldValidator[] requiredValidators =
            {
                ReqSearchFileNo1,
                ReqSearchFileNo2,
                ReqSearchFileNo3,
                ReqSearchFileNo4,
                ReqSearchFileNo5
            };

            RegularExpressionValidator[] regexValidators =
            {
                RegSearchFileNo1,
                RegSearchFileNo2,
                RegSearchFileNo3,
                RegSearchFileNo4,
                RegSearchFileNo5
            };

            for (int i = 0; i < boxes.Length; i++)
            {
                bool active = i < count;

                boxes[i].Visible = active;

                requiredValidators[i].Enabled = active;
                regexValidators[i].Enabled = active;

                if (!active)
                {
                    boxes[i].Text = "";

                    requiredValidators[i].IsValid = true;
                    regexValidators[i].IsValid = true;
                }
            }
        }

        protected void ButSearchIntern_Click(
            object sender,
            EventArgs e)
        {
            SetSearchValidationState();

            Page.Validate("InternSearch");

            if (!Page.IsValid)
            {
                return;
            }

            List<int> fileNumbers =
                new List<int>();

            TextBox[] boxes =
            {
                TextSearchFileNo1,
                TextSearchFileNo2,
                TextSearchFileNo3,
                TextSearchFileNo4,
                TextSearchFileNo5
            };

            foreach (TextBox box in boxes)
            {
                if (!box.Visible)
                    continue;

                if (string.IsNullOrWhiteSpace(box.Text))
                {
                    LabSearchMessage.Text =
                        "أدخل جميع أرقام الملفات الظاهرة.";

                    return;
                }

                int fileNo;

                if (!int.TryParse(
                    box.Text.Trim(),
                    out fileNo) ||
                    !IsPositiveId(fileNo))
                {
                    LabSearchMessage.Text =
                        "رقم الملف يجب أن يكون رقمًا صحيحًا موجبًا.";

                    return;
                }

                if (!fileNumbers.Contains(fileNo))
                {
                    fileNumbers.Add(fileNo);
                }
            }

            if (fileNumbers.Count == 0)
            {
                LabSearchMessage.Text =
                    "أدخل رقم ملف واحد على الأقل.";

                return;
            }

            LoadInternsByFileNumbers(fileNumbers);
        }


        private void LoadInternsByFileNumbers(
            List<int> fileNumbers)
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                List<string> parameters =
                    new List<string>();

                for (int i = 0;
                     i < fileNumbers.Count;
                     i++)
                {
                    parameters.Add("@FileNo" + i);
                }

                string query = @"
                    SELECT
                        I.FileNo,
                        I.FirstName,
                        I.SecondName,
                        I.ThirdName,
                        I.LastName,
                        I.Mobile,
                        I.Email,
                        I.University,
                        I.Major,
                        I.TrainDuration,
                        I.TrainStartDate,
                        I.TrainEndDate,
                        B.BatchName,

                        ISNULL(
                            US.FirstName + N' ' +
                            US.SecondName + N' ' +
                            US.ThirdName + N' ' +
                            US.LastName,
                            N'غير محدد'
                        ) AS UniSupervisorName

                    FROM Intern I

                    LEFT JOIN Batches B
                        ON I.BatchID = B.BatchID

                    LEFT JOIN UniversitySupervisor US
                        ON I.UniSupervisorID =
                           US.UniSupervisorID

                    WHERE I.Status = 1
                      AND I.FileNo IN (" +
                    string.Join(",", parameters) +
                    @")

                    ORDER BY I.FileNo";

                SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con);

                for (int i = 0;
                     i < fileNumbers.Count;
                     i++)
                {
                    cmd.Parameters.AddWithValue(
                        parameters[i],
                        fileNumbers[i]);
                }

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                GridInterns.DataSource =
                    table;

                GridInterns.DataBind();

                GridInterns.Visible =
                    table.Rows.Count > 0;

                LabInternCount.Text =
                    table.Rows.Count.ToString();

                LabSearchMessage.Text =
                    table.Rows.Count == 0
                        ? "لم يُعثر على متدرب نشط بهذا الرقم."
                        : "تم العثور على " +
                          table.Rows.Count +
                          " متدرب نشط.";
            }
        }

        protected void ButShowAllInterns_Click(
            object sender,
            EventArgs e)
        {
            TextSearchFileNo1.Text = "";
            TextSearchFileNo2.Text = "";
            TextSearchFileNo3.Text = "";
            TextSearchFileNo4.Text = "";
            TextSearchFileNo5.Text = "";

            LoadAllInterns();

            LabSearchMessage.Text =
                "عُرض جميع المتدربين النشطين.";
        }


        private void LoadAllInterns()
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            I.FileNo,
                            I.FirstName,
                            I.SecondName,
                            I.ThirdName,
                            I.LastName,
                            I.Mobile,
                            I.Email,
                            I.University,
                            I.Major,
                            I.TrainDuration,
                            I.TrainStartDate,
                            I.TrainEndDate,
                            B.BatchName,

                            ISNULL(
                                US.FirstName + N' ' +
                                US.SecondName + N' ' +
                                US.ThirdName + N' ' +
                                US.LastName,
                                N'غير محدد'
                            ) AS UniSupervisorName

                        FROM Intern I

                        LEFT JOIN Batches B
                            ON I.BatchID = B.BatchID

                        LEFT JOIN UniversitySupervisor US
                            ON I.UniSupervisorID =
                               US.UniSupervisorID

                        WHERE I.Status = 1

                        ORDER BY I.FileNo",
                        con);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                GridInterns.DataSource =
                    table;

                GridInterns.DataBind();

                GridInterns.Visible =
                    table.Rows.Count > 0;

                LabInternCount.Text =
                    table.Rows.Count.ToString();
            }
        }


        protected void GridInterns_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            GridInterns.EditIndex =
                e.NewEditIndex;

            RefreshInternGrid();
        }

        protected void GridInterns_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            GridInterns.EditIndex = -1;

            RefreshInternGrid();
        }

        protected void GridInterns_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            try
            {
                int fileNo =
                    Convert.ToInt32(
                        GridInterns.DataKeys[e.RowIndex].Value);

                GridViewRow row =
                    GridInterns.Rows[e.RowIndex];

                TextBox firstName =
                    row.FindControl(
                        "TextInternFirstName")
                    as TextBox;

                TextBox secondName =
                    row.FindControl(
                        "TextInternSecondName")
                    as TextBox;

                TextBox thirdName =
                    row.FindControl(
                        "TextInternThirdName")
                    as TextBox;

                TextBox lastName =
                    row.FindControl(
                        "TextInternLastName")
                    as TextBox;

                TextBox mobile =
                    row.FindControl(
                        "TextInternMobile")
                    as TextBox;

                TextBox email =
                    row.FindControl(
                        "TextInternEmail")
                    as TextBox;

                TextBox university =
                    row.FindControl(
                        "TextInternUniversity")
                    as TextBox;

                TextBox major =
                    row.FindControl(
                        "TextInternMajor")
                    as TextBox;

                if (firstName == null ||
                    secondName == null ||
                    thirdName == null ||
                    lastName == null ||
                    mobile == null ||
                    email == null ||
                    university == null ||
                    major == null)
                {
                    LabSearchMessage.Text =
                        "تعذرت قراءة بيانات المتدرب.";

                    return;
                }

                string firstNameValue =
                    firstName.Text.Trim();

                string secondNameValue =
                    secondName.Text.Trim();

                string thirdNameValue =
                    thirdName.Text.Trim();

                string lastNameValue =
                    lastName.Text.Trim();

                string mobileValue =
                    mobile.Text.Trim();

                string emailValue =
                    email.Text.Trim();

                string universityValue =
                    university.Text.Trim();

                string majorValue =
                    major.Text.Trim();

                if (!IsValidName(firstNameValue) ||
                    !IsValidName(secondNameValue) ||
                    !IsValidName(thirdNameValue) ||
                    !IsValidName(lastNameValue))
                {
                    LabSearchMessage.Text =
                        "الأسماء يجب أن تحتوي على أحرف عربية أو إنجليزية فقط.";

                    return;
                }

                if (!IsValidMobile(mobileValue))
                {
                    LabSearchMessage.Text =
                        "رقم الجوال غير صحيح.";

                    return;
                }

                if (!IsValidEmail(emailValue))
                {
                    LabSearchMessage.Text =
                        "البريد الإلكتروني غير صحيح.";

                    return;
                }

                if (!IsValidName(universityValue))
                {
                    LabSearchMessage.Text =
                        "اسم الجامعة غير صحيح.";

                    return;
                }

                if (!IsValidName(majorValue))
                {
                    LabSearchMessage.Text =
                        "التخصص غير صحيح.";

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
                            FROM Intern
                            WHERE
                                (
                                    Email = @Email
                                    OR Mobile = @Mobile
                                )
                                AND FileNo <> @FileNo",
                            con);

                    duplicateCmd.Parameters.AddWithValue(
                        "@Email",
                        emailValue);

                    duplicateCmd.Parameters.AddWithValue(
                        "@Mobile",
                        mobileValue);

                    duplicateCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    if (Convert.ToInt32(
                        duplicateCmd.ExecuteScalar()) > 0)
                    {
                        LabSearchMessage.Text =
                            "البريد الإلكتروني أو رقم الجوال مستخدم لمتدرب آخر.";

                        return;
                    }

                    SqlCommand updateCmd =
                        new SqlCommand(
                            @"
                            UPDATE Intern
                            SET
                                FirstName = @FirstName,
                                SecondName = @SecondName,
                                ThirdName = @ThirdName,
                                LastName = @LastName,
                                Mobile = @Mobile,
                                Email = @Email,
                                University = @University,
                                Major = @Major
                            WHERE FileNo = @FileNo
                              AND Status = 1",
                            con);

                    updateCmd.Parameters.AddWithValue(
                        "@FirstName",
                        firstNameValue);

                    updateCmd.Parameters.AddWithValue(
                        "@SecondName",
                        secondNameValue);

                    updateCmd.Parameters.AddWithValue(
                        "@ThirdName",
                        thirdNameValue);

                    updateCmd.Parameters.AddWithValue(
                        "@LastName",
                        lastNameValue);

                    updateCmd.Parameters.AddWithValue(
                        "@Mobile",
                        mobileValue);

                    updateCmd.Parameters.AddWithValue(
                        "@Email",
                        emailValue);

                    updateCmd.Parameters.AddWithValue(
                        "@University",
                        universityValue);

                    updateCmd.Parameters.AddWithValue(
                        "@Major",
                        majorValue);

                    updateCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    updateCmd.ExecuteNonQuery();
                }

                GridInterns.EditIndex = -1;

                RefreshInternGrid();

                LabSearchMessage.Text =
                    "عُدلت بيانات المتدرب بنجاح.";
            }
            catch (Exception ex)
            {
                LabSearchMessage.Text =
                    "تعذر تعديل بيانات المتدرب: " +
                    ex.Message;
            }
        }


        private void RefreshInternGrid()
        {
            List<int> fileNumbers =
                new List<int>();

            TextBox[] boxes =
            {
                TextSearchFileNo1,
                TextSearchFileNo2,
                TextSearchFileNo3,
                TextSearchFileNo4,
                TextSearchFileNo5
            };

            foreach (TextBox box in boxes)
            {
                if (!box.Visible)
                    continue;

                int fileNo;

                if (int.TryParse(
                    box.Text.Trim(),
                    out fileNo) &&
                    IsPositiveId(fileNo) &&
                    !fileNumbers.Contains(fileNo))
                {
                    fileNumbers.Add(fileNo);
                }
            }

            if (fileNumbers.Count > 0)
            {
                LoadInternsByFileNumbers(
                    fileNumbers);
            }
            else
            {
                LoadAllInterns();
            }
        }

        protected void ButDeleteIntern_Click(
            object sender,
            EventArgs e)
        {
            Button button =
                sender as Button;

            if (button == null)
                return;

            int fileNo;

            if (!int.TryParse(
                button.CommandArgument,
                out fileNo) ||
                !IsPositiveId(fileNo))
            {
                LabSearchMessage.Text =
                    "رقم الملف غير صحيح.";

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
                    int? universitySupervisorID = null;
                    int? teamID = null;

                    SqlCommand infoCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                UniSupervisorID,
                                TeamID
                            FROM Intern
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    infoCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    using (SqlDataReader reader =
                           infoCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "لم يُعثر على المتدرب.");
                        }

                        if (reader["UniSupervisorID"] !=
                            DBNull.Value)
                        {
                            universitySupervisorID =
                                Convert.ToInt32(
                                    reader["UniSupervisorID"]);
                        }

                        if (reader["TeamID"] !=
                            DBNull.Value)
                        {
                            teamID =
                                Convert.ToInt32(
                                    reader["TeamID"]);
                        }
                    }


                    SqlCommand cmd =
                        new SqlCommand(
                            @"
                            DELETE FROM InternRequirement
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    cmd.ExecuteNonQuery();


                    cmd =
                        new SqlCommand(
                            @"
                            DELETE FROM Notifications
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    cmd.ExecuteNonQuery();


                    cmd =
                        new SqlCommand(
                            @"
                            DELETE FROM Projects
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    cmd.ExecuteNonQuery();


                    cmd =
                        new SqlCommand(
                            @"
                            DELETE FROM TeamRequests
                            WHERE FileNo = @FileNo
                               OR RequestedBy = @FileNo",
                            con,
                            transaction);

                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    cmd.ExecuteNonQuery();


                    if (teamID.HasValue)
                    {
                        bool isLeader;

                        SqlCommand leaderCmd =
                            new SqlCommand(
                                @"
                                SELECT COUNT(*)
                                FROM Teams
                                WHERE TeamID = @TeamID
                                  AND LeaderFileNo = @FileNo",
                                con,
                                transaction);

                        leaderCmd.Parameters.AddWithValue(
                            "@TeamID",
                            teamID.Value);

                        leaderCmd.Parameters.AddWithValue(
                            "@FileNo",
                            fileNo);

                        isLeader =
                            Convert.ToInt32(
                                leaderCmd.ExecuteScalar()) > 0;

                        if (isLeader)
                        {
                            cmd =
                                new SqlCommand(
                                    @"
                                    UPDATE Intern
                                    SET TeamID = NULL
                                    WHERE TeamID = @TeamID",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.ExecuteNonQuery();


                            cmd =
                                new SqlCommand(
                                    @"
                                    DELETE FROM TeamRequests
                                    WHERE TeamID = @TeamID",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.ExecuteNonQuery();


                            cmd =
                                new SqlCommand(
                                    @"
                                    DELETE FROM TeamRequirement
                                    WHERE TeamID = @TeamID",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.ExecuteNonQuery();


                            cmd =
                                new SqlCommand(
                                    @"
                                    DELETE FROM TeamMembers
                                    WHERE TeamID = @TeamID",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.ExecuteNonQuery();


                            cmd =
                                new SqlCommand(
                                    @"
                                    DELETE FROM Teams
                                    WHERE TeamID = @TeamID",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.ExecuteNonQuery();
                        }
                        else
                        {
                            cmd =
                                new SqlCommand(
                                    @"
                                    DELETE FROM TeamMembers
                                    WHERE TeamID = @TeamID
                                      AND FileNo = @FileNo",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@TeamID",
                                teamID.Value);

                            cmd.Parameters.AddWithValue(
                                "@FileNo",
                                fileNo);

                            cmd.ExecuteNonQuery();


                            cmd =
                                new SqlCommand(
                                    @"
                                    UPDATE Intern
                                    SET TeamID = NULL
                                    WHERE FileNo = @FileNo",
                                    con,
                                    transaction);

                            cmd.Parameters.AddWithValue(
                                "@FileNo",
                                fileNo);

                            cmd.ExecuteNonQuery();
                        }
                    }


                    cmd =
                        new SqlCommand(
                            @"
                            DELETE FROM Intern
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    cmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        throw new Exception(
                            "لم يتم حذف المتدرب.");
                    }


                    if (universitySupervisorID.HasValue)
                    {
                        cmd =
                            new SqlCommand(
                                @"
                                DELETE FROM UniversitySupervisor
                                WHERE UniSupervisorID = @ID
                                  AND NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM Intern
                                      WHERE UniSupervisorID = @ID
                                  )",
                                con,
                                transaction);

                        cmd.Parameters.AddWithValue(
                            "@ID",
                            universitySupervisorID.Value);

                        cmd.ExecuteNonQuery();
                    }


                    transaction.Commit();

                    RefreshInternGrid();

                    LabSearchMessage.Text =
                        "تم حذف المتدرب وجميع البيانات المرتبطة به بنجاح.";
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

                    LabSearchMessage.Text =
                        "تعذر حذف المتدرب: " +
                        ex.Message;
                }
            }
        }

        private void LoadBatchDropDown(int duration)
        {
            DropAddBatch.Items.Clear();

            DropAddBatch.Items.Add(
                new ListItem(
                    "-- اختر الدفعة --",
                    ""));

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            BatchID,
                            BatchName
                        FROM Batches
                        WHERE IsArchived = 0
                          AND EndDate =
                              DATEADD(
                                  MONTH,
                                  @Duration,
                                  StartDate
                              )
                        ORDER BY StartDate DESC",
                        con);

                cmd.Parameters.AddWithValue(
                    "@Duration",
                    duration);

                using (SqlDataReader reader =
                       cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DropAddBatch.Items.Add(
                            new ListItem(
                                reader["BatchName"].ToString(),
                                reader["BatchID"].ToString()));
                    }
                }
            }

            TextAddStartDate.Text = "";
        }


        private void LoadBatchDropDownForSelectedDuration()
        {
            int duration;

            if (!int.TryParse(
                DropAddTrainDuration.SelectedValue,
                out duration) ||
                !IsValidTrainDuration(duration))
            {
                DropAddBatch.Items.Clear();

                DropAddBatch.Items.Add(
                    new ListItem(
                        "-- اختر المدة أولًا --",
                        ""));

                TextAddStartDate.Text = "";

                return;
            }

            LoadBatchDropDown(duration);
        }


        protected void DropAddTrainDuration_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            TextAddStartDate.Text = "";

            int duration;

            if (!int.TryParse(
                DropAddTrainDuration.SelectedValue,
                out duration) ||
                !IsValidTrainDuration(duration))
            {
                DropAddBatch.Items.Clear();

                DropAddBatch.Items.Add(
                    new ListItem(
                        "-- اختر المدة أولًا --",
                        ""));

                return;
            }

            LoadBatchDropDown(duration);
        }


        protected void DropAddBatch_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            TextAddStartDate.Text = "";

            int batchID;

            if (!int.TryParse(
                DropAddBatch.SelectedValue,
                out batchID) ||
                !IsPositiveId(batchID))
            {
                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT StartDate
                        FROM Batches
                        WHERE BatchID = @BatchID
                          AND IsArchived = 0",
                        con);

                cmd.Parameters.AddWithValue(
                    "@BatchID",
                    batchID);

                object result =
                    cmd.ExecuteScalar();

                if (result != null &&
                    result != DBNull.Value)
                {
                    DateTime startDate =
                        Convert.ToDateTime(result);

                    TextAddStartDate.Text =
                        startDate.ToString("yyyy-MM-dd");
                }
            }
        }
        protected void ButAddIntern_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("AddIntern");

            if (!Page.IsValid)
            {
                LabAddInternMessage.Text =
                    "راجع البيانات المدخلة.";

                return;
            }

            string firstName =
                TextAddFirstName.Text.Trim();

            string secondName =
                TextAddSecondName.Text.Trim();

            string thirdName =
                TextAddThirdName.Text.Trim();

            string lastName =
                TextAddLastName.Text.Trim();

            string mobile =
                TextAddMobile.Text.Trim();

            string email =
                TextAddEmail.Text.Trim();

            string university =
                TextAddUniversity.Text.Trim();

            string major =
                TextAddMajor.Text.Trim();


            string supervisorFirstName =
                TextAddSupervisorFirstName.Text.Trim();

            string supervisorSecondName =
                TextAddSupervisorSecondName.Text.Trim();

            string supervisorThirdName =
                TextAddSupervisorThirdName.Text.Trim();

            string supervisorLastName =
                TextAddSupervisorLastName.Text.Trim();

            string supervisorMobile =
                TextAddSupervisorMobile.Text.Trim();

            string supervisorEmail =
                TextAddSupervisorEmail.Text.Trim();

            if (!IsValidName(firstName) ||
                !IsValidName(secondName) ||
                !IsValidName(thirdName) ||
                !IsValidName(lastName))
            {
                LabAddInternMessage.Text =
                    "أسماء المتدرب يجب أن تحتوي على أحرف عربية أو إنجليزية فقط.";

                return;
            }

            if (!IsValidMobile(mobile))
            {
                LabAddInternMessage.Text =
                    "رقم جوال المتدرب غير صحيح.";

                return;
            }

            if (!IsValidEmail(email))
            {
                LabAddInternMessage.Text =
                    "البريد الإلكتروني للمتدرب غير صحيح.";

                return;
            }

            if (!IsValidName(university))
            {
                LabAddInternMessage.Text =
                    "اسم الجامعة غير صحيح.";

                return;
            }

            if (!IsValidName(major))
            {
                LabAddInternMessage.Text =
                    "اسم الجامعة أو التخصص غير صحيح.";

                return;
            }


            if (!IsValidName(supervisorFirstName) ||
                !IsValidName(supervisorSecondName) ||
                !IsValidName(supervisorThirdName) ||
                !IsValidName(supervisorLastName))
            {
                LabAddInternMessage.Text =
                    "أسماء المشرف الجامعي يجب أن تحتوي على أحرف عربية أو إنجليزية فقط.";

                return;
            }

            if (!IsValidMobile(supervisorMobile))
            {
                LabAddInternMessage.Text =
                    "رقم جوال المشرف الجامعي غير صحيح.";

                return;
            }

            if (!IsValidEmail(supervisorEmail))
            {
                LabAddInternMessage.Text =
                    "بريد المشرف الجامعي غير صحيح.";

                return;
            }

            int degree;

            if (!int.TryParse(
                DropAddDegree.SelectedValue,
                out degree) ||
                !IsValidDegree(degree))
            {
                LabAddInternMessage.Text =
                    "المؤهل الدراسي غير صحيح.";

                return;
            }

            int trainType;

            if (!int.TryParse(
                DropAddTrainType.SelectedValue,
                out trainType) ||
                !IsValidTrainType(trainType))
            {
                LabAddInternMessage.Text =
                    "نوع التدريب غير صحيح.";

                return;
            }


            int duration;

            if (!int.TryParse(
                DropAddTrainDuration.SelectedValue,
                out duration) ||
                !IsValidTrainDuration(duration))
            {
                LabAddInternMessage.Text =
                    "اختر مدة تدريب صحيحة.";

                return;
            }

            int batchID;

            if (!int.TryParse(
                DropAddBatch.SelectedValue,
                out batchID) ||
                !IsPositiveId(batchID))
            {
                LabAddInternMessage.Text =
                    "اختر دفعة صحيحة.";

                return;
            }


            int fileNo = 0;

            string username = "";

            string temporaryPassword =
                GeneratePassword();

            string passwordHash =
                PasswordHelper.HashPassword(
                    temporaryPassword);


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction transaction =
                    con.BeginTransaction();

                try
                {

                    DateTime trainStartDate;
                    DateTime trainEndDate;

                    SqlCommand batchCmd =
                        new SqlCommand(
                            @"
                            SELECT
                                StartDate,
                                EndDate
                            FROM Batches
                            WHERE BatchID = @BatchID
                              AND IsArchived = 0
                              AND EndDate =
                                  DATEADD(
                                      MONTH,
                                      @Duration,
                                      StartDate
                                  )",
                            con,
                            transaction);

                    batchCmd.Parameters.AddWithValue(
                        "@BatchID",
                        batchID);

                    batchCmd.Parameters.AddWithValue(
                        "@Duration",
                        duration);

                    using (SqlDataReader reader =
                           batchCmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "الدفعة المختارة غير صحيحة.");
                        }

                        trainStartDate =
                            Convert.ToDateTime(
                                reader["StartDate"]);

                        trainEndDate =
                            Convert.ToDateTime(
                                reader["EndDate"]);
                    }


                    SqlCommand duplicateInternCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Intern
                            WHERE
                                Email = @Email
                                OR Mobile = @Mobile",
                            con,
                            transaction);

                    duplicateInternCmd.Parameters.AddWithValue(
                        "@Email",
                        email);

                    duplicateInternCmd.Parameters.AddWithValue(
                        "@Mobile",
                        mobile);

                    int duplicateInternCount =
                        Convert.ToInt32(
                            duplicateInternCmd.ExecuteScalar());

                    if (duplicateInternCount > 0)
                    {
                        throw new Exception(
                            "البريد الإلكتروني أو رقم الجوال للمتدرب مستخدم مسبقًا.");
                    }

                    int supervisorID;

                    string supervisorFullName =
                        supervisorFirstName + " " +
                        supervisorSecondName + " " +
                        supervisorThirdName + " " +
                        supervisorLastName;


                    SqlCommand findSupervisorCmd =
                        new SqlCommand(
                            @"
                            SELECT TOP 1
                                UniSupervisorID
                            FROM UniversitySupervisor
                            WHERE
                                Email = @Email
                                OR
                                (
                                    LTRIM(RTRIM(
                                        FirstName + N' ' +
                                        SecondName + N' ' +
                                        ThirdName + N' ' +
                                        LastName
                                    )) = @FullName
                                    AND Mobile = @Mobile
                                )",
                            con,
                            transaction);

                    findSupervisorCmd.Parameters.AddWithValue(
                        "@Email",
                        supervisorEmail);

                    findSupervisorCmd.Parameters.AddWithValue(
                        "@FullName",
                        supervisorFullName);

                    findSupervisorCmd.Parameters.AddWithValue(
                        "@Mobile",
                        supervisorMobile);


                    object existingSupervisor =
                        findSupervisorCmd.ExecuteScalar();


                    if (existingSupervisor != null &&
                        existingSupervisor != DBNull.Value)
                    {
                        supervisorID =
                            Convert.ToInt32(
                                existingSupervisor);
                    }
                    else
                    {

                        SqlCommand supervisorDuplicateCmd =
                            new SqlCommand(
                                @"
                                SELECT COUNT(*)
                                FROM UniversitySupervisor
                                WHERE
                                    Email = @Email
                                    OR Mobile = @Mobile",
                                con,
                                transaction);

                        supervisorDuplicateCmd.Parameters.AddWithValue(
                            "@Email",
                            supervisorEmail);

                        supervisorDuplicateCmd.Parameters.AddWithValue(
                            "@Mobile",
                            supervisorMobile);

                        int supervisorDuplicateCount =
                            Convert.ToInt32(
                                supervisorDuplicateCmd.ExecuteScalar());

                        if (supervisorDuplicateCount > 0)
                        {
                            throw new Exception(
                                "بيانات المشرف الجامعي مستخدمة لمشرف آخر.");
                        }



                        SqlCommand insertSupervisorCmd =
                            new SqlCommand(
                                @"
                                INSERT INTO UniversitySupervisor
                                (
                                    FirstName,
                                    SecondName,
                                    ThirdName,
                                    LastName,
                                    Mobile,
                                    Email
                                )
                                VALUES
                                (
                                    @FirstName,
                                    @SecondName,
                                    @ThirdName,
                                    @LastName,
                                    @Mobile,
                                    @Email
                                );

                                SELECT CAST(
                                    SCOPE_IDENTITY()
                                    AS INT);",
                                con,
                                transaction);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@FirstName",
                            supervisorFirstName);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@SecondName",
                            supervisorSecondName);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@ThirdName",
                            supervisorThirdName);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@LastName",
                            supervisorLastName);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@Mobile",
                            supervisorMobile);

                        insertSupervisorCmd.Parameters.AddWithValue(
                            "@Email",
                            supervisorEmail);

                        supervisorID =
                            Convert.ToInt32(
                                insertSupervisorCmd.ExecuteScalar());
                    }


                    SqlCommand insertInternCmd =
                        new SqlCommand(
                            @"
                            INSERT INTO Intern
                            (
                                FirstName,
                                SecondName,
                                ThirdName,
                                LastName,
                                Mobile,
                                Email,
                                University,
                                Major,
                                Degree,
                                TrainType,
                                TrainDuration,
                                TrainStartDate,
                                TrainEndDate,
                                Status,
                                UniSupervisorID,
                                TeamID,
                                BatchID,
                                Password
                            )
                            VALUES
                            (
                                @FirstName,
                                @SecondName,
                                @ThirdName,
                                @LastName,
                                @Mobile,
                                @Email,
                                @University,
                                @Major,
                                @Degree,
                                @TrainType,
                                @TrainDuration,
                                @TrainStartDate,
                                @TrainEndDate,
                                1,
                                @UniSupervisorID,
                                NULL,
                                @BatchID,
                                @Password
                            );

                            SELECT CAST(
                                SCOPE_IDENTITY()
                                AS INT);",
                            con,
                            transaction);


                    insertInternCmd.Parameters.AddWithValue(
                        "@FirstName",
                        firstName);

                    insertInternCmd.Parameters.AddWithValue(
                        "@SecondName",
                        secondName);

                    insertInternCmd.Parameters.AddWithValue(
                        "@ThirdName",
                        thirdName);

                    insertInternCmd.Parameters.AddWithValue(
                        "@LastName",
                        lastName);

                    insertInternCmd.Parameters.AddWithValue(
                        "@Mobile",
                        mobile);

                    insertInternCmd.Parameters.AddWithValue(
                        "@Email",
                        email);

                    insertInternCmd.Parameters.AddWithValue(
                        "@University",
                        university);

                    insertInternCmd.Parameters.AddWithValue(
                        "@Major",
                        major);

                    insertInternCmd.Parameters.AddWithValue(
                        "@Degree",
                        degree);

                    insertInternCmd.Parameters.AddWithValue(
                        "@TrainType",
                        trainType);

                    insertInternCmd.Parameters.AddWithValue(
                        "@TrainDuration",
                        duration);

                    insertInternCmd.Parameters.AddWithValue(
                        "@TrainStartDate",
                        trainStartDate);

                    insertInternCmd.Parameters.AddWithValue(
                        "@TrainEndDate",
                        trainEndDate);

                    insertInternCmd.Parameters.AddWithValue(
                        "@UniSupervisorID",
                        supervisorID);

                    insertInternCmd.Parameters.AddWithValue(
                        "@BatchID",
                        batchID);

                    insertInternCmd.Parameters.AddWithValue(
                        "@Password",
                        passwordHash);


                    fileNo =
                        Convert.ToInt32(
                            insertInternCmd.ExecuteScalar());


                    // =====================================================
                    // إنشاء اسم المستخدم
                    // =====================================================

                    username =
                        "intern" +
                        fileNo;


                    SqlCommand usernameCmd =
                        new SqlCommand(
                            @"
                            UPDATE Intern
                            SET Username = @Username
                            WHERE FileNo = @FileNo",
                            con,
                            transaction);

                    usernameCmd.Parameters.AddWithValue(
                        "@Username",
                        username);

                    usernameCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);


                    if (usernameCmd.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "تعذر إنشاء اسم المستخدم.");
                    }


                    transaction.Commit();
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

                    ShowError(
                        LabAddInternMessage,
                        "تعذرت إضافة المتدرب. حاول مرة أخرى.");

                    return;
                }
            }
            try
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


                string loginLink =
                    Request.Url.GetLeftPart(
                        UriPartial.Authority)
                    +
                    ResolveUrl(
                        "~/trainingWeb/login.aspx");


                using (System.Net.Mail.MailMessage mail =
                       new System.Net.Mail.MailMessage())
                {
                    mail.From =
                        new System.Net.Mail.MailAddress(
                            senderEmail);

                    mail.To.Add(email);

                    mail.Subject =
                        "بيانات الدخول إلى نظام التدريب";

                    mail.Body =
                        "مرحبًا " +
                        firstName +
                        ",\r\n\r\n" +

                        "أُنشئ حسابك في نظام التدريب .\r\n\r\n" +

                        "اسم المستخدم: " +
                        username +
                        "\r\n" +

                        "كلمة المرور المؤقتة: " +
                        temporaryPassword +
                        "\r\n\r\n" +

                        "رابط تسجيل الدخول:\r\n" +
                        loginLink +
                        "\r\n\r\n" +

                        "يرجى تغيير كلمة المرور المؤقتة بعد تسجيل الدخول.";

                    mail.IsBodyHtml = false;


                    using (System.Net.Mail.SmtpClient smtp =
                           new System.Net.Mail.SmtpClient(
                               smtpHost,
                               smtpPort))
                    {
                        smtp.EnableSsl = true;

                        smtp.Credentials =
                            new System.Net.NetworkCredential(
                                senderEmail,
                                senderPassword);

                        smtp.Send(mail);
                    }
                }


                ClearAddInternFields();

                ShowSuccess(
                    LabAddInternMessage,
                    "أُضيف المتدرب وأُرسلت بيانات الدخول إلى بريده الإلكتروني.");
            }
            catch
            {
                ClearAddInternFields();

                ShowError(
                    LabAddInternMessage,
                    "أُضيف المتدرب ، لكن تعذر إرسال بيانات الدخول إلى البريد الإلكتروني.");
            }
        }


        private void ClearAddInternFields()
        {
            TextAddFirstName.Text = "";
            TextAddSecondName.Text = "";
            TextAddThirdName.Text = "";
            TextAddLastName.Text = "";
            TextAddMobile.Text = "";
            TextAddEmail.Text = "";
            TextAddUniversity.Text = "";
            TextAddMajor.Text = "";
            TextAddStartDate.Text = "";

            TextAddSupervisorFirstName.Text = "";
            TextAddSupervisorSecondName.Text = "";
            TextAddSupervisorThirdName.Text = "";
            TextAddSupervisorLastName.Text = "";
            TextAddSupervisorMobile.Text = "";
            TextAddSupervisorEmail.Text = "";

            DropAddDegree.SelectedIndex = 0;
            DropAddTrainType.SelectedIndex = 0;
            DropAddTrainDuration.SelectedIndex = 0;

            DropAddBatch.Items.Clear();

            DropAddBatch.Items.Add(
                new ListItem(
                    "-- اختر المدة أولًا --",
                    ""));
        }


        private string GeneratePassword()
        {
            const string chars =
                "ABCDEFGHJKLMNPQRSTUVWXYZ" +
                "abcdefghijkmnopqrstuvwxyz" +
                "23456789";

            Random random =
                new Random(
                    Guid.NewGuid().GetHashCode());

            string password = "";

            for (int i = 0; i < 10; i++)
            {
                password +=
                    chars[
                        random.Next(chars.Length)];
            }

            return password;
        }
        protected void ButSearchBatch_Click(
            object sender,
            EventArgs e)
        {
            int batchID;

            if (!int.TryParse(
                TextSearchBatchID.Text.Trim(),
                out batchID) ||
                !IsPositiveId(batchID))
            {
                LabBatchMessage.Text =
                    "رقم الدفعة يجب أن يكون رقمًا صحيحًا موجبًا.";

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
                            BatchID,
                            BatchName,
                            StartDate,
                            EndDate,
                            IsArchived
                        FROM Batches
                        WHERE BatchID = @BatchID
                          AND IsArchived = 0",
                        con);

                cmd.Parameters.AddWithValue(
                    "@BatchID",
                    batchID);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                GridBatches.DataSource =
                    table;

                GridBatches.DataBind();

                GridBatches.Visible =
                    table.Rows.Count > 0;

                BatchExportMode =
                    table.Rows.Count > 0
                        ? "Search"
                        : "";

                LabBatchMessage.Text =
                    table.Rows.Count == 0
                        ? "لم يتم العثور على دفعة نشطة بهذا الرقم."
                        : "تم العثور على الدفعة.";
            }
        }
        protected void ButShowAllBatches_Click(
            object sender,
            EventArgs e)
        {
            TextSearchBatchID.Text = "";

            LoadBatches();

            GridBatches.Visible =
                GridBatches.Rows.Count > 0;

            BatchExportMode = "All";

            LabBatchMessage.ForeColor =
                System.Drawing.Color.Green;

            LabBatchMessage.Text =
                "عُرضت جميع الدفعات النشطة.";
        }


        private void LoadBatches()
        {
            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            BatchID,
                            BatchName,
                            StartDate,
                            EndDate,
                            IsArchived
                        FROM Batches
                        WHERE IsArchived = 0
                        ORDER BY StartDate DESC",
                        con);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                GridBatches.DataSource =
                    table;

                GridBatches.DataBind();

                GridBatches.Visible =
                    table.Rows.Count > 0;
            }
        }

        protected void ButAddBatch_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("Batch");

            if (!Page.IsValid)
            {
                LabBatchMessage.Text =
                    "راجع بيانات الدفعة.";

                return;
            }

            string batchName =
                TextBatchName.Text.Trim();

            if (!IsValidPositionText(batchName))
            {
                LabBatchMessage.Text =
                    "اسم الدفعة غير صحيح.";

                return;
            }

            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParseExact(
                TextBatchStartDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out startDate))
            {
                LabBatchMessage.Text =
                    "تاريخ بداية الدفعة غير صحيح.";

                return;
            }

            if (!DateTime.TryParseExact(
                TextBatchEndDate.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out endDate))
            {
                LabBatchMessage.Text =
                    "تاريخ نهاية الدفعة غير صحيح.";

                return;
            }

            if (endDate < startDate)
            {
                LabBatchMessage.Text =
                    "تاريخ نهاية الدفعة يجب أن يكون بعد تاريخ البداية.";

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
                        FROM Batches
                        WHERE BatchName = @BatchName",
                        con);

                duplicateCmd.Parameters.AddWithValue(
                    "@BatchName",
                    batchName);

                if (Convert.ToInt32(
                    duplicateCmd.ExecuteScalar()) > 0)
                {
                    LabBatchMessage.Text =
                        "اسم الدفعة موجود مسبقًا.";

                    return;
                }

                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        INSERT INTO Batches
                        (
                            BatchName,
                            StartDate,
                            EndDate,
                            IsArchived
                        )
                        VALUES
                        (
                            @BatchName,
                            @StartDate,
                            @EndDate,
                            0
                        )",
                        con);

                cmd.Parameters.AddWithValue(
                    "@BatchName",
                    batchName);

                cmd.Parameters.AddWithValue(
                    "@StartDate",
                    startDate);

                cmd.Parameters.AddWithValue(
                    "@EndDate",
                    endDate);

                cmd.ExecuteNonQuery();
            }

            TextBatchName.Text = "";
            TextBatchStartDate.Text = "";
            TextBatchEndDate.Text = "";

            LabBatchMessage.ForeColor =
                System.Drawing.Color.Green;

            LabBatchMessage.Text =
                "أُضيفت الدفعة!.";
        }

        protected void ButArchiveBatch_Click(
            object sender,
            EventArgs e)
        {
            Button button =
                sender as Button;

            if (button == null)
                return;


            int batchID;

            if (!int.TryParse(
                button.CommandArgument,
                out batchID) ||
                !IsPositiveId(batchID))
            {
                ShowError(
                    LabBatchMessage,
                    "رقم الدفعة غير صحيح.");

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction transaction =
                    con.BeginTransaction();


                List<Tuple<string, string>> movedFiles =
                    new List<Tuple<string, string>>();


                try
                {

                    SqlCommand checkBatchCmd =
                        new SqlCommand(
                            @"
                            SELECT COUNT(*)
                            FROM Batches
                            WHERE BatchID = @BatchID
                              AND IsArchived = 0",
                            con,
                            transaction);

                    checkBatchCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;


                    int batchExists =
                        Convert.ToInt32(
                            checkBatchCmd.ExecuteScalar());


                    if (batchExists == 0)
                    {
                        throw new Exception(
                            "الدفعة غير موجودة أو مؤرشفة.");
                    }



                    List<string> projectFiles =
                        new List<string>();


                    SqlCommand projectFilesCmd =
                        new SqlCommand(
                            @"
                            SELECT DISTINCT
                                P.SubmissionFile

                            FROM Projects P

                            INNER JOIN Intern I
                                ON P.FileNo = I.FileNo

                            WHERE I.BatchID = @BatchID
                              AND P.IsArchived = 0
                              AND P.SubmissionFile IS NOT NULL
                              AND LTRIM(RTRIM(P.SubmissionFile)) <> ''",
                            con,
                            transaction);

                    projectFilesCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;


                    using (SqlDataReader reader =
                           projectFilesCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fileName =
                                reader["SubmissionFile"]
                                    .ToString()
                                    .Trim();

                            if (!string.IsNullOrWhiteSpace(
                                fileName))
                            {
                                projectFiles.Add(
                                    fileName);
                            }
                        }
                    }

                    string activeFolder =
                        Server.MapPath(
                            "~/ProjectFiles/");


                    string archivedFolder =
                        Server.MapPath(
                            "~/ProjectFilesArchived/");


                    if (!Directory.Exists(
                        activeFolder))
                    {
                        Directory.CreateDirectory(
                            activeFolder);
                    }


                    if (!Directory.Exists(
                        archivedFolder))
                    {
                        Directory.CreateDirectory(
                            archivedFolder);
                    }


                    foreach (string fileName
                             in projectFiles)
                    {
                        string safeFileName =
                            Path.GetFileName(
                                fileName);


                        if (string.IsNullOrWhiteSpace(
                            safeFileName))
                        {
                            continue;
                        }


                        string sourcePath =
                            Path.Combine(
                                activeFolder,
                                safeFileName);


                        string destinationPath =
                            Path.Combine(
                                archivedFolder,
                                safeFileName);


                        if (!File.Exists(
                            sourcePath))
                        {
                            if (File.Exists(
                                destinationPath))
                            {
                                continue;
                            }

                            throw new Exception(
                                "ملف المشروع غير موجود: " +
                                safeFileName);
                        }


                        if (File.Exists(
                            destinationPath))
                        {
                            File.Delete(
                                destinationPath);
                        }


                        File.Move(
                            sourcePath,
                            destinationPath);


                        movedFiles.Add(
                            new Tuple<string, string>(
                                sourcePath,
                                destinationPath));
                    }



                    SqlCommand archiveBatchCmd =
                        new SqlCommand(
                            @"
                            UPDATE Batches
                            SET IsArchived = 1
                            WHERE BatchID = @BatchID",
                            con,
                            transaction);

                    archiveBatchCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;


                    if (archiveBatchCmd.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "تعذرت أرشفة الدفعة.");
                    }



                    SqlCommand archiveInternsCmd =
                        new SqlCommand(
                            @"
                            UPDATE Intern
                            SET Status = 0
                            WHERE BatchID = @BatchID",
                            con,
                            transaction);

                    archiveInternsCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;

                    archiveInternsCmd.ExecuteNonQuery();


                    SqlCommand archiveTeamsCmd =
                        new SqlCommand(
                            @"
                            UPDATE Teams
                            SET IsArchived = 1
                            WHERE BatchID = @BatchID",
                            con,
                            transaction);

                    archiveTeamsCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;

                    archiveTeamsCmd.ExecuteNonQuery();



                    SqlCommand archiveProjectsCmd =
                        new SqlCommand(
                            @"
                            UPDATE Projects
                            SET IsArchived = 1
                            WHERE FileNo IN
                            (
                                SELECT FileNo
                                FROM Intern
                                WHERE BatchID = @BatchID
                            )",
                            con,
                            transaction);

                    archiveProjectsCmd.Parameters.Add(
                        "@BatchID",
                        SqlDbType.Int).Value =
                        batchID;

                    archiveProjectsCmd.ExecuteNonQuery();


                    SqlCommand archiveSupervisorsCmd =
                        new SqlCommand(
                            @"
                            UPDATE US
                            SET IsArchived = 1
                            FROM UniversitySupervisor US
                            WHERE US.IsArchived = 0
                              AND NOT EXISTS
                              (
                                  SELECT 1
                                  FROM Intern I
                                  WHERE I.UniSupervisorID =
                                        US.UniSupervisorID
                                    AND I.Status = 1
                              )",
                            con,
                            transaction);

                    archiveSupervisorsCmd.ExecuteNonQuery();


                    transaction.Commit();
                }
                catch (Exception ex)
                {

                    for (int i = movedFiles.Count - 1;
                         i >= 0;
                         i--)
                    {
                        string originalPath =
                            movedFiles[i].Item1;

                        string archivedPath =
                            movedFiles[i].Item2;


                        try
                        {
                            if (File.Exists(
                                archivedPath))
                            {
                                if (!File.Exists(
                                    originalPath))
                                {
                                    File.Move(
                                        archivedPath,
                                        originalPath);
                                }
                            }
                        }
                        catch
                        {
                        }
                    }


                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }


                    ShowError(
                        LabBatchMessage,
                        "تعذرت أرشفة الدفعة: " +
                        ex.Message);

                    return;
                }
            }



            GridBatches.Visible = false;

            GridBatches.DataSource = null;

            GridBatches.DataBind();


            LoadBatchDropDownForSelectedDuration();


            ShowSuccess(
                LabBatchMessage,
                "أُرشفت الدفعة والمتدربين والفرق والمشاريع والمشرفين غير النشطين ونُقلت ملفات المشاريع إلى الأرشيف .");
        }

        public void ExportGridToExcel(GridView myGv, string fileName)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";

            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.ContentType =
                "application/vnd.ms-excel";

            Response.AddHeader(
                "Content-Disposition",
                "attachment;filename=" + fileName);

            myGv.GridLines = GridLines.Both;
            myGv.HeaderStyle.Font.Bold = true;

            StringWriter sw =
                new StringWriter();

            HtmlTextWriter hw =
                new HtmlTextWriter(sw);

            myGv.RenderControl(hw);

            Response.Write(sw.ToString());

            Response.End();
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
        }
        protected void ButExportExcel_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(
                GridInterns,
                "Active_Interns.xls");
        }



        protected void ButExportBatches_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(
                GridBatches,
                "Active_Batches.xls");
        }

    }
}