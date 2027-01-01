<%@ Page Title="الرئيسية" 
Language="C#" 
MasterPageFile="~/trainingWeb/Supervisor/Supervisor.master" 
AutoEventWireup="true" 
CodeBehind="Home.aspx.cs" 
Inherits="tuqa13724App.trainingWeb.Supervisor.Home" %> 
 
<asp:Content 
    ID="Content" 
    ContentPlaceHolderID="MainContent" 
    runat="server"> 

    <div class="supervisor-home">

        <asp:Label
            ID="LabHelloAdmin"
            runat="server"
            Text="أهلًا"
            CssClass="supervisor-welcome">
        </asp:Label>


        <asp:Label
            ID="LabStats"
            runat="server"
            Text="إحصائيات النظام"
            CssClass="supervisor-section-title">
        </asp:Label>


        <div class="supervisor-stats-grid">


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    المتدربين الحاليين
                </span>

                <asp:Label
                    ID="LabInternCount"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    الدفعات
                </span>

                <asp:Label
                    ID="LabBatchCount"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    مشاريع مرفوعة
                </span>

                <asp:Label
                    ID="LabUploadedProject"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    تحتاج تقييم
                </span>

                <asp:Label
                    ID="LabNeedEvaluation"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    مشاريع مكتملة
                </span>

                <asp:Label
                    ID="LabCompletedProject"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>


            <div class="supervisor-stat-card">

                <span class="supervisor-stat-title">
                    مشاريع مقيّمة
                </span>

                <asp:Label
                    ID="LabEvaluatedProject"
                    runat="server"
                    Text="0"
                    CssClass="supervisor-stat-number">
                </asp:Label>

            </div>

        </div>


        <div class="supervisor-progress-section">

            <asp:Label
                ID="LabProjectStatus"
                runat="server"
                Text="حالة المشاريع"
                CssClass="supervisor-section-title">
            </asp:Label>


            <asp:Label
                ID="LabProjectStatusText"
                runat="server"
                Text="جارٍ تحميل البيانات..."
                CssClass="supervisor-progress-info">
            </asp:Label>


            <div class="supervisor-progress">

                <div id="ProjectEvaluationBar"
                    runat="server"
                    class="supervisor-progress-fill"
                    style="width:0%;">
                </div>

            </div>

        </div>

    </div>

</asp:Content>