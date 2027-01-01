using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace tuqa13724App.trainingWeb.Supervisor
{
    public partial class Home : System.Web.UI.Page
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


            if (!IsPostBack)
            {
                LoadHome();
            }
        }



        private void LoadHome()
        {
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


            using (SqlConnection con =
                   new SqlConnection(cs))
            {
                con.Open();


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT
                               FirstName,
                               LastName

                           FROM Supervisor

                           WHERE SupervisorID =
                                 @SupervisorID
                           ",
                           con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SupervisorID",
                        supervisorID);


                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            Session.Clear();

                            Response.Redirect(
                                "~/login.aspx");

                            return;
                        }


                        LabHelloAdmin.Text =
                            "أهلًا، " +
                            reader["FirstName"] +
                            " " +
                            reader["LastName"];
                    }
                }


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)
                           FROM Intern
                           WHERE Status = 1
                           ",
                           con))
                {
                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());


                    LabInternCount.Text =
                        count.ToString();
                }



                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)
                           FROM Batches
                           WHERE IsArchived = 0
                           ",
                           con))
                {
                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());


                    LabBatchCount.Text =
                        count.ToString();
                }

                int uploadedProjects;


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)

                           FROM Projects P

                           INNER JOIN Intern I
                               ON P.FileNo =
                                  I.FileNo

                           WHERE P.Status <> 2

                             AND I.Status = 1
                           ",
                           con))
                {
                    uploadedProjects =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());


                    LabUploadedProject.Text =
                        uploadedProjects.ToString();
                }



                int needEvaluation;


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)

                           FROM Projects P

                           INNER JOIN Intern I
                               ON P.FileNo =
                                  I.FileNo

                           WHERE P.Status = 0

                             AND I.Status = 1
                           ",
                           con))
                {
                    needEvaluation =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());


                    LabNeedEvaluation.Text =
                        needEvaluation.ToString();
                }



                int evaluated;


                using (SqlCommand cmd =
                       new SqlCommand(
                           @"
                           SELECT COUNT(*)

                           FROM Projects P

                           INNER JOIN Intern I
                               ON P.FileNo =
                                  I.FileNo

                           WHERE P.Status = 1

                             AND I.Status = 1
                           ",
                           con))
                {
                    evaluated =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());


                    LabEvaluatedProject.Text =
                        evaluated.ToString();
                }



                int completedProjects =
                    GetCompletedCurrentProjectsCount(
                        con);


                LabCompletedProject.Text =
                    completedProjects.ToString();


                int totalSubmitted =
                    needEvaluation +
                    evaluated;


                int evaluationPercentage =
                    0;


                if (totalSubmitted > 0)
                {
                    evaluationPercentage =
                        evaluated * 100 /
                        totalSubmitted;
                }


                if (evaluationPercentage < 0)
                {
                    evaluationPercentage = 0;
                }


                if (evaluationPercentage > 100)
                {
                    evaluationPercentage = 100;
                }


                ProjectEvaluationBar.Attributes["style"] =
                    "height:25px; width:" +
                    evaluationPercentage +
                    "%;";


                LabProjectStatusText.Text =
                    " قيمت  " +
                    evaluated +
                    " من  " +
                    totalSubmitted +
                    " مشروع مرفوع.";
            }
        }


        private int GetCompletedCurrentProjectsCount(
            SqlConnection con)
        {
            int count = 0;


            DataTable interns =
                new DataTable();


            using (SqlCommand cmd =
                   new SqlCommand(
                       @"
                       SELECT
                           FileNo,
                           TrainStartDate,
                           TrainDuration,
                           TeamID

                       FROM Intern

                       WHERE Status = 1
                       ",
                       con))
            {
                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(cmd))
                {
                    adapter.Fill(interns);
                }
            }


            HashSet<string> countedProjects =
                new HashSet<string>();


            foreach (DataRow row
                     in interns.Rows)
            {
                int fileNo;


                if (!int.TryParse(
                    row["FileNo"].ToString(),
                    out fileNo) ||
                    fileNo <= 0)
                {
                    continue;
                }


                DateTime startDate;


                if (row["TrainStartDate"] ==
                    DBNull.Value ||
                    !DateTime.TryParse(
                        row["TrainStartDate"].ToString(),
                        out startDate))
                {
                    continue;
                }


                int duration;


                if (row["TrainDuration"] ==
                    DBNull.Value ||
                    !int.TryParse(
                        row["TrainDuration"].ToString(),
                        out duration))
                {
                    continue;
                }


                int currentProject =
                    GetCurrentProjectNumber(
                        startDate,
                        duration);


                int projectOwnerFileNo =
                    fileNo;


                string projectKey;


                if (row["TeamID"] !=
                    DBNull.Value)
                {
                    int teamID;


                    if (!int.TryParse(
                        row["TeamID"].ToString(),
                        out teamID) ||
                        teamID <= 0)
                    {
                        continue;
                    }



                    int leaderFileNo =
                        GetTeamLeaderFileNo(
                            con,
                            teamID);


                    if (leaderFileNo <= 0)
                    {
                        continue;
                    }


                    projectOwnerFileNo =
                        leaderFileNo;


                    projectKey =
                        "TEAM_" +
                        teamID +
                        "_PROJECT_" +
                        currentProject;
                }
                else
                {

                    projectKey =
                        "INTERN_" +
                        fileNo +
                        "_PROJECT_" +
                        currentProject;
                }



                if (countedProjects.Contains(
                    projectKey))
                {
                    continue;
                }


                bool projectExists =
                    CurrentProjectExists(
                        con,
                        projectOwnerFileNo,
                        currentProject);


                if (!projectExists)
                {
                    continue;
                }

                bool completed =
                    IsProjectRequirementsComplete(
                        con,
                        projectOwnerFileNo,
                        currentProject,
                        row["TeamID"]);


                if (completed)
                {
                    count++;

                    countedProjects.Add(
                        projectKey);
                }
            }


            return count;
        }



        private int GetCurrentProjectNumber(
            DateTime startDate,
            int duration)
        {
            startDate =
                startDate.Date;


            int currentProject = 1;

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


            return currentProject;
        }

        private int GetTeamLeaderFileNo(
            SqlConnection con,
            int teamID)
        {
            using (SqlCommand cmd =
                   new SqlCommand(
                       @"
                       SELECT LeaderFileNo

                       FROM Teams

                       WHERE TeamID =
                             @TeamID
                       ",
                       con))
            {
                cmd.Parameters.AddWithValue(
                    "@TeamID",
                    teamID);


                object result =
                    cmd.ExecuteScalar();


                if (result == null ||
                    result == DBNull.Value)
                {
                    return 0;
                }


                int leaderFileNo;


                if (!int.TryParse(
                    result.ToString(),
                    out leaderFileNo) ||
                    leaderFileNo <= 0)
                {
                    return 0;
                }


                return leaderFileNo;
            }
        }


        private bool CurrentProjectExists(
            SqlConnection con,
            int projectOwnerFileNo,
            int currentProject)
        {
            using (SqlCommand cmd =
                   new SqlCommand(
                       @"
                       SELECT COUNT(*)

                       FROM Projects

                       WHERE FileNo =
                             @FileNo

                         AND ProjectNumber =
                             @ProjectNumber

                         AND Status <> 2
                       ",
                       con))
            {
                cmd.Parameters.AddWithValue(
                    "@FileNo",
                    projectOwnerFileNo);


                cmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);


                int count =
                    Convert.ToInt32(
                        cmd.ExecuteScalar());


                return count > 0;
            }
        }

        private bool IsProjectRequirementsComplete(
            SqlConnection con,
            int projectOwnerFileNo,
            int currentProject,
            object teamValue)
        {

            int totalRequirements;


            using (SqlCommand totalCmd =
                   new SqlCommand(
                       @"
                       SELECT COUNT(*)

                       FROM Requirements

                       WHERE ProjectNumber =
                             @ProjectNumber
                       ",
                       con))
            {
                totalCmd.Parameters.AddWithValue(
                    "@ProjectNumber",
                    currentProject);


                totalRequirements =
                    Convert.ToInt32(
                        totalCmd.ExecuteScalar());
            }

            if (totalRequirements <= 0)
            {
                return false;
            }


            int completedRequirements;


            if (teamValue == null ||
                teamValue == DBNull.Value)
            {
                using (SqlCommand completedCmd =
                       new SqlCommand(
                           @"
                           SELECT
                               COUNT(
                                   DISTINCT IR.RequirementID
                               )

                           FROM InternRequirement IR

                           INNER JOIN Requirements R
                               ON IR.RequirementID =
                                  R.RequirementID

                           WHERE IR.FileNo =
                                 @FileNo

                             AND IR.IsCompleted = 1

                             AND R.ProjectNumber =
                                 @ProjectNumber
                           ",
                           con))
                {
                    completedCmd.Parameters.AddWithValue(
                        "@FileNo",
                        projectOwnerFileNo);


                    completedCmd.Parameters.AddWithValue(
                        "@ProjectNumber",
                        currentProject);


                    completedRequirements =
                        Convert.ToInt32(
                            completedCmd.ExecuteScalar());
                }
            }


            else
            {
                int teamID;


                if (!int.TryParse(
                    teamValue.ToString(),
                    out teamID) ||
                    teamID <= 0)
                {
                    return false;
                }


                using (SqlCommand completedCmd =
                       new SqlCommand(
                           @"
                           SELECT
                               COUNT(
                                   DISTINCT IR.RequirementID
                               )

                           FROM InternRequirement IR

                           INNER JOIN Intern I
                               ON IR.FileNo =
                                  I.FileNo

                           INNER JOIN Requirements R
                               ON IR.RequirementID =
                                  R.RequirementID

                           WHERE I.TeamID =
                                 @TeamID

                             AND IR.IsCompleted = 1

                             AND R.ProjectNumber =
                                 @ProjectNumber
                           ",
                           con))
                {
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
            }

            return completedRequirements >=
                   totalRequirements;
        }
    }
}
