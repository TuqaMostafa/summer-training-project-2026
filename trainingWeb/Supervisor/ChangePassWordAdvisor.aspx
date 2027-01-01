<%@ Page
    Title="تغيير كلمة السر"
    Language="C#"
    MasterPageFile="~/trainingWeb/Supervisor/Supervisor.master"
    AutoEventWireup="true"
    CodeBehind="ChangePassWordAdvisor.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Supervisor.ChangePassWordAdvisor" %>
<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="change-password-page">

        <div class="change-password-card">

            <h1>تغيير كلمة السر</h1>

            <div class="change-password-field">

                <asp:Label
                    ID="LabOldPassword"
                    runat="server"
                    Text="كلمة السر الحالية"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextOldPassword"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqOldPassword"
                    runat="server"
                    ControlToValidate="TextOldPassword"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أدخل كلمة السر الحالية."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

            </div>


            <div class="change-password-field">

                <asp:Label
                    ID="LabNewPassword"
                    runat="server"
                    Text="كلمة السر الجديدة"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextNewPassword"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqNewPassword"
                    runat="server"
                    ControlToValidate="TextNewPassword"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أدخل كلمة السر الجديدة."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegNewPassword"
                    runat="server"
                    ControlToValidate="TextNewPassword"
                    ValidationGroup="ChangePassword"
                    ValidationExpression="^[A-Za-z0-9]{8,100}$"
                    ErrorMessage="كلمة السر يجب أن تكون 8 أحرف على الأقل وتحتوي على حروف إنجليزية وأرقام فقط."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

                <asp:CustomValidator
                    ID="CustomNewPassword"
                    runat="server"
                    ControlToValidate="TextNewPassword"
                    ValidationGroup="ChangePassword"
                    OnServerValidate="CustomNewPassword_ServerValidate"
                    ErrorMessage="كلمة السر يجب أن تحتوي على حرف إنجليزي واحد على الأقل."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:CustomValidator>

            </div>


            <div class="change-password-field">

                <asp:Label
                    ID="LabConfirmPassword"
                    runat="server"
                    Text="تأكيد كلمة السر الجديدة"
                    CssClass="form-label">
                </asp:Label>

                <asp:TextBox
                    ID="TextConfirmPassword"
                    runat="server"
                    TextMode="Password"
                    MaxLength="100"
                    CssClass="form-input">
                </asp:TextBox>

                <asp:RequiredFieldValidator
                    ID="ReqConfirmPassword"
                    runat="server"
                    ControlToValidate="TextConfirmPassword"
                    ValidationGroup="ChangePassword"
                    ErrorMessage="أكد كلمة السر الجديدة."
                    ForeColor="Red"
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:CompareValidator
                    ID="ComparePassword"
                    runat="server"
                    ControlToValidate="TextConfirmPassword"
                    ControlToCompare="TextNewPassword"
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
                ID="ButChangePassword"
                runat="server"
                Text="تغيير كلمة السر"
                ValidationGroup="ChangePassword"
                OnClick="ButChangePassword_Click"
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