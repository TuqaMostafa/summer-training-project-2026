<%@ Page Title="إنشاء فريق"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="CreateTeam.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.Teams.CreateTeam" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="create-team-page">
    <h2>إنشاء فريق</h2>

    <asp:Label
        ID="LabTeamMessage"
        runat="server"
        ForeColor="Red">
    </asp:Label>

    <br /><br />


    <asp:Label
        ID="LabTeamName"
        runat="server"
        Text="اسم الفريق">
    </asp:Label>

    <br />

    <asp:TextBox
        ID="TextTeamName"
        runat="server"
        MaxLength="100">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        ID="ReqTeamName"
        runat="server"
        ControlToValidate="TextTeamName"
        ValidationGroup="CreateTeam"
        ErrorMessage="أدخل اسم الفريق."
        ForeColor="Red"
        Display="Dynamic">
    </asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator
        ID="RegTeamName"
        runat="server"
        ControlToValidate="TextTeamName"
        ValidationGroup="CreateTeam"
        ValidationExpression="^[A-Za-z\u0600-\u06FF0-9\s\-_]+$"
        ErrorMessage="اسم الفريق يجب أن يحتوي على حروف أو أرقام أو مسافات أو - أو _ فقط."
        ForeColor="Red"
        Display="Dynamic">
    </asp:RegularExpressionValidator>

    <br /><br />



    <asp:Label
        ID="LabGetMembers"
        runat="server"
        Text="أدخل أرقام ملفات الأعضاء الذين تريد دعوتهم">
    </asp:Label>

    <br />

    <asp:Label
        ID="LabTeamMembersIns"
        runat="server"
        Text="يجب إدخال عضو واحد على الأقل، وبحد أقصى أربعة أعضاء."
        ForeColor="Gray">
    </asp:Label>

    <br /><br />


    <asp:TextBox
        ID="TextMember1"
        runat="server"
        MaxLength="10"
        placeholder="رقم ملف العضو الأول">
    </asp:TextBox>

    <asp:RegularExpressionValidator
    ID="RegMember1"
    runat="server"
    ControlToValidate="TextMember1"
    ValidationGroup="CreateTeam"
    ValidationExpression="^\d+$"
    ValidateEmptyText="false"
    ErrorMessage="رقم الملف الأول يجب أن يحتوي على أرقام فقط."
    ForeColor="Red"
    Display="Dynamic">
</asp:RegularExpressionValidator>

    <br />


    <asp:TextBox
        ID="TextMember2"
        runat="server"
        MaxLength="10"
        placeholder="رقم ملف العضو الثاني">
    </asp:TextBox>

    <asp:RegularExpressionValidator
    ID="RegMember2"
    runat="server"
    ControlToValidate="TextMember2"
    ValidationGroup="CreateTeam"
    ValidationExpression="^\d+$"
    ValidateEmptyText="false"
    ErrorMessage="رقم الملف الثاني يجب أن يحتوي على أرقام فقط."
    ForeColor="Red"
    Display="Dynamic">
</asp:RegularExpressionValidator>

    <br />


    <asp:TextBox
        ID="TextMember3"
        runat="server"
        MaxLength="10"
        placeholder="رقم ملف العضو الثالث">
    </asp:TextBox>

    <asp:RegularExpressionValidator
    ID="RegMember3"
    runat="server"
    ControlToValidate="TextMember3"
    ValidationGroup="CreateTeam"
    ValidationExpression="^\d+$"
    ValidateEmptyText="false"
    ErrorMessage="رقم الملف الثالث يجب أن يحتوي على أرقام فقط."
    ForeColor="Red"
    Display="Dynamic">
</asp:RegularExpressionValidator>

    <br />


    <asp:TextBox
        ID="TextMember4"
        runat="server"
        MaxLength="10"
        placeholder="رقم ملف العضو الرابع">
    </asp:TextBox>

        <asp:RegularExpressionValidator
    ID="RegMember4"
    runat="server"
    ControlToValidate="TextMember4"
    ValidationGroup="CreateTeam"
    ValidationExpression="^\d+$"
    ValidateEmptyText="false"
    ErrorMessage="رقم الملف الرابع يجب أن يحتوي على أرقام فقط."
    ForeColor="Red"
    Display="Dynamic">
</asp:RegularExpressionValidator>

    <br /><br />


    <asp:Button
        ID="ButCreateTeam"
        runat="server"
        Text="إنشاء الفريق وإرسال الدعوات"
        ValidationGroup="CreateTeam"
        OnClick="ButCreateTeam_Click">
    </asp:Button>

  </div>

</asp:Content>