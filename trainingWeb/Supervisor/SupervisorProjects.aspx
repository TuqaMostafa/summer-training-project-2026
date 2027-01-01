<%@ Page Title="إدارة المشاريع"
    Language="C#"
    MasterPageFile="~/trainingWeb/Supervisor/Supervisor.master"
    AutoEventWireup="true"
    CodeBehind="SupervisorProjects.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Supervisor.SupervisorProjects"
    MaintainScrollPositionOnPostBack="true" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="supervisor-panel-page">

        <h2>إدارة المشاريع</h2>

        <br />


        <h3>المشاريع</h3>

        <asp:Button
            ID="ButShowAllProjects"
            runat="server"
            Text="إظهار الكل"
            CausesValidation="false"
            OnClick="ButShowAllProjects_Click" />

        <asp:Button
            ID="ButDownloadAllProjects"
            runat="server"
            Text="تنزيل كل الملفات"
            CausesValidation="false"
            Visible="false"
            OnClick="ButDownloadAllProjects_Click" />

        <asp:Button
            ID="ButDownloadUngradedProjects"
            runat="server"
            Text="تنزيل غير المقيم"
            CausesValidation="false"
            Visible="false"
            OnClick="ButDownloadUngradedProjects_Click" />

        <br />
        <br />

        <asp:Label
            ID="LabProjectCount"
            runat="server"
            Text="0" />

        <asp:Label
            runat="server"
            Text=" مشروع" />

        <br />
        <br />

        <asp:Label
            ID="LabProjectMessage"
            runat="server"
            CssClass="validation-message" />

        <div class="supervisor-table-container">

            <asp:GridView
                ID="GridProjects"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="ProjectID"
                Width="100%"
                CellPadding="5"
                BorderWidth="1"
                Visible="false"
                OnRowEditing="GridProjects_RowEditing"
                OnRowCancelingEdit="GridProjects_RowCancelingEdit"
                OnRowUpdating="GridProjects_RowUpdating">

                <Columns>

                    <asp:BoundField
                        DataField="ProjectID"
                        HeaderText="رقم المشروع"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="FileNo"
                        HeaderText="رقم الملف"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="InternName"
                        HeaderText="المتدرب"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="ProjectTitle"
                        HeaderText="عنوان المشروع"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="ProjectDescription"
                        HeaderText="وصف المشروع"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="ProjectNumber"
                        HeaderText="ترتيب المشروع"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="TeamName"
                        HeaderText="الفريق"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="LeaderFileNo"
                        HeaderText="رقم القائد"
                        ReadOnly="true" />

                    <asp:BoundField
                        DataField="UploadDate"
                        HeaderText="تاريخ الرفع"
                        DataFormatString="{0:yyyy-MM-dd HH:mm}"
                        ReadOnly="true" />

                
                    <asp:TemplateField
                        HeaderText="الحالة">

                        <ItemTemplate>

                            <asp:Label
                                runat="server"
                                Text='<%#
                                    Convert.ToInt32(Eval("Status")) == 0
                                        ? "بانتظار التقييم"
                                        :
                                    Convert.ToInt32(Eval("Status")) == 1
                                        ? "قُيِّم"
                                        :
                                        "غير مسلّم"
                                %>' />

                        </ItemTemplate>

                    </asp:TemplateField>


                    <asp:TemplateField
                        HeaderText="الملف">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="ButDownloadProject"
                                runat="server"
                                Text="تنزيل الملف"
                                CommandArgument='<%# Eval("SubmissionFile") %>'
                                CausesValidation="false"
                                OnClick="ButDownloadProject_Click">
                            </asp:LinkButton>

                        </ItemTemplate>

                    </asp:TemplateField>

                  

                    <asp:TemplateField
                        HeaderText="الدرجة">

                        <ItemTemplate>

                            <asp:Label
                                runat="server"
                                Text='<%#
                                    Eval("Grade") == DBNull.Value
                                        ? "-"
                                        : Eval("Grade").ToString()
                                %>' />

                            <span> / </span>

                            <asp:Label
                                runat="server"
                                Text='<%# Eval("FullGrade") %>' />

                        </ItemTemplate>

                        <EditItemTemplate>

                            <asp:TextBox
                                ID="TextProjectGrade"
                                runat="server"
                                Width="70px"
                                MaxLength="6"
                                Text='<%# Bind("Grade") %>' />

                            <asp:RegularExpressionValidator
                                ID="RegProjectGrade"
                                runat="server"
                                ControlToValidate="TextProjectGrade"
                                ValidationGroup="ProjectEvaluation"
                                ValidationExpression="^\d+([.]\d+)?$"
                                ErrorMessage="أدخل درجة رقمية صحيحة."
                                Display="Dynamic"
                                CssClass="validation-message" />

                            <span> / </span>

                            <asp:Label
                                runat="server"
                                Text='<%# Eval("FullGrade") %>' />

                        </EditItemTemplate>

                    </asp:TemplateField>

                

                    <asp:TemplateField
                        HeaderText="الملاحظات">

                        <ItemTemplate>

                            <asp:Label
                                runat="server"
                                Text='<%#
                                    string.IsNullOrWhiteSpace(
                                        Eval("Notes") == DBNull.Value
                                            ? ""
                                            : Eval("Notes").ToString())
                                        ? "-"
                                        : Eval("Notes")
                                %>' />

                        </ItemTemplate>

                        <EditItemTemplate>

                            <asp:TextBox
                                ID="TextProjectNotes"
                                runat="server"
                                Text='<%# Bind("Notes") %>'
                                TextMode="MultiLine"
                                Rows="3"
                                Width="200px"
                                MaxLength="1000" />

                        </EditItemTemplate>

                    </asp:TemplateField>


                    <asp:TemplateField
                        HeaderText="إجراء">

                        <ItemTemplate>

                            <asp:Button
                                ID="ButEditProject"
                                runat="server"
                                Text="تقييم / تعديل"
                                CommandName="Edit"
                                CausesValidation="false" />

                            <asp:Button
                                ID="ButDeleteProject"
                                runat="server"
                                Text="حذف"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                CausesValidation="false"
                                OnClick="ButDeleteProject_Click"
                                OnClientClick="return confirm('هل أنت متأكد من حذف هذا المشروع وجميع البيانات المرتبطة به؟');" />

                        </ItemTemplate>

                        <EditItemTemplate>

                            <asp:Button
                                ID="ButUpdateProject"
                                runat="server"
                                Text="حفظ التقييم"
                                CommandName="Update"
                                ValidationGroup="ProjectEvaluation"
                                CausesValidation="true" />

                            <asp:Button
                                ID="ButCancelProject"
                                runat="server"
                                Text="إلغاء"
                                CommandName="Cancel"
                                CausesValidation="false" />

                            <asp:Button
                                ID="ButDeleteProjectEdit"
                                runat="server"
                                Text="حذف"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                CausesValidation="false"
                                OnClick="ButDeleteProject_Click"
                                OnClientClick="return confirm('هل أنت متأكد من حذف هذا المشروع وجميع البيانات المرتبطة به؟');" />

                        </EditItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

   </div>

    <br />
<hr />
<br />

<h3>إدارة متطلبات المشاريع</h3>

<asp:Label
    ID="LabRequirementMessage"
    runat="server"
    CssClass="validation-message">
</asp:Label>

<br />
<br />

<div class="requirements-management">

    <asp:Label
        ID="LabProjectNumber"
        runat="server"
        Text="اختر ترتيب المشروع:">
    </asp:Label>

    <br />

    <asp:RadioButtonList
        ID="RadioProjectNumber"
        runat="server"
        RepeatDirection="Horizontal"
        AutoPostBack="true"
        OnSelectedIndexChanged="RadioProjectNumber_SelectedIndexChanged">

        <asp:ListItem
            Text="المشروع الأول"
            Value="1">
        </asp:ListItem>

        <asp:ListItem
            Text="المشروع الثاني"
            Value="2">
        </asp:ListItem>

        <asp:ListItem
            Text="المشروع الثالث"
            Value="3">
        </asp:ListItem>

    </asp:RadioButtonList>

    <br />

    <div class="requirement-form">

    <asp:Label
        ID="LabRequirementName"
        runat="server"
        Text="اسم المتطلب:">
    </asp:Label>

    <asp:TextBox
        ID="TextRequirementName"
        runat="server"
        MaxLength="100"
        Width="300px">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        ID="ReqRequirementName"
        runat="server"
        ControlToValidate="TextRequirementName"
        ValidationGroup="Requirement"
        ErrorMessage="اسم المتطلب مطلوب."
        Display="Dynamic"
        CssClass="validation-message">
    </asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator
        ID="RegRequirementName"
        runat="server"
        ControlToValidate="TextRequirementName"
        ValidationGroup="Requirement"
        ValidationExpression="^.{1,100}$"
        ErrorMessage="اسم المتطلب يجب ألا يتجاوز 100 حرف."
        Display="Dynamic"
        CssClass="validation-message">
    </asp:RegularExpressionValidator>


    <br />
    <br />


    <asp:Label
        ID="LabRequirementDescription"
        runat="server"
        Text="وصف المتطلب:">
    </asp:Label>

    <br />

    <asp:TextBox
        ID="TextRequirementDescription"
        runat="server"
        TextMode="MultiLine"
        Rows="4"
        MaxLength="500"
        Width="500px">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        ID="ReqRequirementDescription"
        runat="server"
        ControlToValidate="TextRequirementDescription"
        ValidationGroup="Requirement"
        ErrorMessage="وصف المتطلب مطلوب."
        Display="Dynamic"
        CssClass="validation-message">
    </asp:RequiredFieldValidator>

    <asp:RegularExpressionValidator
        ID="RegRequirementDescription"
        runat="server"
        ControlToValidate="TextRequirementDescription"
        ValidationGroup="Requirement"
        ValidationExpression="^.{1,500}$"
        ErrorMessage="وصف المتطلب يجب ألا يتجاوز 500 حرف."
        Display="Dynamic"
        CssClass="validation-message">
    </asp:RegularExpressionValidator>


    <br />
    <br />


    <asp:Button
        ID="ButAddRequirement"
        runat="server"
        Text="إضافة متطلب"
        OnClick="ButAddRequirement_Click"
        ValidationGroup="Requirement"
        CausesValidation="true" />

</div>

    <br />
    <div class="supervisor-table-container">
    <asp:GridView
    ID="GridRequirements"
    runat="server"
    AutoGenerateColumns="False"
    DataKeyNames="RequirementID"
    Width="100%"
    CellPadding="5"
    BorderWidth="1"
    Visible="false"
    OnRowEditing="GridRequirements_RowEditing"
    OnRowCancelingEdit="GridRequirements_RowCancelingEdit"
    OnRowUpdating="GridRequirements_RowUpdating">

    <Columns>


        <asp:BoundField
            DataField="RequirementID"
            HeaderText="رقم المتطلب"
            ReadOnly="true" />

        <asp:TemplateField
            HeaderText="اسم المتطلب">

            <ItemTemplate>

                <asp:Label
                    ID="LabRequirementNameValue"
                    runat="server"
                    Text='<%# Eval("RequirementName") %>'>
                </asp:Label>

            </ItemTemplate>


            <EditItemTemplate>

                <asp:TextBox
                    ID="TextRequirementEditName"
                    runat="server"
                    Text='<%# Bind("RequirementName") %>'
                    MaxLength="100"
                    Width="250px">
                </asp:TextBox>

                <br />

                <asp:RequiredFieldValidator
                    ID="ReqRequirementEditName"
                    runat="server"
                    ControlToValidate="TextRequirementEditName"
                    ValidationGroup="RequirementEdit"
                    ErrorMessage="اسم المتطلب مطلوب."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegRequirementEditName"
                    runat="server"
                    ControlToValidate="TextRequirementEditName"
                    ValidationGroup="RequirementEdit"
                    ValidationExpression="^.{1,100}$"
                    ErrorMessage="اسم المتطلب يجب ألا يتجاوز 100 حرف."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </EditItemTemplate>

        </asp:TemplateField>


        <asp:TemplateField
            HeaderText="وصف المتطلب">

            <ItemTemplate>

                <asp:Label
                    ID="LabRequirementDescriptionValue"
                    runat="server"
                    Text='<%# Eval("RequirementDescription") %>'>
                </asp:Label>

            </ItemTemplate>


            <EditItemTemplate>

                <asp:TextBox
                    ID="TextRequirementEditDescription"
                    runat="server"
                    Text='<%# Bind("RequirementDescription") %>'
                    TextMode="MultiLine"
                    Rows="3"
                    MaxLength="500"
                    Width="350px">
                </asp:TextBox>

                <br />

                <asp:RequiredFieldValidator
                    ID="ReqRequirementEditDescription"
                    runat="server"
                    ControlToValidate="TextRequirementEditDescription"
                    ValidationGroup="RequirementEdit"
                    ErrorMessage="وصف المتطلب مطلوب."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RequiredFieldValidator>

                <asp:RegularExpressionValidator
                    ID="RegRequirementEditDescription"
                    runat="server"
                    ControlToValidate="TextRequirementEditDescription"
                    ValidationGroup="RequirementEdit"
                    ValidationExpression="^.{1,500}$"
                    ErrorMessage="وصف المتطلب يجب ألا يتجاوز 500 حرف."
                    Display="Dynamic"
                    CssClass="validation-message">
                </asp:RegularExpressionValidator>

            </EditItemTemplate>

        </asp:TemplateField>



        <asp:TemplateField
            HeaderText="إجراء">

            <ItemTemplate>

                <asp:Button
                    ID="ButEditRequirement"
                    runat="server"
                    Text="تعديل"
                    CommandName="Edit"
                    CausesValidation="false" />

            </ItemTemplate>


            <EditItemTemplate>

                <asp:Button
                    ID="ButUpdateRequirement"
                    runat="server"
                    Text="حفظ"
                    CommandName="Update"
                    ValidationGroup="RequirementEdit"
                    CausesValidation="true" />

                <asp:Button
                    ID="ButCancelRequirement"
                    runat="server"
                    Text="إلغاء"
                    CommandName="Cancel"
                    ValidationGroup="RequirementEdit"
                    CausesValidation="false" />

            </EditItemTemplate>

        </asp:TemplateField>


        <asp:TemplateField
            HeaderText="حذف">

            <ItemTemplate>

                <asp:Button
                    ID="ButDeleteRequirement"
                    runat="server"
                    Text="حذف"
                    CommandArgument='<%# Eval("RequirementID") %>'
                    CausesValidation="false"
                    OnClick="ButDeleteRequirement_Click"
                    OnClientClick="return confirm('هل أنت متأكد من حذف هذا المتطلب؟ سيحذف إنجاز المتدربين المرتبط به أيضًا. لا يمكن التراجع عن هذه العملية.');">
                </asp:Button>

            </ItemTemplate>

        </asp:TemplateField>

    </Columns>

</asp:GridView>
        </div>

</div>

</asp:Content>