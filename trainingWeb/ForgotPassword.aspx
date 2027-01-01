<%@ Page Title="نسيت كلمة السر"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ForgotPassword.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.WebForm1" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="login-page">

        <div class="login-card">

            <h1 class="login-title">
                نسيت كلمة السر
            </h1>

            <div class="login-field">

                <asp:Label
                    ID="LabGetEmail"
                    runat="server"
                    Text="اكتب بريدك الإلكتروني"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextGetEmail"
                    runat="server"
                    MaxLength="150"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqEmail"
                    runat="server"
                    ControlToValidate="TextGetEmail"
                    ValidationGroup="Forgot"
                    ErrorMessage="أدخل البريد الإلكتروني."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegEmail"
                    runat="server"
                    ControlToValidate="TextGetEmail"
                    ValidationGroup="Forgot"
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="أدخل بريدًا إلكترونيًا صحيحًا."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </div>

            <div class="forgot-info">
                <asp:Label
                    ID="LabForgotInfo"
                    runat="server"
                    Text="ستصلك رسالة فيها كلمة مرور مؤقتة، استخدمها لتسجيل الدخول ثم غيّرها."
                    CssClass="info-text">
                </asp:Label>
            </div>

            <asp:Button
                ID="ButSendNewPass"
                runat="server"
                Text="إرسال"
                ValidationGroup="Forgot"
                OnClick="ButSendNewPass_Click"
                CssClass="login-button">
            </asp:Button>

        </div>

    </div>

</asp:Content>