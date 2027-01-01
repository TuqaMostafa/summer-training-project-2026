<%@ Page Title="تسجيل الدخول"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="login.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.login" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="login-page">

        <div class="login-card">

            <h1 class="login-title">
                تسجيل الدخول
            </h1>

            <div class="login-field">

                <asp:Label
                    ID="LabUser"
                    runat="server"
                    Text="اسم المستخدم"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextUser"
                    runat="server"
                    MaxLength="50"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqUser"
                    runat="server"
                    ControlToValidate="TextUser"
                    ValidationGroup="Login"
                    ErrorMessage="أدخل اسم المستخدم."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegUser"
                    runat="server"
                    ControlToValidate="TextUser"
                    ValidationGroup="Login"
                    ValidationExpression="^[A-Za-z0-9_]+$"
                    ErrorMessage="اسم المستخدم يجب أن يحتوي على حروف إنجليزية وأرقام و _ فقط."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </div>


            <div class="login-field">

                <asp:Label
                    ID="LabPass"
                    runat="server"
                    Text="كلمة السر"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextPass"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqPass"
                    runat="server"
                    ControlToValidate="TextPass"
                    ValidationGroup="Login"
                    ErrorMessage="أدخل كلمة السر."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegPass"
                    runat="server"
                    ControlToValidate="TextPass"
                    ValidationGroup="Login"
                    ValidationExpression="^[A-Za-z0-9]+$"
                    ErrorMessage="كلمة السر يجب أن تحتوي على حروف إنجليزية وأرقام فقط."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </div>


            <div class="login-forgot">

                <asp:HyperLink
                    ID="HyperForgotPass"
                    runat="server"
                    NavigateUrl="ForgotPassword.aspx">
                    نسيت كلمة السر؟
                </asp:HyperLink>

            </div>


            <asp:Button
                ID="ButLogin"
                runat="server"
                Text="تسجيل الدخول"
                ValidationGroup="Login"
                OnClick="ButLoginClick"
                CssClass="login-button">
            </asp:Button>


            <asp:Label
                ID="LabLoginMessage"
                runat="server"
                ForeColor="Red"
                CssClass="login-message">
            </asp:Label>

        </div>

    </div>

</asp:Content>