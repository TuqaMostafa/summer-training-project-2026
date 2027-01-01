<%@ Page Title="الفريق"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="NoTeam.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.Teams.NoTeam" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="no-team-page">

        <h2>الفريق</h2>

        <asp:Label
            ID="LabMessage"
            runat="server"
            Text="أنت غير منضم إلى أي فريق حاليًا."
            CssClass="no-team-message">
        </asp:Label>


        <asp:Panel
            ID="PanelInvitations"
            runat="server"
            Visible="false"
            CssClass="team-invitations">

            <h3>دعوات الانضمام إلى الفرق</h3>

            <asp:Repeater
                ID="RepeaterInvitations"
                runat="server"
                OnItemCommand="RepeaterInvitations_ItemCommand">

                <ItemTemplate>

                    <div class="team-invitation-item">

                        <asp:Label
                            ID="LabInvitation"
                            runat="server"
                            Text='<%# "لقد دُعيتَ للانضمام إلى فريق " + Eval("TeamName") + " من القائد " + Eval("LeaderName") + "." %>'>
                        </asp:Label>

                        <div class="team-invitation-actions">

                            <asp:Button
                                ID="ButAcceptInvitation"
                                runat="server"
                                Text="موافقة"
                                CommandName="Accept"
                                CommandArgument='<%# Eval("RequestID") %>'
                                CausesValidation="false">
                            </asp:Button>

                            <asp:Button
                                ID="ButRejectInvitation"
                                runat="server"
                                Text="رفض"
                                CommandName="Reject"
                                CommandArgument='<%# Eval("RequestID") %>'
                                CausesValidation="false">
                            </asp:Button>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </asp:Panel>


        <asp:Panel
            ID="PanelPendingRequest"
            runat="server"
            Visible="false"
            CssClass="team-pending-request">

            <asp:Label
                ID="LabPendingRequest"
                runat="server">
            </asp:Label>

        </asp:Panel>



        <asp:Label
            ID="LabTeamMessage"
            runat="server"
            ForeColor="Red"
            CssClass="team-operation-message">
        </asp:Label>



        <div class="no-team-actions">

            <asp:Button
                ID="ButImLeader"
                runat="server"
                Text="أنا قائد الفريق"
                CausesValidation="false"
                OnClick="ButImLeader_Click">
            </asp:Button>

            <asp:Button
                ID="ButImMember"
                runat="server"
                Text="أعرف رقم ملف القائد"
                CausesValidation="false"
                OnClick="ButImMember_Click">
            </asp:Button>

        </div>

    </div>

</asp:Content>
