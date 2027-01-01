using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Supervisor
{
    public partial class ChangePassWordAdvisor : System.Web.UI.Page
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
                    "~/login.aspx");

                return;
            }
        }


        protected void CustomNewPassword_ServerValidate(
            object source,
            System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid =
                !string.IsNullOrWhiteSpace(args.Value)
                &&
                Regex.IsMatch(
                    args.Value,
                    @"[A-Za-z]");
        }



        protected void ButChangePassword_Click(
            object sender,
            EventArgs e)
        {
            LabMessage.Text = "";


            Page.Validate("ChangePassword");


            if (!Page.IsValid)
            {
                return;
            }

            string oldPassword =
                TextOldPassword.Text;

            string newPassword =
                TextNewPassword.Text;

            string confirmPassword =
                TextConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(
                oldPassword))
            {
                LabMessage.Text =
                    "أدخل كلمة السر الحالية.";

                return;
            }


            if (oldPassword.Length > 100)
            {
                LabMessage.Text =
                    "كلمة السر الحالية غير صحيحة.";

                return;
            }


            if (string.IsNullOrWhiteSpace(
                newPassword))
            {
                LabMessage.Text =
                    "أدخل كلمة السر الجديدة.";

                return;
            }


            if (newPassword.Length < 8 ||
                newPassword.Length > 100)
            {
                LabMessage.Text =
                    "كلمة السر يجب أن تكون من 8 إلى 100 حرف.";

                return;
            }


            if (!Regex.IsMatch(
                newPassword,
                @"^[A-Za-z0-9]+$"))
            {
                LabMessage.Text =
                    "كلمة السر يجب أن تحتوي على حروف إنجليزية وأرقام فقط.";

                return;
            }


            if (!Regex.IsMatch(
                newPassword,
                @"[A-Za-z]"))
            {
                LabMessage.Text =
                    "كلمة السر يجب أن تحتوي على حرف إنجليزي واحد على الأقل.";

                return;
            }


            if (!string.Equals(
                newPassword,
                confirmPassword,
                StringComparison.Ordinal))
            {
                LabMessage.Text =
                    "كلمتا السر الجديدتان غير متطابقتين.";

                return;
            }


            int supervisorID;


            if (Session["SupervisorID"] == null ||
                !int.TryParse(
                    Session["SupervisorID"].ToString(),
                    out supervisorID) ||
                supervisorID <= 0)
            {
                Session.Clear();

                Response.Redirect(
                    "~/login.aspx");

                return;
            }


            string currentPasswordHash =
                "";


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();

                SqlCommand getPasswordCmd =
                    new SqlCommand(
                        @"
                        SELECT Password
                        FROM Supervisor
                        WHERE SupervisorID =
                              @SupervisorID
                        ",
                        con);


                getPasswordCmd.Parameters.AddWithValue(
                    "@SupervisorID",
                    supervisorID);


                object result =
                    getPasswordCmd.ExecuteScalar();


                if (result == null ||
                    result == DBNull.Value)
                {
                    LabMessage.Text =
                        "تعذر العثور على بيانات المستخدم.";

                    return;
                }


                currentPasswordHash =
                    result.ToString();

                bool oldPasswordValid =
                    false;


                if (currentPasswordHash.StartsWith(
                    "PBKDF2|",
                    StringComparison.Ordinal))
                {
                    oldPasswordValid =
                        PasswordHelper.VerifyPassword(
                            oldPassword,
                            currentPasswordHash);
                }
                else
                {
                    oldPasswordValid =
                        string.Equals(
                            currentPasswordHash,
                            oldPassword,
                            StringComparison.Ordinal);
                }


                if (!oldPasswordValid)
                {
                    LabMessage.Text =
                        "كلمة السر الحالية غير صحيحة.";

                    return;
                }



                bool samePassword =
                    false;


                if (currentPasswordHash.StartsWith(
                    "PBKDF2|",
                    StringComparison.Ordinal))
                {
                    samePassword =
                        PasswordHelper.VerifyPassword(
                            newPassword,
                            currentPasswordHash);
                }
                else
                {
                    samePassword =
                        string.Equals(
                            currentPasswordHash,
                            newPassword,
                            StringComparison.Ordinal);
                }


                if (samePassword)
                {
                    LabMessage.Text =
                        "كلمة السر الجديدة يجب أن تكون مختلفة عن الحالية.";

                    return;
                }

                string newPasswordHash =
                    PasswordHelper.HashPassword(
                        newPassword);



                SqlCommand updateCmd =
                    new SqlCommand(
                        @"
                        UPDATE Supervisor
                        SET Password = @Password
                        WHERE SupervisorID =
                              @SupervisorID
                        ",
                        con);


                updateCmd.Parameters.AddWithValue(
                    "@Password",
                    newPasswordHash);


                updateCmd.Parameters.AddWithValue(
                    "@SupervisorID",
                    supervisorID);


                int affected =
                    updateCmd.ExecuteNonQuery();


                if (affected != 1)
                {
                    LabMessage.Text =
                        "لم تغير كلمة السر.";

                    return;
                }
            }



            LabMessage.ForeColor =
                System.Drawing.Color.Green;


            LabMessage.Text =
                "غيرت كلمة السر!.";


            TextOldPassword.Text = "";
            TextNewPassword.Text = "";
            TextConfirmPassword.Text = "";
        }
    }
}