using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace tuqa13724App.trainingWeb.Intern
{
    public partial class MyProfile : System.Web.UI.Page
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
                LoadProfile();

                ButSave.Enabled = false;

                SetEditMode(false);
            }
        }


        private void LoadProfile()
        {
            int fileNo;


            if (!int.TryParse(
                Session["FileNo"].ToString(),
                out fileNo) ||
                fileNo <= 0)
            {
                Session.Clear();

                Response.Redirect("~/login.aspx");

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
                            I.FirstName,
                            I.SecondName,
                            I.ThirdName,
                            I.LastName,
                            I.Mobile,
                            I.Email,
                            I.University,
                            I.Major,
                            I.Degree,
                            I.TrainType,
                            I.TrainDuration,
                            I.TrainStartDate,
                            I.TrainEndDate,
                            I.Status,
                            I.Username,

                            US.FirstName AS UniFirstName,
                            US.SecondName AS UniSecondName,
                            US.ThirdName AS UniThirdName,
                            US.LastName AS UniLastName,
                            US.Mobile AS UniMobile,
                            US.Email AS UniEmail

                        FROM Intern I

                        LEFT JOIN UniversitySupervisor US
                            ON I.UniSupervisorID =
                               US.UniSupervisorID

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
                        LabMessage.Text =
                            "تعذر العثور على بيانات المتدرب.";

                        return;
                    }



                    TexFName.Text =
                        GetString(reader, "FirstName");

                    TextSName.Text =
                        GetString(reader, "SecondName");

                    TextTName.Text =
                        GetString(reader, "ThirdName");

                    TextLName.Text =
                        GetString(reader, "LastName");

                    TextMobile.Text =
                        GetString(reader, "Mobile");

                    TextEmail.Text =
                        GetString(reader, "Email");

                    TextUniversity.Text =
                        GetString(reader, "University");

                    TextMajor.Text =
                        GetString(reader, "Major");

                    TextUser.Text =
                        GetString(reader, "Username");



                    int degree =
                        GetInt(
                            reader,
                            "Degree",
                            0);


                    if (degree == 0 ||
                        degree == 1)
                    {
                        DropDegree.SelectedValue =
                            degree.ToString();
                    }

                    int trainType =
                        GetInt(
                            reader,
                            "TrainType",
                            0);


                    TextTrainType.Text =
                        trainType == 0
                            ? "عن بعد"
                            : "حضوري";



                    int trainDuration =
                        GetInt(
                            reader,
                            "TrainDuration",
                            0);


                    TextTrainDuration.Text =
                        trainDuration +
                        " أشهر";


                    if (reader["TrainStartDate"] !=
                        DBNull.Value)
                    {
                        TextStartdate.Text =
                            Convert.ToDateTime(
                                reader["TrainStartDate"])
                            .ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        TextStartdate.Text = "";
                    }


                    if (reader["TrainEndDate"] !=
                        DBNull.Value)
                    {
                        TextEndDate.Text =
                            Convert.ToDateTime(
                                reader["TrainEndDate"])
                            .ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        TextEndDate.Text = "";
                    }


                    int status =
                        GetInt(
                            reader,
                            "Status",
                            0);


                    if (status == 1)
                    {
                        TextStatus.Text =
                            "نشط";
                    }
                    else if (status == 0)
                    {
                        TextStatus.Text =
                            "منتهي";
                    }
                    else if (status == -1)
                    {
                        TextStatus.Text =
                            "مؤرشف";
                    }
                    else
                    {
                        TextStatus.Text =
                            "غير معروف";
                    }


                    TextUniAdvisorName.Text =
                        BuildFullName(
                            reader,
                            "UniFirstName",
                            "UniSecondName",
                            "UniThirdName",
                            "UniLastName");


                    TextUniAdvisorMobile.Text =
                        GetString(
                            reader,
                            "UniMobile");


                    TextUniAdvisorEmail.Text =
                        GetString(
                            reader,
                            "UniEmail");
                }
            }
        }



        protected void ButEdit_Click(
            object sender,
            EventArgs e)
        {
            SetEditMode(true);

            LabMessage.ForeColor =
                System.Drawing.Color.Black;

            LabMessage.Text =
                "يمكنك تعديل بياناتك الآن.";
        }


        protected void ButSave_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("Profile");


            if (!Page.IsValid)
            {
                return;
            }


            int fileNo;


            if (!int.TryParse(
                Session["FileNo"].ToString(),
                out fileNo) ||
                fileNo <= 0)
            {
                Session.Clear();

                Response.Redirect(
                    "~/login.aspx");

                return;
            }



            string firstName =
                TexFName.Text.Trim();

            string secondName =
                TextSName.Text.Trim();

            string thirdName =
                TextTName.Text.Trim();

            string lastName =
                TextLName.Text.Trim();

            string mobile =
                TextMobile.Text.Trim();

            string email =
                TextEmail.Text.Trim();

            string university =
                TextUniversity.Text.Trim();

            string major =
                TextMajor.Text.Trim();

            string username =
                TextUser.Text.Trim();

            int degree;


            if (!int.TryParse(
                DropDegree.SelectedValue,
                out degree) ||
                (degree != 0 &&
                 degree != 1))
            {
                LabMessage.Text =
                    "الدرجة العلمية غير صحيحة.";

                return;
            }

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(secondName) ||
                string.IsNullOrWhiteSpace(thirdName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(mobile) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(university) ||
                string.IsNullOrWhiteSpace(major) ||
                string.IsNullOrWhiteSpace(username))
            {
                LabMessage.Text =
                    "يرجى تعبئة جميع الحقول القابلة للتعديل.";

                return;
            }


            if (!IsValidName(firstName) ||
                !IsValidName(secondName) ||
                !IsValidName(thirdName) ||
                !IsValidName(lastName))
            {
                LabMessage.Text =
                    "الأسماء يجب أن تحتوي على حروف ومسافات فقط.";

                return;
            }


            if (!Regex.IsMatch(
                mobile,
                @"^05[0-9]{8}$"))
            {
                LabMessage.Text =
                    "رقم الجوال يجب أن يتكون من 10 أرقام ويبدأ بـ 05.";

                return;
            }


            if (email.Length > 150 ||
                !Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                LabMessage.Text =
                    "صيغة البريد الإلكتروني غير صحيحة.";

                return;
            }


            if (!Regex.IsMatch(
                username,
                @"^(?=.*[A-Za-z])[A-Za-z0-9_]{3,50}$"))
            {
                LabMessage.Text =
                    "اسم المستخدم يجب أن يكون من 3 إلى 50 رمزًا، ويحتوي على حرف إنجليزي واحد على الأقل، ويسمح بالأرقام و _ فقط.";

                return;
            }


            if (firstName.Length > 100 ||
                secondName.Length > 100 ||
                thirdName.Length > 100 ||
                lastName.Length > 100 ||
                university.Length > 100 ||
                major.Length > 100)
            {
                LabMessage.Text =
                    "تأكد من أن طول البيانات لا يتجاوز الحد المسموح.";

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();



                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Intern
                        WHERE Username = @Username
                          AND FileNo <> @FileNo
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Username",
                    username);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                int duplicateUsernameIntern =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateUsernameIntern > 0)
                {
                    LabMessage.Text =
                        "اسم المستخدم مستخدم لحساب آخر.";

                    return;
                }


                cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Supervisor
                        WHERE Username = @Username
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Username",
                    username);


                int duplicateUsernameSupervisor =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateUsernameSupervisor > 0)
                {
                    LabMessage.Text =
                        "اسم المستخدم مستخدم لحساب آخر.";

                    return;
                }


                cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Intern
                        WHERE Mobile = @Mobile
                          AND FileNo <> @FileNo
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Mobile",
                    mobile);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                int duplicateMobileIntern =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateMobileIntern > 0)
                {
                    LabMessage.Text =
                        "رقم الجوال مستخدم لحساب آخر.";

                    return;
                }


                cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Supervisor
                        WHERE Mobile = @Mobile
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Mobile",
                    mobile);


                int duplicateMobileSupervisor =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateMobileSupervisor > 0)
                {
                    LabMessage.Text =
                        "رقم الجوال مستخدم لحساب آخر.";

                    return;
                }


                cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Intern
                        WHERE Email = @Email
                          AND FileNo <> @FileNo
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Email",
                    email);

                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                int duplicateEmailIntern =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateEmailIntern > 0)
                {
                    LabMessage.Text =
                        "البريد الإلكتروني مستخدم لحساب آخر.";

                    return;
                }


                cmd =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Supervisor
                        WHERE Email = @Email
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@Email",
                    email);


                int duplicateEmailSupervisor =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                if (duplicateEmailSupervisor > 0)
                {
                    LabMessage.Text =
                        "البريد الإلكتروني مستخدم لحساب آخر.";

                    return;
                }


                try
                {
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
                Major = @Major,
                Degree = @Degree,
                Username = @Username
            WHERE FileNo = @FileNo
            ",
                            con);


                    updateCmd.Parameters.AddWithValue(
                        "@FirstName",
                        firstName);

                    updateCmd.Parameters.AddWithValue(
                        "@SecondName",
                        secondName);

                    updateCmd.Parameters.AddWithValue(
                        "@ThirdName",
                        thirdName);

                    updateCmd.Parameters.AddWithValue(
                        "@LastName",
                        lastName);

                    updateCmd.Parameters.AddWithValue(
                        "@Mobile",
                        mobile);

                    updateCmd.Parameters.AddWithValue(
                        "@Email",
                        email);

                    updateCmd.Parameters.AddWithValue(
                        "@University",
                        university);

                    updateCmd.Parameters.AddWithValue(
                        "@Major",
                        major);

                    updateCmd.Parameters.AddWithValue(
                        "@Degree",
                        degree);

                    updateCmd.Parameters.AddWithValue(
                        "@Username",
                        username);

                    updateCmd.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);


                    int affected =
                        updateCmd.ExecuteNonQuery();


                    if (affected != 1)
                    {
                        LabMessage.Text =
                            "لم يُعثر على بيانات المتدرب.";

                        return;
                    }
                }
                catch (SqlException ex)
                {

                    if (ex.Number == 2601 ||
                        ex.Number == 2627)
                    {
                        LabMessage.Text =
                            "لا يمكن حفظ البيانات لأن اسم المستخدم أو رقم الجوال أو البريد الإلكتروني مستخدمين بالفعل.";
                    }
                    else
                    {
                        LabMessage.Text =
                            "حدث خطأ أثناء حفظ البيانات. حاول مرة أخرى.";
                    }

                    return;
                }
                catch (Exception)
                {
                    LabMessage.Text =
                        "حدث خطأ أثناء حفظ البيانات. حاول مرة أخرى.";

                    return;
                }


                SetEditMode(false);

            ButSave.Enabled = false;


            LabMessage.ForeColor =
                System.Drawing.Color.Green;

            LabMessage.Text =
                "حُفظت بياناتك!.";


            LoadProfile();
            }
        }


        private void SetEditMode(
            bool editMode)
        {
            TexFName.ReadOnly =
                !editMode;

            TextSName.ReadOnly =
                !editMode;

            TextTName.ReadOnly =
                !editMode;

            TextLName.ReadOnly =
                !editMode;

            TextMobile.ReadOnly =
                !editMode;

            TextEmail.ReadOnly =
                !editMode;

            TextUniversity.ReadOnly =
                !editMode;

            TextMajor.ReadOnly =
                !editMode;

            TextUser.ReadOnly =
                !editMode;


            DropDegree.Enabled =
                editMode;


            TextTrainType.ReadOnly =
                true;

            TextTrainDuration.ReadOnly =
                true;

            TextStartdate.ReadOnly =
                true;

            TextEndDate.ReadOnly =
                true;

            TextStatus.ReadOnly =
                true;


            TextUniAdvisorName.ReadOnly =
                true;

            TextUniAdvisorMobile.ReadOnly =
                true;

            TextUniAdvisorEmail.ReadOnly =
                true;


            ButSave.Enabled =
                editMode;
        }


        private bool IsValidName(
            string value)
        {
            return
                !string.IsNullOrWhiteSpace(value)
                &&
                Regex.IsMatch(
                    value,
                    @"^[A-Za-z\u0600-\u06FF\s]+$");
        }

        private string GetString(
            SqlDataReader reader,
            string columnName)
        {
            if (reader[columnName] ==
                DBNull.Value)
            {
                return "";
            }


            return reader[columnName]
                .ToString()
                .Trim();
        }

        private int GetInt(
            SqlDataReader reader,
            string columnName,
            int defaultValue)
        {
            if (reader[columnName] ==
                DBNull.Value)
            {
                return defaultValue;
            }


            int value;


            if (!int.TryParse(
                reader[columnName].ToString(),
                out value))
            {
                return defaultValue;
            }


            return value;
        }


        private string BuildFullName(
            SqlDataReader reader,
            string firstColumn,
            string secondColumn,
            string thirdColumn,
            string lastColumn)
        {
            string first =
                GetString(
                    reader,
                    firstColumn);

            string second =
                GetString(
                    reader,
                    secondColumn);

            string third =
                GetString(
                    reader,
                    thirdColumn);

            string last =
                GetString(
                    reader,
                    lastColumn);


            return string.Join(
                " ",
                new[]
                {
                    first,
                    second,
                    third,
                    last
                });
        }



        protected void ButLogOut_Click(
            object sender,
            EventArgs e)
        {
            Session.Clear();

            Session.Abandon();

            Response.Redirect(
                "~/trainingWeb/login.aspx");
        }
    }
}