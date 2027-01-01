<%@ Page Title="التحقق بخطوتين"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TwoFactor.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.TwoFactor" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="two-factor-page">

        <div class="two-factor-card">

            <h1 class="two-factor-title">
                التحقق بخطوتين
            </h1>

            <asp:Label
                ID="LabInfo"
                runat="server"
                Text="أدخل رمز التحقق المرسل إلى بريدك الإلكتروني."
                CssClass="two-factor-info">
            </asp:Label>


            <div class="two-factor-input">

                <asp:TextBox
                    ID="TextOTP"
                    runat="server"
                    MaxLength="6"
                    CssClass="otp-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqOTP"
                    runat="server"
                    ControlToValidate="TextOTP"
                    ValidationGroup="OTP"
                    ErrorMessage="أدخل رمز التحقق."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegOTP"
                    runat="server"
                    ControlToValidate="TextOTP"
                    ValidationGroup="OTP"
                    ValidationExpression="^\d{6}$"
                    ErrorMessage="رمز التحقق يجب أن يتكون من 6 أرقام."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </div>


            <div class="two-factor-actions">

                <asp:Button
                    ID="ButVerifyOTP"
                    runat="server"
                    Text="تحقق"
                    ValidationGroup="OTP"
                    OnClick="ButVerifyOTP_Click"
                    CssClass="two-factor-primary">
                </asp:Button>

                <asp:Button
                    ID="ButResendOTP"
                    runat="server"
                    Text="إعادة إرسال الرمز"
                    CausesValidation="false"
                    OnClick="ButResendOTP_Click"
                    CssClass="two-factor-secondary">
                </asp:Button>

            </div>


            <asp:Label
                ID="LabMessage"
                runat="server"
                ForeColor="Red"
                CssClass="two-factor-message">
            </asp:Label>

        </div>

    </div>

</asp:Content>