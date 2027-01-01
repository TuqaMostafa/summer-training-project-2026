using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using tuqa13724App.trainingWeb.Helpers;

namespace tuqa13724App.trainingWeb.Intern
{
    public partial class ChangePassWordIntern : System.Web.UI.Page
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


        protected void CustomNewPass_ServerValidate(
            object source,
            System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            args.IsValid =
                !string.IsNullOrWhiteSpace(args.Value) &&
                Regex.IsMatch(
                    args.Value,
                    @"[A-Za-z]");
        }



        protected void ButChange_Click(
            object sender,
            EventArgs e)
        {
            Page.Validate("ChangePassword");

            if (!Page.IsValid)
            {
                return;
            }


            string oldPassword =
                TextOldPass.Text;

            string newPassword =
                TextNewPass.Text;

            string confirmPassword =
                TextConfirmPass.Text;



            if (string.IsNullOrWhiteSpace(oldPassword))
            {
                LabMessage.Text =
                    "أدخل كلمة السر الحالية.";

                return;
            }


            if (string.IsNullOrWhiteSpace(newPassword))
            {
                LabMessage.Text =
                    "أدخل كلمة السر الجديدة.";

                return;
            }


            if (newPassword.Length < 8)
            {
                LabMessage.Text =
                    "كلمة السر يجب أن تكون 8 أحرف على الأقل.";

                return;
            }


            if (!Regex.IsMatch(
                newPassword,
                @"^[A-Za-z0-9]+$"))
            {
                LabMessage.Text =
                    "كلمة السر يجب أن تحتوي على أحرف إنجليزية وأرقام فقط.";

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
                    "كلمتا السر الجديدتين غير متطابقتين.";

                return;
            }


            int fileNo =
                Convert.ToInt32(
                    Session["FileNo"]);


            string currentPasswordHash = "";


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();



                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT Password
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
                    LabMessage.Text =
                        "تعذر العثور على بيانات المستخدم.";

                    return;
                }


                currentPasswordHash =
                    result.ToString();



                bool oldPasswordValid = false;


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
                        "كلمة السر الجديدة يجب أن تختلف عن الحالية.";

                    return;
                }

                string newPasswordHash =
                    PasswordHelper.HashPassword(
                        newPassword);


                SqlCommand updateCmd =
                    new SqlCommand(
                        @"
                        UPDATE Intern
                        SET Password = @Password
                        WHERE FileNo = @FileNo
                        ",
                        con);


                updateCmd.Parameters.AddWithValue(
                    "@Password",
                    newPasswordHash);


                updateCmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                int affected =
                    updateCmd.ExecuteNonQuery();


                if (affected == 0)
                {
                    LabMessage.Text =
                        "لم تُغيَّر كلمة المرور.";

                    return;
                }
            }


            LabMessage.ForeColor =
                System.Drawing.Color.Green;

            LabMessage.Text =
                " غيرت كلمة المرور!.";


            TextOldPass.Text = "";
            TextNewPass.Text = "";
            TextConfirmPass.Text = "";


            ClientScript.RegisterStartupScript(
                this.GetType(),
                "RedirectAfterChange",
                "setTimeout(function(){ window.location='MyProfile.aspx'; }, 1500);",
                true);
        }
    }
}