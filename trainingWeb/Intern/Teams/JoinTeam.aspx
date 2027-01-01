<%@ Page Title="الانضمام إلى فريق"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="JoinTeam.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.Teams.JoinTeam" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">
    <div class="join-team-page">

    <h2>الانضمام إلى فريق</h2>

    <asp:Label
        ID="LabGetLeaderFile"
        runat="server"
        Text="أدخل رقم ملف قائد الفريق:">
    </asp:Label>

    <br /><br />

    <asp:TextBox
        ID="TextLeaderFile"
        runat="server"
        MaxLength="10">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        ID="ReqLeaderFile"
        runat="server"
        ControlToValidate="TextLeaderFile"
        ValidationGroup="JoinTeam"
        ErrorMessage="أدخل رقم الملف."
        ForeColor="Red"
        Display="Dynamic">
    </asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator
        ID="RegLeaderFile"
        runat="server"
        ControlToValidate="TextLeaderFile"
        ValidationGroup="JoinTeam"
        ValidationExpression="^\d+$"
        ErrorMessage="رقم الملف يجب أن يحتوي على أرقام فقط."
        ForeColor="Red"
        Display="Dynamic">
    </asp:RegularExpressionValidator>

    <br /><br />

    <asp:Button
        ID="ButJoinLeader"
        runat="server"
        Text="إرسال"
        ValidationGroup="JoinTeam"
        OnClick="ButJoinLeader_Click">
    </asp:Button>

    <br /><br />

    <asp:Label
        ID="LabMessage"
        runat="server"
        ForeColor="Red">
    </asp:Label>
        </div>

</asp:Content>
