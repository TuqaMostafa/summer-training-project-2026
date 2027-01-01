<%@ Page Title="" Language="C#" MasterPageFile="~/trainingWeb/Intern/Intern.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="tuqa13724App.trainingWeb.Intern.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="intern-home">

        <asp:Label
            ID="LabHelloIntern"
            runat="server"
            Text="أهلا"
            CssClass="intern-welcome">
        </asp:Label>


        <div class="intern-progress-section">

            <asp:Label
                ID="LabProjectTitle"
                runat="server"
                Text="اكتمال مشروعك"
                CssClass="intern-section-title">
            </asp:Label>

            <asp:Label
                ID="LabProjectMoon"
                runat="server"
                Text="ا"
                CssClass="intern-section-info">
            </asp:Label>

            <div class="intern-progress">

                <div id="ProjectProgressBar"
                     runat="server"
                     class="intern-progress-fill"
                     role="progressbar"
                     style="width:75%;">
                    75%
                </div>

            </div>

            <asp:Label
                ID="LabLastUpdate"
                runat="server"
                Text="التاريخ"
                CssClass="intern-update-date">
            </asp:Label>

            <asp:Button
                ID="ButUpdateProgress"
                runat="server"
                Text="تحديث الإنجاز"
                OnClick="UpdateProjectProcess"
                CssClass="small-button">
            </asp:Button>

        </div>


        <div class="intern-progress-section">

            <asp:Label
                ID="LabTrainTime"
                runat="server"
                Text="المتبقي على انتهاء التدريب"
                CssClass="intern-section-title">
            </asp:Label>

            <div class="intern-progress">

                <div id="TrainDays"
                     runat="server"
                     class="intern-progress-fill"
                     role="progressbar"
                     style="width:75%;">
                    75%
                </div>

            </div>

            <asp:Label
                ID="LabTrainDaysLeft"
                runat="server"
                Text="كذا يوم متبقي"
                CssClass="intern-update-date">
            </asp:Label>

        </div>

    </div>

</asp:Content>