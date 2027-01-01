<%@ Page Title="" Language="C#" 
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="ProjectProgress.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.ProjectProcess" %>


<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="project-progress-page">

    <asp:Label
        ID="LabChooseProgress"
        runat="server"
        Text="اختر ما أنجزته من مشروعك">
    </asp:Label>


    <br />
    <br />


    <asp:Label
        ID="LabProgress"
        runat="server"
        Text="نسبة الإنجاز: 0%">
    </asp:Label>


    <br />
    <br />


    <asp:CheckBoxList
        ID="CheckProgress"
        runat="server">
    </asp:CheckBoxList>


    <br />


    <asp:Button
        ID="ButUpdatedProgress"
        runat="server"
        Text="تحديث"
        OnClick="ButUpdatedProgress_Click" />

    </div>

</asp:Content>