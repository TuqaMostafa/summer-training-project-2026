<%@ Page Title="إدارة المتدربين"
    Language="C#"
    MasterPageFile="~/trainingWeb/Supervisor/Supervisor.master"
    AutoEventWireup="true"
    CodeBehind="SupervisorInterns.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Supervisor.SupervisorInterns"
    MaintainScrollPositionOnPostBack="true" EnableEventValidation="false"
    ValidateRequest="false" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="supervisor-panel-page">

        <h2>إدارة المتدربين</h2>

        <h3>البحث عن المتدربين</h3>

        <asp:Label
            runat="server"
            Text="عدد أرقام الملفات التي تريد البحث عنها:">
        </asp:Label>

        <asp:DropDownList
            ID="DropSearchCount"
            runat="server"
            AutoPostBack="true"
            OnSelectedIndexChanged="DropSearchCount_SelectedIndexChanged">

            <asp:ListItem Text="-- اختر العدد --" Value="0" />
            <asp:ListItem Text="1" Value="1" />
            <asp:ListItem Text="2" Value="2" />
            <asp:ListItem Text="3" Value="3" />
            <asp:ListItem Text="4" Value="4" />
            <asp:ListItem Text="5" Value="5" />

        </asp:DropDownList>

        <br />
        <br />

        <asp:TextBox
            ID="TextSearchFileNo1"
            runat="server"
            Width="100px"
            MaxLength="10"
            placeholder="ملف 1"
            Visible="false" />

        <asp:RequiredFieldValidator
            ID="ReqSearchFileNo1"
            runat="server"
            ControlToValidate="TextSearchFileNo1"
            ValidationGroup="InternSearch"
            ErrorMessage="أدخل رقم الملف الأول."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegSearchFileNo1"
            runat="server"
            ControlToValidate="TextSearchFileNo1"
            ValidationGroup="InternSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الملف الأول يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />


        <asp:TextBox
            ID="TextSearchFileNo2"
            runat="server"
            Width="100px"
            MaxLength="10"
            placeholder="ملف 2"
            Visible="false" />

        <asp:RequiredFieldValidator
            ID="ReqSearchFileNo2"
            runat="server"
            ControlToValidate="TextSearchFileNo2"
            ValidationGroup="InternSearch"
            ErrorMessage="أدخل رقم الملف الثاني."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegSearchFileNo2"
            runat="server"
            ControlToValidate="TextSearchFileNo2"
            ValidationGroup="InternSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الملف الثاني يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />


        <asp:TextBox
            ID="TextSearchFileNo3"
            runat="server"
            Width="100px"
            MaxLength="10"
            placeholder="ملف 3"
            Visible="false" />

        <asp:RequiredFieldValidator
            ID="ReqSearchFileNo3"
            runat="server"
            ControlToValidate="TextSearchFileNo3"
            ValidationGroup="InternSearch"
            ErrorMessage="أدخل رقم الملف الثالث."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegSearchFileNo3"
            runat="server"
            ControlToValidate="TextSearchFileNo3"
            ValidationGroup="InternSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الملف الثالث يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />


        <asp:TextBox
            ID="TextSearchFileNo4"
            runat="server"
            Width="100px"
            MaxLength="10"
            placeholder="ملف 4"
            Visible="false" />

        <asp:RequiredFieldValidator
            ID="ReqSearchFileNo4"
            runat="server"
            ControlToValidate="TextSearchFileNo4"
            ValidationGroup="InternSearch"
            ErrorMessage="أدخل رقم الملف الرابع."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegSearchFileNo4"
            runat="server"
            ControlToValidate="TextSearchFileNo4"
            ValidationGroup="InternSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الملف الرابع يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />


        <asp:TextBox
            ID="TextSearchFileNo5"
            runat="server"
            Width="100px"
            MaxLength="10"
            placeholder="ملف 5"
            Visible="false" />

        <asp:RequiredFieldValidator
            ID="ReqSearchFileNo5"
            runat="server"
            ControlToValidate="TextSearchFileNo5"
            ValidationGroup="InternSearch"
            ErrorMessage="أدخل رقم الملف الخامس."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegSearchFileNo5"
            runat="server"
            ControlToValidate="TextSearchFileNo5"
            ValidationGroup="InternSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الملف الخامس يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />

        <br />
        <br />

        <asp:Button
    ID="ButSearchIntern"
    runat="server"
    Text="استعلام"
    CausesValidation="false"
    OnClick="ButSearchIntern_Click" />

        <asp:Button
            ID="ButShowAllInterns"
            runat="server"
            Text="إظهار الكل"
            CausesValidation="false"
            OnClick="ButShowAllInterns_Click" />

        <asp:Button
            ID="ButExportExcel"
            runat="server"
            Text="Excel"
            CausesValidation="false"
            OnClick="ButExportExcel_Click" />

        <br />
        <br />

        <asp:Label
            ID="LabInternCount"
            runat="server"
            Text="0" />

        <asp:Label
            runat="server"  
            ID="LabSearchMessage"
          
           
            Text=" متدرب" />

        <br />
        <br />


        <div class="supervisor-table-container">

            <asp:GridView
                ID="GridInterns"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="FileNo"
                Width="100%"
                CellPadding="5"
                BorderWidth="1"
                Visible="false"
                OnRowEditing="GridInterns_RowEditing"
                OnRowCancelingEdit="GridInterns_RowCancelingEdit"
                OnRowUpdating="GridInterns_RowUpdating">

                <Columns>

                    <asp:BoundField
                        DataField="FileNo"
                        HeaderText="رقم الملف"
                        ReadOnly="true" />

                    <asp:TemplateField HeaderText="الاسم الأول">
                        <ItemTemplate>
                            <%# Eval("FirstName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternFirstName"
                                runat="server"
                                Text='<%# Bind("FirstName") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="اسم الأب">
                        <ItemTemplate>
                            <%# Eval("SecondName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternSecondName"
                                runat="server"
                                Text='<%# Bind("SecondName") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="اسم الجد">
                        <ItemTemplate>
                            <%# Eval("ThirdName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternThirdName"
                                runat="server"
                                Text='<%# Bind("ThirdName") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="العائلة">
                        <ItemTemplate>
                            <%# Eval("LastName") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternLastName"
                                runat="server"
                                Text='<%# Bind("LastName") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="الجوال">
                        <ItemTemplate>
                            <%# Eval("Mobile") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternMobile"
                                runat="server"
                                Text='<%# Bind("Mobile") %>'
                                MaxLength="10" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="البريد الإلكتروني">
                        <ItemTemplate>
                            <%# Eval("Email") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternEmail"
                                runat="server"
                                Text='<%# Bind("Email") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="الجامعة">
                        <ItemTemplate>
                            <%# Eval("University") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternUniversity"
                                runat="server"
                                Text='<%# Bind("University") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="التخصص">
                        <ItemTemplate>
                            <%# Eval("Major") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox
                                ID="TextInternMajor"
                                runat="server"
                                Text='<%# Bind("Major") %>'
                                MaxLength="100" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField
                        DataField="TrainDuration"
                        HeaderText="مدة التدريب"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="TrainStartDate"
                        HeaderText="بداية التدريب"
                        DataFormatString="{0:yyyy-MM-dd}"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="TrainEndDate"
                        HeaderText="نهاية التدريب"
                        DataFormatString="{0:yyyy-MM-dd}"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="BatchName"
                        HeaderText="الدفعة"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="UniSupervisorName"
                        HeaderText="المشرف الجامعي"
                        ReadOnly="true" />

                    <asp:CommandField
                        ShowEditButton="true"
                        HeaderText="تعديل"
                        EditText="تعديل"
                        UpdateText="حفظ"
                        CancelText="إلغاء" />

                    <asp:TemplateField HeaderText="حذف">
                        <ItemTemplate>

                            <asp:Button
                                ID="ButDeleteIntern"
                                runat="server"
                                Text="حذف"
                                CommandArgument='<%# Eval("FileNo") %>'
                                CausesValidation="false"
                                OnClick="ButDeleteIntern_Click"
                                OnClientClick="return confirm('هل أنت متأكد من حذف المتدرب وجميع البيانات المرتبطة به؟');" />

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

        <br />
        <hr />
        <br />

        <h3>إضافة متدرب جديد</h3>

        <div class="supervisor-add-interns-table">

            <table>

                <tr>
                    <th>الاسم الأول</th>
                    <th>اسم الأب</th>
                    <th>اسم الجد</th>
                    <th>العائلة</th>
                    <th>الجوال</th>
                    <th>البريد</th>
                    <th>الجامعة</th>
                    <th>التخصص</th>
                </tr>

                <tr>

                    <td>
                        <asp:TextBox
                            ID="TextAddFirstName"
                            runat="server"
                            MaxLength="100" 
                            placeholder="الاسم الأول"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddFirstName"
                            runat="server"
                            ControlToValidate="TextAddFirstName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="الاسم الأول مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddFirstName"
                            runat="server"
                            ControlToValidate="TextAddFirstName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="الاسم الأول يجب أن يحتوي على أحرف فقط."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSecondName"
                            runat="server"
                            MaxLength="100" 
                            placeholder="اسم الأب"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddSecondName"
                            runat="server"
                            ControlToValidate="TextAddSecondName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم الأب مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSecondName"
                            runat="server"
                            ControlToValidate="TextAddSecondName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم الأب يجب أن يحتوي على أحرف فقط."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddThirdName"
                            runat="server"
                            MaxLength="100"
                            placeholder="اسم الجد"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddThirdName"
                            runat="server"
                            ControlToValidate="TextAddThirdName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم الجد مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddThirdName"
                            runat="server"
                            ControlToValidate="TextAddThirdName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم الجد يجب أن يحتوي على أحرف فقط."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddLastName"
                            runat="server"
                            MaxLength="100" 
                            placeholder="اسم العائلة"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddLastName"
                            runat="server"
                            ControlToValidate="TextAddLastName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم العائلة مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddLastName"
                            runat="server"
                            ControlToValidate="TextAddLastName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم العائلة يجب أن يحتوي على أحرف فقط."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddMobile"
                            runat="server"
                            MaxLength="10" 
                            placeholder="05xxxxxxxx"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddMobile"
                            runat="server"
                            ControlToValidate="TextAddMobile"
                            ValidationGroup="AddIntern"
                            ErrorMessage="رقم الجوال مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddMobile"
                            runat="server"
                            ControlToValidate="TextAddMobile"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^05[0-9]{8}$"
                            ErrorMessage="الجوال يجب أن يبدأ بـ 05 ويتكون من 10 أرقام."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddEmail"
                            runat="server"
                            MaxLength="100" 
                            placeholder="example@email.com"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddEmail"
                            runat="server"
                            ControlToValidate="TextAddEmail"
                            ValidationGroup="AddIntern"
                            ErrorMessage="البريد الإلكتروني مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddEmail"
                            runat="server"
                            ControlToValidate="TextAddEmail"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"
                            ErrorMessage="صيغة البريد الإلكتروني غير صحيحة."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddUniversity"
                            runat="server"
                            MaxLength="100"
                            placeholder="الجامعة"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddUniversity"
                            runat="server"
                            ControlToValidate="TextAddUniversity"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم الجامعة مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
    ID="RegAddUniversity"
    runat="server"
    ControlToValidate="TextAddUniversity"
    ValidationGroup="AddIntern"
    ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
    ErrorMessage="اسم الجامعة يجب أن يحتوي على حروف عربية أو إنجليزية فقط."
    CssClass="validation-message"
    Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddMajor"
                            runat="server"
                            MaxLength="100" 
                            placeholder="التخصص"/>

                        <asp:RequiredFieldValidator
                            ID="ReqAddMajor"
                            runat="server"
                            ControlToValidate="TextAddMajor"
                            ValidationGroup="AddIntern"
                            ErrorMessage="التخصص مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
    ID="RegAddMajor"
    runat="server"
    ControlToValidate="TextAddMajor"
    ValidationGroup="AddIntern"
    ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
    ErrorMessage="التخصص يجب أن يحتوي على حروف عربية أو إنجليزية فقط."
    CssClass="validation-message"
    Display="Dynamic" />
                    </td>

                </tr>

                <tr>
                    <th>الدرجة</th>
                    <th>نوع التدريب</th>
                    <th>مدة التدريب</th>
                    <th>بداية التدريب</th>
                    <th>الدفعة</th>
                    <th colspan="3">المشرف الجامعي</th>
                </tr>

                <tr>

                    <td>
                        <asp:DropDownList
                            ID="DropAddDegree"
                            runat="server">

                            <asp:ListItem
                                Text="بكالوريوس"
                                Value="0" />

                            <asp:ListItem
                                Text="دبلوم"
                                Value="1" />

                        </asp:DropDownList>
                    </td>

                    <td>
                        <asp:DropDownList
                            ID="DropAddTrainType"
                            runat="server">

                            <asp:ListItem
                                Text="عن بُعد"
                                Value="0" />

                            <asp:ListItem
                                Text="حضوري"
                                Value="1" />

                        </asp:DropDownList>
                    </td>

                    <td>
                     <asp:DropDownList
    ID="DropAddTrainDuration"
    runat="server"
    AutoPostBack="true"
    OnSelectedIndexChanged="DropAddTrainDuration_SelectedIndexChanged">

    <asp:ListItem
        Text="-- اختر المدة --"
        Value="" />

    <asp:ListItem
        Text="شهران"
        Value="2" />

    <asp:ListItem
        Text="3 أشهر"
        Value="3" />

    <asp:ListItem
        Text="6 أشهر"
        Value="6" />

</asp:DropDownList>
                    </td>

                    <td>
                        
    <asp:TextBox
        ID="TextAddStartDate"
        runat="server"
        TextMode="Date"
        ReadOnly="true" />
</td>
                   
                    <td>
                        <asp:DropDownList
    ID="DropAddBatch"
    runat="server"
    AutoPostBack="true"
    OnSelectedIndexChanged="DropAddBatch_SelectedIndexChanged" />

<asp:RequiredFieldValidator
    ID="ReqAddBatch"
    runat="server"
    ControlToValidate="DropAddBatch"
    InitialValue=""
    ValidationGroup="AddIntern"
    ErrorMessage="اختر الدفعة."
    CssClass="validation-message"
    Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSupervisorFirstName"
                            runat="server"
                            MaxLength="100"
                            placeholder="الاسم الأول" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorFirstName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorFirstName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم المشرف الأول مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorFirstName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorFirstName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم المشرف غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSupervisorSecondName"
                            runat="server"
                            MaxLength="100"
                            placeholder="اسم الأب" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorSecondName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorSecondName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم الأب مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorSecondName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorSecondName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم الأب غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSupervisorThirdName"
                            runat="server"
                            MaxLength="100"
                            placeholder="اسم الجد" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorThirdName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorThirdName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم الجد مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorThirdName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorThirdName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم الجد غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                </tr>

                <tr>

                    <td colspan="5"></td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSupervisorLastName"
                            runat="server"
                            MaxLength="100"
                            placeholder="العائلة" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorLastName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorLastName"
                            ValidationGroup="AddIntern"
                            ErrorMessage="اسم عائلة المشرف مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorLastName"
                            runat="server"
                            ControlToValidate="TextAddSupervisorLastName"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z\u0600-\u06FF\s]+$"
                            ErrorMessage="اسم العائلة غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td>
                        <asp:TextBox
                            ID="TextAddSupervisorMobile"
                            runat="server"
                            MaxLength="10"
                            placeholder="جوال المشرف" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorMobile"
                            runat="server"
                            ControlToValidate="TextAddSupervisorMobile"
                            ValidationGroup="AddIntern"
                            ErrorMessage="جوال المشرف مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorMobile"
                            runat="server"
                            ControlToValidate="TextAddSupervisorMobile"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^05[0-9]{8}$"
                            ErrorMessage="جوال المشرف غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                    <td colspan="2">
                        <asp:TextBox
                            ID="TextAddSupervisorEmail"
                            runat="server"
                            MaxLength="100"
                            placeholder="بريد المشرف" />

                        <asp:RequiredFieldValidator
                            ID="ReqAddSupervisorEmail"
                            runat="server"
                            ControlToValidate="TextAddSupervisorEmail"
                            ValidationGroup="AddIntern"
                            ErrorMessage="بريد المشرف مطلوب."
                            CssClass="validation-message"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            ID="RegAddSupervisorEmail"
                            runat="server"
                            ControlToValidate="TextAddSupervisorEmail"
                            ValidationGroup="AddIntern"
                            ValidationExpression="^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"
                            ErrorMessage="بريد المشرف غير صحيح."
                            CssClass="validation-message"
                            Display="Dynamic" />
                    </td>

                </tr>

            </table>

        </div>

        <br />

        <asp:Button
            ID="ButAddIntern"
            runat="server"
            Text="إضافة المتدرب"
            ValidationGroup="AddIntern"
            CausesValidation="true"
            OnClick="ButAddIntern_Click" />

        <asp:Label
            ID="LabAddInternMessage"
            runat="server"
            />

        <br />
        <br />
        <hr />
        <br />


        <h2>إدارة الدفعات</h2>

        <asp:TextBox
            ID="TextSearchBatchID"
            runat="server"
            Width="120px"
            MaxLength="10"
            placeholder="رقم الدفعة" />

        <asp:RegularExpressionValidator
            ID="RegSearchBatchID"
            runat="server"
            ControlToValidate="TextSearchBatchID"
            ValidationGroup="BatchSearch"
            ValidationExpression="^[1-9][0-9]*$"
            ErrorMessage="رقم الدفعة يجب أن يكون رقمًا موجبًا."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:Button
            ID="ButSearchBatch"
            runat="server"
            Text="استعلام"
            ValidationGroup="BatchSearch"
            CausesValidation="true"
            OnClick="ButSearchBatch_Click" />

        <asp:Button
            ID="ButShowAllBatches"
            runat="server"
            Text="عرض الكل"
            CausesValidation="false"
            OnClick="ButShowAllBatches_Click" />

        <asp:Button
            ID="ButExportBatches"
            runat="server"
            Text="Excel"
            CausesValidation="false"
            OnClick="ButExportBatches_Click" />

        <br />
        <br />

        <div class="supervisor-table-container">

            <asp:GridView
                ID="GridBatches"
                runat="server"
                AutoGenerateColumns="False"
                Width="100%"
                CellPadding="5"
                BorderWidth="1"
                Visible="false">

                <Columns>

                    <asp:BoundField
                        DataField="BatchID"
                        HeaderText="رقم الدفعة" />

                    <asp:BoundField
                        DataField="BatchName"
                        HeaderText="اسم الدفعة" />

                    <asp:BoundField
                        DataField="StartDate"
                        HeaderText="تاريخ البداية"
                        DataFormatString="{0:yyyy-MM-dd}" />

                    <asp:BoundField
                        DataField="EndDate"
                        HeaderText="تاريخ النهاية"
                        DataFormatString="{0:yyyy-MM-dd}" />

                    <asp:TemplateField HeaderText="الحالة">
                        <ItemTemplate>

                            <asp:Label
                                runat="server"
                                Text='<%#
                                    Convert.ToBoolean(Eval("IsArchived"))
                                    ? "مؤرشفة"
                                    : "نشطة"
                                %>' />

                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="إجراء">
                        <ItemTemplate>

                            <asp:Button
    ID="ButArchiveBatch"
    runat="server"
    Text="أرشفة"
    CommandArgument='<%# Eval("BatchID") %>'
    CausesValidation="false"
    Visible='<%#
        !Convert.ToBoolean(Eval("IsArchived"))
    %>'
    OnClick="ButArchiveBatch_Click"
    OnClientClick="return confirm('⚠️ هل أنت متأكد من أرشفة هذه الدفعة؟ ستنتهي حالة جميع المتدربين المرتبطين بها ولن يتمكنوا من تسجيل الدخول. لا يمكن التراجع عن هذه العملية.');" />

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

        <br />

        <h4>إضافة دفعة</h4>

        <asp:TextBox
            ID="TextBatchName"
            runat="server"
            Width="250px"
            MaxLength="100"
            placeholder="اسم الدفعة" />

        <asp:RequiredFieldValidator
            ID="ReqBatchName"
            runat="server"
            ControlToValidate="TextBatchName"
            ValidationGroup="Batch"
            ErrorMessage="اسم الدفعة مطلوب."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:RegularExpressionValidator
            ID="RegBatchName"
            runat="server"
            ControlToValidate="TextBatchName"
            ValidationGroup="Batch"
            ValidationExpression="^[A-Za-z\u0600-\u06FF0-9\s\-_]{1,100}$"
            ErrorMessage="اسم الدفعة غير صحيح."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:TextBox
            ID="TextBatchStartDate"
            runat="server"
            TextMode="Date" />

        <asp:RequiredFieldValidator
            ID="ReqBatchStartDate"
            runat="server"
            ControlToValidate="TextBatchStartDate"
            ValidationGroup="Batch"
            ErrorMessage="تاريخ بداية الدفعة مطلوب."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:TextBox
            ID="TextBatchEndDate"
            runat="server"
            TextMode="Date" />

        <asp:RequiredFieldValidator
            ID="ReqBatchEndDate"
            runat="server"
            ControlToValidate="TextBatchEndDate"
            ValidationGroup="Batch"
            ErrorMessage="تاريخ نهاية الدفعة مطلوب."
            Display="Dynamic"
            CssClass="validation-message" />

        <asp:Button
            ID="ButAddBatch"
            runat="server"
            Text="إضافة دفعة"
            ValidationGroup="Batch"
            CausesValidation="true"
            OnClick="ButAddBatch_Click" />

        <br />
        <br />

        <asp:Label
            ID="LabBatchMessage"
            runat="server"
            />

    </div>

</asp:Content>