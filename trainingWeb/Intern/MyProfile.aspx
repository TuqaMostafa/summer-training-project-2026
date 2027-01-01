<%@ Page Title="معلوماتي"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="MyProfile.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.MyProfile" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="profile-page">

        <h2>معلوماتي</h2>


        <div class="profile-section">

            <h3>المعلومات الشخصية</h3>

            <div class="profile-grid">

                <div class="profile-field">
                    <asp:Label ID="LabFName" runat="server" Text="الاسم" />

                    <asp:TextBox
                        ID="TexFName"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100" 
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqFName"
                        runat="server"
                        ControlToValidate="TexFName"
                        ValidationGroup="Profile"
                        ErrorMessage="الاسم مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegFName"
                        runat="server"
                        ControlToValidate="TexFName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                        ErrorMessage="الاسم يجب أن يحتوي على حروف ومسافات فقط."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabSName" runat="server" Text="اسم الأب" />

                    <asp:TextBox
                        ID="TextSName"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100"
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqSName"
                        runat="server"
                        ControlToValidate="TextSName"
                        ValidationGroup="Profile"
                        ErrorMessage="اسم الأب مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegSName"
                        runat="server"
                        ControlToValidate="TextSName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                        ErrorMessage="اسم الأب يجب أن يحتوي على حروف ومسافات فقط."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabTName" runat="server" Text="اسم الجد" />

                    <asp:TextBox
                        ID="TextTName"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100" 
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqTName"
                        runat="server"
                        ControlToValidate="TextTName"
                        ValidationGroup="Profile"
                        ErrorMessage="اسم الجد مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegTName"
                        runat="server"
                        ControlToValidate="TextTName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                        ErrorMessage="اسم الجد يجب أن يحتوي على حروف ومسافات فقط."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabLName" runat="server" Text="العائلة" />

                    <asp:TextBox
                        ID="TextLName"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100"
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqLName"
                        runat="server"
                        ControlToValidate="TextLName"
                        ValidationGroup="Profile"
                        ErrorMessage="اسم العائلة مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegLName"
                        runat="server"
                        ControlToValidate="TextLName"
                        ValidationGroup="Profile"
                        ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                        ErrorMessage="اسم العائلة يجب أن يحتوي على حروف ومسافات فقط."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabMobile" runat="server" Text="رقم الجوال" />

                    <asp:TextBox
                        ID="TextMobile"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="10"
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqMobile"
                        runat="server"
                        ControlToValidate="TextMobile"
                        ValidationGroup="Profile"
                        ErrorMessage="رقم الجوال مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegMobile"
                        runat="server"
                        ControlToValidate="TextMobile"
                        ValidationGroup="Profile"
                        ValidationExpression="^05[0-9]{8}$"
                        ErrorMessage="رقم الجوال يجب أن يتكون من 10 أرقام ويبدأ بـ 05."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabEmail" runat="server" Text="البريد الإلكتروني" />

                    <asp:TextBox
                        ID="TextEmail"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="150" 
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqEmail"
                        runat="server"
                        ControlToValidate="TextEmail"
                        ValidationGroup="Profile"
                        ErrorMessage="البريد الإلكتروني مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />

                    <asp:RegularExpressionValidator
                        ID="RegEmail"
                        runat="server"
                        ControlToValidate="TextEmail"
                        ValidationGroup="Profile"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                        ErrorMessage="صيغة البريد الإلكتروني غير صحيحة."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>

            </div>

        </div>



        <div class="profile-section">

            <h3>المعلومات الأكاديمية والتدريبية</h3>

            <div class="profile-grid">

                <div class="profile-field">
                    <asp:Label ID="LabUniversity" runat="server" Text="الجامعة" />

                    <asp:TextBox
                        ID="TextUniversity"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100"
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqUniversity"
                        runat="server"
                        ControlToValidate="TextUniversity"
                        ValidationGroup="Profile"
                        ErrorMessage="اسم الجامعة مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>

                <div class="profile-field">
                    <asp:Label ID="LabMajor" runat="server" Text="التخصص" />

                    <asp:TextBox
                        ID="TextMajor"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100" 
                        CssClass="profile-editable"/>

                    <asp:RequiredFieldValidator
                        ID="ReqMajor"
                        runat="server"
                        ControlToValidate="TextMajor"
                        ValidationGroup="Profile"
                        ErrorMessage="التخصص مطلوب."
                        ForeColor="Red"
                        Display="Dynamic" />
                </div>

                <div class="profile-field">
                    <asp:Label ID="LabDegree" runat="server" Text="الدرجة العلمية" />

                    <asp:DropDownList
                        ID="DropDegree"
                        runat="server"
                        CssClass="profile-editable">
                        <asp:ListItem Text="بكالوريوس" Value="0" />
                        <asp:ListItem Text="دبلوم" Value="1" />
                    </asp:DropDownList>
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabTrainType" runat="server" Text="نوع التدريب" />

                    <asp:TextBox
                        ID="TextTrainType"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>

                <div class="profile-field">
                    <asp:Label ID="LabTrainDuration" runat="server" Text="مدة التدريب" />

                    <asp:TextBox
                        ID="TextTrainDuration"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>

                <div class="profile-field">
                    <asp:Label ID="LabStartdate" runat="server" Text="تاريخ بداية التدريب" />

                    <asp:TextBox
                        ID="TextStartdate"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabEndDate" runat="server" Text="تاريخ نهاية التدريب" />

                    <asp:TextBox
                        ID="TextEndDate"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>


                <div class="profile-field">
                    <asp:Label ID="LabStatus" runat="server" Text="حالة التدريب" />

                    <asp:TextBox
                        ID="TextStatus"
                        runat="server"
                        ReadOnly="true"
                        CssClass="profile-readonly"/>
                </div>


                <div class="profile-field">
                    <asp:Label
                        ID="LabUniAdvisorName"
                        runat="server"
                        Text="اسم المشرف الجامعي" />

                    <asp:TextBox
                        ID="TextUniAdvisorName"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>

                <div class="profile-field">
                    <asp:Label
                        ID="LabUniAdvisorMobile"
                        runat="server"
                        Text="رقم المشرف الجامعي" />

                    <asp:TextBox
                        ID="TextUniAdvisorMobile"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>

                <div class="profile-field">
                    <asp:Label
                        ID="LabUniAdvisorEmail"
                        runat="server"
                        Text="بريد المشرف الجامعي" />

                    <asp:TextBox
                        ID="TextUniAdvisorEmail"
                        runat="server"
                        ReadOnly="true" 
                        CssClass="profile-readonly"/>
                </div>

            </div>

        </div>


        <div class="profile-section">

            <h3>معلومات تسجيل الدخول</h3>

            <div class="profile-login-field">

                <asp:Label
                    ID="LabUser"
                    runat="server"
                    Text="اسم المستخدم" />

                <asp:TextBox
                    ID="TextUser"
                    runat="server"
                    ReadOnly="true"
                    MaxLength="50"
                    CssClass="profile-editable"/>

                <asp:RequiredFieldValidator
                    ID="ReqUser"
                    runat="server"
                    ControlToValidate="TextUser"
                    ValidationGroup="Profile"
                    ErrorMessage="اسم المستخدم مطلوب."
                    ForeColor="Red"
                    Display="Dynamic" />

                <asp:RegularExpressionValidator
    ID="RegUser"
    runat="server"
    ControlToValidate="TextUser"
    ValidationGroup="Profile"
    ValidationExpression="^(?=.*[A-Za-z])[A-Za-z0-9_]{3,50}$"
    ErrorMessage="اسم المستخدم يجب أن يكون من 3 إلى 50 رمزًا، ويحتوي على حرف إنجليزي واحد على الأقل، ويسمح بالأرقام و _ فقط."
    ForeColor="Red"
    Display="Dynamic" />

            </div>


            <div class="profile-buttons">

                <asp:Button
                    ID="ButEdit"
                    runat="server"
                    Text="تعديل"
                    CausesValidation="false"
                    OnClick="ButEdit_Click" />

                <asp:Button
                    ID="ButSave"
                    runat="server"
                    Text="حفظ"
                    ValidationGroup="Profile"
                    OnClick="ButSave_Click"
                    Enabled="false" />

                <asp:Button
                    ID="ButChangePass"
                    runat="server"
                    Text="تغيير كلمة السر"
                    CausesValidation="false"
                    PostBackUrl="~/trainingWeb/Intern/ChangePassWordIntern.aspx" />

                <asp:Button
                    ID="ButLogOut"
                    runat="server"
                    Text="تسجيل الخروج"
                    CausesValidation="false"
                    OnClick="ButLogOut_Click" />

            </div>


            <asp:Label
                ID="LabMessage"
                runat="server"
                ForeColor="Red"
                CssClass="profile-message">
            </asp:Label>

        </div>

    </div>

</asp:Content>
