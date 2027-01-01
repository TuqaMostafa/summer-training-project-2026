using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace tuqa13724App.trainingWeb.Supervisor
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
            if (Session["SupervisorID"] == null)
            {
                Response.Redirect(
                    "~/trainingWeb/login.aspx");

                return;
            }


            if (!IsPostBack)
            {
                LoadProfile();

                SetEditMode(false);
            }
        }

        private void LoadProfile()
        {
            int supervisorID;


            if (!TryGetCurrentSupervisorID(
                out supervisorID))
            {
                Session.Clear();
                Session.Abandon();

                Response.Redirect(
                    "~/trainingWeb/login.aspx");

                return;
            }


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT
                               FirstName,
                               SecondName,
                               ThirdName,
                               LastName,
                               Mobile,
                               Email,
                               Position,
                               Username
                           FROM Supervisor
                           WHERE SupervisorID = @SupervisorID
                           ",
                           con))
                {
                    cmd.Parameters.Add(
                        "@SupervisorID",
                        System.Data.SqlDbType.Int)
                        .Value = supervisorID;


                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            Session.Clear();
                            Session.Abandon();

                            Response.Redirect(
                                "~/trainingWeb/login.aspx");

                            return;
                        }


                        TexFName.Text =
                            GetString(
                                reader,
                                "FirstName");

                        TextSName.Text =
                            GetString(
                                reader,
                                "SecondName");

                        TextTName.Text =
                            GetString(
                                reader,
                                "ThirdName");

                        TextLName.Text =
                            GetString(
                                reader,
                                "LastName");

                        TextMobile.Text =
                            GetString(
                                reader,
                                "Mobile");

                        TextEmail.Text =
                            GetString(
                                reader,
                                "Email");

                        TextPosition.Text =
                            GetString(
                                reader,
                                "Position");

                        TextUser.Text =
                            GetString(
                                reader,
                                "Username");
                    }
                }
            }
        }
        private bool TryGetCurrentSupervisorID(
            out int supervisorID)
        {
            supervisorID = 0;


            if (Session["SupervisorID"] == null)
            {
                return false;
            }


            if (!int.TryParse(
                Session["SupervisorID"].ToString(),
                out supervisorID))
            {
                return false;
            }


            return supervisorID > 0;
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

            TextPosition.ReadOnly =
                !editMode;

            TextUser.ReadOnly =
                !editMode;


            ButSave.Enabled =
                editMode;
        }


        protected void ButEdit_Click(
            object sender,
            EventArgs e)
        {
            SetEditMode(true);


            LabMessage.ForeColor =
                System.Drawing.Color.Black;


            LabMessage.Text =
                "يمكنك تعديل جميع بياناتك الآن.";
        }

        private bool IsValueUsed(
            SqlConnection con,
            string columnName,
            string value,
            int supervisorID)
        {
            string query =
                @"
                SELECT COUNT(*)
                FROM
                (
                    SELECT " + columnName + @" AS Value
                    FROM Intern

                    UNION ALL

                    SELECT " + columnName + @" AS Value
                    FROM Supervisor
                    WHERE SupervisorID <> @SupervisorID

                ) U

                WHERE U.Value = @Value
                ";


            using (SqlCommand cmd =
                   new SqlCommand(
                       query,
                       con))
            {
                cmd.Parameters.Add(
                    "@Value",
                    System.Data.SqlDbType.NVarChar)
                    .Value = value;


                cmd.Parameters.Add(
                    "@SupervisorID",
                    System.Data.SqlDbType.Int)
                    .Value = supervisorID;


                int count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                return count > 0;
            }
        }



        protected void ButSave_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("Profile");


            if (!Page.IsValid)
            {
                SetEditMode(true);

                return;
            }


            int supervisorID;


            if (!TryGetCurrentSupervisorID(
                out supervisorID))
            {
                Session.Clear();
                Session.Abandon();

                Response.Redirect(
                    "~/trainingWeb/login.aspx");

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

            string position =
                TextPosition.Text.Trim();

            string username =
                TextUser.Text.Trim();


            if (!IsValidName(firstName) ||
                !IsValidName(secondName) ||
                !IsValidName(thirdName) ||
                !IsValidName(lastName))
            {
                ShowError(
                    "الأسماء يجب أن تحتوي على حروف ومسافات فقط.");

                return;
            }


            if (!Regex.IsMatch(
                mobile,
                @"^05[0-9]{8}$"))
            {
                ShowError(
                    "رقم الجوال يجب أن يكون 10 أرقام ويبدأ بـ 05.");

                return;
            }


            if (!Regex.IsMatch(
                email,
                @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
            {
                ShowError(
                    "أدخل بريدًا إلكترونيًا صحيحًا.");

                return;
            }


            if (!IsValidName(position))
            {
                ShowError(
                    "المسمى الوظيفي يجب أن يحتوي على حروف ومسافات فقط.");

                return;
            }


            if (!Regex.IsMatch(
                username,
                @"^(?=.*[A-Za-z])[A-Za-z0-9_]{3,50}$"))
            {
                ShowError(
                    "اسم المستخدم يجب أن يكون من 3 إلى 50 رمزًا، ويحتوي على حرف إنجليزي واحد على الأقل، ويسمح بالأرقام و _ فقط.");

                return;
            }

            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                if (IsValueUsed(
                    con,
                    "Mobile",
                    mobile,
                    supervisorID))
                {
                    ShowError(
                        "رقم الجوال مستخدم من قبل حساب آخر.");

                    return;
                }



                if (IsValueUsed(
                    con,
                    "Email",
                    email,
                    supervisorID))
                {
                    ShowError(
                        "البريد الإلكتروني مستخدم من قبل حساب آخر.");

                    return;
                }



                if (IsValueUsed(
                    con,
                    "Username",
                    username,
                    supervisorID))
                {
                    ShowError(
                        "اسم المستخدم مستخدم من قبل حساب آخر.");

                    return;
                }


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           UPDATE Supervisor
                           SET
                               FirstName = @FirstName,
                               SecondName = @SecondName,
                               ThirdName = @ThirdName,
                               LastName = @LastName,
                               Mobile = @Mobile,
                               Email = @Email,
                               Position = @Position,
                               Username = @Username
                           WHERE SupervisorID = @SupervisorID
                           ",
                           con))
                {
                    cmd.Parameters.Add(
                        "@FirstName",
                        System.Data.SqlDbType.NVarChar)
                        .Value = firstName;

                    cmd.Parameters.Add(
                        "@SecondName",
                        System.Data.SqlDbType.NVarChar)
                        .Value = secondName;

                    cmd.Parameters.Add(
                        "@ThirdName",
                        System.Data.SqlDbType.NVarChar)
                        .Value = thirdName;

                    cmd.Parameters.Add(
                        "@LastName",
                        System.Data.SqlDbType.NVarChar)
                        .Value = lastName;

                    cmd.Parameters.Add(
                        "@Mobile",
                        System.Data.SqlDbType.NVarChar)
                        .Value = mobile;

                    cmd.Parameters.Add(
                        "@Email",
                        System.Data.SqlDbType.NVarChar)
                        .Value = email;

                    cmd.Parameters.Add(
                        "@Position",
                        System.Data.SqlDbType.NVarChar)
                        .Value = position;

                    cmd.Parameters.Add(
                        "@Username",
                        System.Data.SqlDbType.NVarChar)
                        .Value = username;

                    cmd.Parameters.Add(
                        "@SupervisorID",
                        System.Data.SqlDbType.Int)
                        .Value = supervisorID;


                    int affected =
                        cmd.ExecuteNonQuery();


                    if (affected != 1)
                    {
                        ShowError(
                            "لم تُحفظ التعديلات.");

                        return;
                    }
                }
            }


            SetEditMode(false);


            LabMessage.ForeColor =
                System.Drawing.Color.Green;


            LabMessage.Text =
                "حُفظت جميع التعديلات!.";


            LoadProfile();
        }


        private bool IsValidName(
            string value)
        {
            return
                !string.IsNullOrWhiteSpace(
                    value)
                &&
                Regex.IsMatch(
                    value,
                    @"^[A-Za-z\u0600-\u06FF\s]{1,100}$");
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

        private void ShowError(
            string message)
        {
            SetEditMode(true);


            LabMessage.ForeColor =
                System.Drawing.Color.Red;


            LabMessage.Text =
                message;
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