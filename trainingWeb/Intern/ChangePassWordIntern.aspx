<%@ Page Title="تغيير كلمة السر" Language="C#" MasterPageFile="~/trainingWeb/Intern/Intern.Master" AutoEventWireup="true" CodeBehind="ChangePassWordIntern.aspx.cs" Inherits="tuqa13724App.trainingWeb.Intern.ChangePassWordIntern" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="change-password-page">

        <div class="change-password-card">

            <h1>تغيير كلمة السر</h1>

            <div class="change-password-field">

                <asp:Label
                    ID="LabOldPass"
                    runat="server"
                    Text="كلمة السر الحالية"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextOldPass"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqOldPass"
                    runat="server"
                    ControlToValidate="TextOldPass"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أدخل كلمة السر الحالية."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

            </div>


            <div class="change-password-field">

                <asp:Label
                    ID="LabNewPass"
                    runat="server"
                    Text="كلمة السر الجديدة"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextNewPass"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqNewPass"
                    runat="server"
                    ControlToValidate="TextNewPass"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أدخل كلمة السر الجديدة."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegNewPass"
                    runat="server"
                    ControlToValidate="TextNewPass"
                    ValidationGroup="ChangePassword"
                    ValidationExpression="^[A-Za-z0-9]{8,100}$"
                    ErrorMessage="كلمة السر يجب أن تكون من 8 أحرف على الأقل وتحتوي على حروف إنجليزية وأرقام فقط."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

                <asp:CustomValidator
                    ID="CustomNewPass"
                    runat="server"
                    ControlToValidate="TextNewPass"
                    ValidationGroup="ChangePassword"
                    OnServerValidate="CustomNewPass_ServerValidate"
                    ErrorMessage="كلمة السر يجب أن تحتوي على حرف إنجليزي واحد على الأقل."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:CustomValidator>

            </div>


            <div class="change-password-field">

                <asp:Label
                    ID="LabConfirmPass"
                    runat="server"
                    Text="تأكيد كلمة السر"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextConfirmPass"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqConfirmPass"
                    runat="server"
                    ControlToValidate="TextConfirmPass"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أكد كلمة السر الجديدة."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:CompareValidator
                    ID="ComparePass"
                    runat="server"
                    ControlToValidate="TextConfirmPass"
                    ControlToCompare="TextNewPass"
                    Operator="Equal"
                    Type="String"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="كلمتا السر الجديدتين غير متطابقتين."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:CompareValidator>

            </div>


            <asp:Button
                ID="ButChange"
                runat="server"
                Text="تغيير كلمة السر"
                ValidationGroup="ChangePassword"
                OnClick="ButChange_Click"
                CssClass="change-password-button">
            </asp:Button>


            <asp:Label
                ID="LabMessage"
                runat="server"
                CssClass="change-password-message">
            </asp:Label>

        </div>

    </div>

</asp:Content>