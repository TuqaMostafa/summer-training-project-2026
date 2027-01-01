<%@ Page Title="معلوماتي"
    Language="C#"
    MasterPageFile="~/trainingWeb/Supervisor/Supervisor.master"
    AutoEventWireup="true"
    CodeBehind="MyProfile.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Supervisor.MyProfile" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="supervisor-profile-page">

        <h2>معلوماتي</h2>

        <asp:Label
            ID="LabMessage"
            runat="server"
            CssClass="supervisor-profile-message">
        </asp:Label>

        <div class="supervisor-profile-section">

            <h3>المعلومات الشخصية</h3>

            <div class="supervisor-profile-grid">

                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabFName"
                        runat="server"
                        Text="الاسم">
                    </asp:Label>

                    <asp:TextBox
                        ID="TexFName"
                        runat="server"
                        ReadOnly="true">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqFName"
                        runat="server"
                        ControlToValidate="TexFName"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل الاسم."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegFName"
                        runat="server"
                        ControlToValidate="TexFName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]{1,100}$"
                        ErrorMessage="الاسم يجب أن يحتوي على حروف ومسافات فقط."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>

                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabSName"
                        runat="server"
                        Text="اسم الأب">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextSName"
                        runat="server"
                        ReadOnly="true">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqSName"
                        runat="server"
                        ControlToValidate="TextSName"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل اسم الأب."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegSName"
                        runat="server"
                        ControlToValidate="TextSName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]{1,100}$"
                        ErrorMessage="اسم الأب يجب أن يحتوي على حروف ومسافات فقط."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>


                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabTName"
                        runat="server"
                        Text="اسم الجد">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextTName"
                        runat="server"
                        ReadOnly="true">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqTName"
                        runat="server"
                        ControlToValidate="TextTName"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل اسم الجد."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegTName"
                        runat="server"
                        ControlToValidate="TextTName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]{1,100}$"
                        ErrorMessage="اسم الجد يجب أن يحتوي على حروف ومسافات فقط."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>



                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabLName"
                        runat="server"
                        Text="العائلة">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextLName"
                        runat="server"
                        ReadOnly="true">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqLName"
                        runat="server"
                        ControlToValidate="TextLName"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل اسم العائلة."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegLName"
                        runat="server"
                        ControlToValidate="TextLName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]{1,100}$"
                        ErrorMessage="اسم العائلة يجب أن يحتوي على حروف ومسافات فقط."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>


                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabMobile"
                        runat="server"
                        Text="رقم الجوال">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextMobile"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="10">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqMobile"
                        runat="server"
                        ControlToValidate="TextMobile"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل رقم الجوال."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegMobile"
                        runat="server"
                        ControlToValidate="TextMobile"
                        ValidationGroup="Profile"
                        ValidationExpression="^05[0-9]{8}$"
                        ErrorMessage="رقم الجوال يجب أن يكون 10 أرقام ويبدأ بـ 05."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>

                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabEmail"
                        runat="server"
                        Text="البريد الإلكتروني">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextEmail"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="150">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqEmail"
                        runat="server"
                        ControlToValidate="TextEmail"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل البريد الإلكتروني."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
                        ID="RegEmail"
                        runat="server"
                        ControlToValidate="TextEmail"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"
                        ErrorMessage="أدخل بريدًا إلكترونيًا صحيحًا."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RegularExpressionValidator>

                </div>
                <div class="supervisor-profile-field">

                    <asp:Label
                        ID="LabPosition"
                        runat="server"
                        Text="المسمى الوظيفي">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextPosition"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator
                        ID="ReqPosition"
                        runat="server"
                        ControlToValidate="TextPosition"
                        ValidationGroup="Profile"
                        ErrorMessage="أدخل المسمى الوظيفي."
                        Display="Dynamic"
                        CssClass="validation-message">
                    </asp:RequiredFieldValidator>

                    <asp:RegularExpressionValidator
    ID="RegPosition"
    runat="server"
    ControlToValidate="TextPosition"
    ValidationGroup="Profile"
    ValidationExpression="^[A-Za-z\u0600-\u06FF\s]{1,100}$"
    ErrorMessage="المسمى الوظيفي يجب أن يحتوي على حروف ومسافات فقط."
    Display="Dynamic"
    CssClass="validation-message">
</asp:RegularExpressionValidator>

                </div>

            </div>

        </div>


        <div class="supervisor-profile-section">

            <h3>معلومات تسجيل الدخول</h3>

            <div class="supervisor-profile-login">

                <asp:Label
                    ID="LabUser"
                    runat="server"
                    Text="اسم المستخدم">
                </asp:Label>

                <asp:TextBox
                    ID="TextUser"
                    runat="server"
                    ReadOnly="true"
                    MaxLength="50">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqUser"
                    runat="server"
                    ControlToValidate="TextUser"
                    ValidationGroup="Profile"
                    ErrorMessage="أدخل اسم المستخدم."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegUser"
                    runat="server"
                    ControlToValidate="TextUser"
                    ValidationGroup="Profile"
                    ValidationExpression="^(?=.*[A-Za-z])[A-Za-z0-9_]{3,50}$"
                    ErrorMessage="اسم المستخدم يجب أن يكون من 3 إلى 50 رمزًا، ويحتوي على حرف إنجليزي واحد على الأقل، ويسمح بالأرقام و _."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </div>


            <asp:ValidationSummary
                ID="ProfileValidationSummary"
                runat="server"
                ValidationGroup="Profile"
                CssClass="validation-message" />


            <div class="supervisor-profile-buttons">

                <asp:Button
                    ID="ButEdit"
                    runat="server"
                    Text="تعديل"
                    OnClick="ButEdit_Click" />

                <asp:Button
                    ID="ButSave"
                    runat="server"
                    Text="حفظ"
                    OnClick="ButSave_Click"
                    ValidationGroup="Profile"
                    CausesValidation="true"
                    Enabled="false" />

                <asp:Button
                    ID="ButChangePass"
                    runat="server"
                    Text="تغيير كلمة السر"
                    PostBackUrl="~/trainingWeb/Supervisor/ChangePassWordAdvisor.aspx" />

                <asp:Button
                    ID="ButLogOut"
                    runat="server"
                    Text="تسجيل الخروج"
                    OnClick="ButLogOut_Click"
                    CausesValidation="false" />

            </div>

        </div>

    </div>

</asp:Content>