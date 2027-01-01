using System;
using System.Configuration;
using System.Data.SqlClient;

namespace tuqa13724App.trainingWeb.Intern
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(
            object sender,
            EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }


            if (Session["FileNo"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }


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


            string cs =
                ConfigurationManager
                    .ConnectionStrings["tuqa13724"]
                    .ConnectionString;


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                SqlCommand cmd =
                    new SqlCommand(
                        @"
                        SELECT
                            FirstName,
                            TrainStartDate,
                            TrainEndDate,
                            TrainDuration,
                            TeamID,
                            Status
                        FROM Intern
                        WHERE FileNo = @FileNo
                        ",
                        con);


                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    fileNo);


                string firstName = "";
                DateTime startDate;
                DateTime endDate;
                int trainDuration;
                int? teamID = null;
                int status;


                using (SqlDataReader reader =
                       cmd.ExecuteReader())
                {

                    if (!reader.Read())
                    {
                        LabHelloIntern.Text =
                            "تعذر العثور على بيانات المتدرب.";

                        return;
                    }



                    firstName =
                        reader["FirstName"] == DBNull.Value
                            ? ""
                            : reader["FirstName"].ToString();



                    if (reader["TrainStartDate"] ==
                        DBNull.Value ||
                        !DateTime.TryParse(
                            reader["TrainStartDate"].ToString(),
                            out startDate))
                    {
                        LabHelloIntern.Text =
                            "بيانات تاريخ بداية التدريب غير صحيحة.";

                        return;
                    }


                    startDate =
                        startDate.Date;


                    if (reader["TrainEndDate"] ==
                        DBNull.Value ||
                        !DateTime.TryParse(
                            reader["TrainEndDate"].ToString(),
                            out endDate))
                    {
                        LabHelloIntern.Text =
                            "بيانات تاريخ نهاية التدريب غير صحيحة.";

                        return;
                    }


                    endDate =
                        endDate.Date;


                    if (reader["TrainDuration"] ==
                        DBNull.Value ||
                        !int.TryParse(
                            reader["TrainDuration"].ToString(),
                            out trainDuration))
                    {
                        LabHelloIntern.Text =
                            "بيانات مدة التدريب غير صحيحة.";

                        return;
                    }


                    if (trainDuration != 2 &&
                        trainDuration != 3 &&
                        trainDuration != 6)
                    {
                        LabHelloIntern.Text =
                            "مدة التدريب المسجلة غير صحيحة.";

                        return;
                    }


                    if (reader["Status"] ==
                        DBNull.Value ||
                        !int.TryParse(
                            reader["Status"].ToString(),
                            out status))
                    {
                        LabHelloIntern.Text =
                            "حالة التدريب غير صحيحة.";

                        return;
                    }



                    if (reader["TeamID"] != DBNull.Value)
                    {
                        int parsedTeamID;

                        if (int.TryParse(
                            reader["TeamID"].ToString(),
                            out parsedTeamID) &&
                            parsedTeamID > 0)
                        {
                            teamID = parsedTeamID;
                        }
                    }
                }

                if (status == -1)
                {
                    LabHelloIntern.Text =
                        "هذا الحساب مؤرشف.";

                    LabProjectMoon.Text = "";
                    LabLastUpdate.Text = "";
                    LabTrainDaysLeft.Text = "";

                    ProjectProgressBar.Attributes["style"] =
                        "width:0%;";

                    ProjectProgressBar.InnerText =
                        "0%";

                    TrainDays.Attributes["style"] =
                        "width:0%;";

                    TrainDays.InnerText =
                        "0%";

                    return;
                }



                LabHelloIntern.Text =
                    "أهلًا، " +
                    firstName;


                int currentProject = 1;


                if (trainDuration == 3)
                {
                    DateTime project2Date =
                        startDate.AddMonths(2);

                    if (DateTime.Today >= project2Date)
                    {
                        currentProject = 2;
                    }
                }
                else if (trainDuration == 6)
                {
                    DateTime project2Date =
                        startDate.AddMonths(2);

                    DateTime project3Date =
                        startDate.AddMonths(4);


                    if (DateTime.Today >= project3Date)
                    {
                        currentProject = 3;
                    }
                    else if (DateTime.Today >= project2Date)
                    {
                        currentProject = 2;
                    }
                }


                LabProjectTitle.Text =
                    "اكتمال مشروعك";


                LabProjectMoon.Text =
                    "المشروع الحالي: " +
                    currentProject;



                SqlCommand cmdTotal =
                    new SqlCommand(
                        @"
                        SELECT COUNT(*)
                        FROM Requirements
                        WHERE ProjectNumber = @ProjectNumber
                        ",
                        con);


                cmdTotal.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);


                int totalRequirements =
                    Convert.ToInt32(
                        cmdTotal.ExecuteScalar());


                int completedRequirements = 0;


                if (!teamID.HasValue)
                {
                    SqlCommand cmdCompleted =
                        new SqlCommand(
                            @"
                            SELECT COUNT(DISTINCT IR.RequirementID)
                            FROM InternRequirement IR
                            INNER JOIN Requirements R
                                ON IR.RequirementID =
                                   R.RequirementID
                            WHERE IR.FileNo = @FileNo
                              AND R.ProjectNumber =
                                  @ProjectNumber
                              AND IR.IsCompleted = 1
                            ",
                            con);


                    cmdCompleted.Parameters.AddWithValue(
                        "@FileNo",
                        fileNo);


                    cmdCompleted.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);


                    completedRequirements =
                        Convert.ToInt32(
                            cmdCompleted.ExecuteScalar());
                }


                else
                {
                    SqlCommand cmdCompleted =
                        new SqlCommand(
                            @"
                            SELECT COUNT(DISTINCT IR.RequirementID)
                            FROM InternRequirement IR
                            INNER JOIN Intern I
                                ON IR.FileNo = I.FileNo
                            INNER JOIN Requirements R
                                ON IR.RequirementID =
                                   R.RequirementID
                            WHERE I.TeamID = @TeamID
                              AND R.ProjectNumber =
                                  @ProjectNumber
                              AND IR.IsCompleted = 1
                            ",
                            con);


                    cmdCompleted.Parameters.AddWithValue(
                        "@TeamID",
                        teamID.Value);


                    cmdCompleted.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);


                    completedRequirements =
                        Convert.ToInt32(
                            cmdCompleted.ExecuteScalar());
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


                int percentage = 0;


                if (totalRequirements > 0)
                {
                    percentage =
                        completedRequirements *
                        100 /
                        totalRequirements;
                }

                ProjectProgressBar.Attributes["style"] =
                    "width:" +
                    percentage +
                    "%;";


                ProjectProgressBar.InnerText =
                    percentage +
                    "%";


                if (percentage == 100)
                {
                    LabProjectMoon.Text = "🌕";
                }
                else if (percentage >= 75)
                {
                    LabProjectMoon.Text = "🌔";
                }
                else if (percentage >= 50)
                {
                    LabProjectMoon.Text = "🌓";
                }
                else if (percentage >= 25)
                {
                    LabProjectMoon.Text = "🌒";
                }
                else if (percentage > 0)
                {
                    LabProjectMoon.Text = "🌒";
                }
                else
                {
                    LabProjectMoon.Text = "🌑";
                }



                DateTime calculatedEndDate =
                    startDate
                        .AddMonths(trainDuration);


                if (endDate != calculatedEndDate.Date)
                {
                    endDate =
                        calculatedEndDate.Date;
                }


                int totalDays =
                    (endDate.Date -
                     startDate.Date).Days + 1;


                if (totalDays < 1)
                {
                    LabTrainDaysLeft.Text =
                        "بيانات مدة التدريب غير صحيحة.";

                    TrainDays.Attributes["style"] =
                        "width:0%;";

                    TrainDays.InnerText =
                        "0%";

                    return;
                }


                int passedDays =
                    (DateTime.Today -
                     startDate.Date).Days + 1;


                if (passedDays < 0)
                {
                    passedDays = 0;
                }


                if (passedDays > totalDays)
                {
                    passedDays =
                        totalDays;
                }


                int trainPercentage =
                    passedDays *
                    100 /
                    totalDays;



                int daysLeft =
                    (endDate.Date -
                     DateTime.Today).Days;


                if (daysLeft < 0)
                {
                    daysLeft = 0;
                }


                TrainDays.Attributes["style"] =
                    "width:" +
                    trainPercentage +
                    "%;";


                TrainDays.InnerText =
                    trainPercentage +
                    "%";


                LabTrainDaysLeft.Text =
                    "المتبقي: " +
                    daysLeft +
                    " يوم";


                LabLastUpdate.Text =
                    completedRequirements +
                    " / " +
                    totalRequirements +
                    " = " +
                    percentage +
                    "%";
            }
        }


        protected void UpdateProjectProcess(
            object sender,
            EventArgs e)
        {
            if (Session["FileNo"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }


            Response.Redirect(
                "ProjectProgress.aspx");
        }
    }
}
