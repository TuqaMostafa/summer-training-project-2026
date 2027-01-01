<%@ Page Title="مشروعي"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="MyProject.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.MyProject" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="project-page">

        <h2>مشروعي</h2>


        <asp:Label
            ID="LabUserProjectRole"
            runat="server">
        </asp:Label>

        <br />

        <asp:Label
            ID="LabProjectStatus"
            runat="server">
        </asp:Label>

        <hr />


        <asp:Label
            ID="LabProjectName"
            runat="server"
            Text="اسم المشروع">
        </asp:Label>

        <br />

        <asp:TextBox
            ID="TextProjectName"
            runat="server"
            Width="400px"
            MaxLength="150">
        </asp:TextBox>

        <asp:RequiredFieldValidator
            ID="ReqProjectName"
            runat="server"
            ControlToValidate="TextProjectName"
            ValidationGroup="Project"
            ErrorMessage="اسم المشروع مطلوب."
            ForeColor="Red"
            Display="Dynamic">
        </asp:RequiredFieldValidator>

        <asp:RegularExpressionValidator
            ID="RegProjectName"
            runat="server"
            ControlToValidate="TextProjectName"
            ValidationGroup="Project"
            ValidationExpression="^[A-Za-z\u0600-\u06FF0-9\s\-_]+$"
            ErrorMessage="اسم المشروع يحتوي على أحرف أو أرقام أو مسافات فقط."
            ForeColor="Red"
            Display="Dynamic">
        </asp:RegularExpressionValidator>

        <br /><br />


        <asp:Label
            ID="LabProjectDescription"
            runat="server"
            Text="وصف المشروع">
        </asp:Label>

        <br />

        <asp:TextBox
            ID="TextProjectDescription"
            runat="server"
            Width="500px"
            Height="120px"
            MaxLength="2000"
            TextMode="MultiLine">
        </asp:TextBox>

        <asp:RequiredFieldValidator
            ID="ReqProjectDescription"
            runat="server"
            ControlToValidate="TextProjectDescription"
            ValidationGroup="Project"
            ErrorMessage="وصف المشروع مطلوب."
            ForeColor="Red"
            Display="Dynamic">
        </asp:RequiredFieldValidator>

        <br />

        <asp:Label
            ID="LabDescriptionLimit"
            runat="server"
            Text="الحد الأقصى: 2000 حرف."
            ForeColor="Gray">
        </asp:Label>

        <br /><br />


    <asp:Button
    ID="ButUpdateProject"
    runat="server"
    Text="حفظ بيانات المشروع"
    ValidationGroup="Project"
    OnClick="ButUpdateProject_Click">
</asp:Button>

        <br /><br />



        <hr />

        <h3>ملف المشروع</h3>

        <asp:Label
            ID="LabUploadInfo"
            runat="server"
            Text="ارفع المشروع بصيغة ZIP فقط، وبحد أقصى 20MB.">
        </asp:Label>

        <br /><br />

        <asp:FileUpload
            ID="FileUpPrpject"
            runat="server" />

     <asp:Button
    ID="ButUploadProject"
    runat="server"
    Text="رفع المشروع"
    CausesValidation="false"
    OnClick="ButUploadProject_Click">
</asp:Button>

        <br /><br />

        <asp:Label
            ID="LabUploadFile"
            runat="server">
        </asp:Label>

        <br /><br />

        <asp:Label
            ID="LabProjectIns"
            runat="server"
            Text="لا يمكن رفع ملف المشروع إلا مرة واحدة فقط. يرجى رفعه بصيغة zip وبحجم 20 ميغابايت على الأكثر. ">
        </asp:Label>

        <hr />

        <h3>تقييم المشروع</h3>

        <asp:Label
            ID="LabGradeStatus"
            runat="server"
            Text="لم يقيَّم المشروع بعد.">
        </asp:Label>

        <br /><br />

        <asp:Label
            ID="LabPrpjectGrade"
            runat="server"
            Text="الدرجة">
        </asp:Label>

        <br />

        <asp:TextBox
            ID="TextGrade"
            runat="server"
            Width="120px"
            ReadOnly="true">
        </asp:TextBox>

        <br /><br />

        <asp:Label
            ID="LabProjectNotes"
            runat="server"
            Text="ملاحظات المشرف">
        </asp:Label>

        <br />

        <asp:TextBox
            ID="TextProjectNotes"
            runat="server"
            Width="500px"
            Height="120px"
            MaxLength="2000"
            TextMode="MultiLine"
            ReadOnly="true">
        </asp:TextBox>

        <br /><br />

        <asp:Label 
    ID="LabProjectMessage" 
    runat="server" 
    CssClass="project-message" />

    </div>

</asp:Content>
