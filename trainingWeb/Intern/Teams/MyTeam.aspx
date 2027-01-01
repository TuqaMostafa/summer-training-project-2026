<%@ Page Title="فريقي"
    Language="C#"
    MasterPageFile="~/trainingWeb/Intern/Intern.Master"
    AutoEventWireup="true"
    CodeBehind="MyTeam.aspx.cs"
    Inherits="tuqa13724App.trainingWeb.Intern.Teams.MyTeam" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="my-team-page">

        <h2>فريقي</h2>

        <asp:Label
            ID="LabTeamMessage"
            runat="server"
            ForeColor="Red"
            CssClass="team-message">
        </asp:Label>



        <div class="team-info-card">

            <div class="team-info-grid">

                <div class="team-info-field team-name-field">

                    <asp:Label
                        ID="LabTeamNameTitle"
                        runat="server"
                        Text="اسم الفريق:"
                        CssClass="team-section-title">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextTeamName"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="100">
                    </asp:TextBox>

                </div>


                <div class="team-info-field team-leader-field">

                    <asp:Label
                        ID="LabLeaderName"
                        runat="server"
                        Text="القائد:"
                        CssClass="team-section-title">
                    </asp:Label>

                    <asp:TextBox
                        ID="TextLeader"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="200">
                    </asp:TextBox>

                </div>

            </div>


            <div class="team-members-section">

                <asp:Label
                    ID="LabMemberNames"
                    runat="server"
                    Text="الأعضاء:"
                    CssClass="team-section-title">
                </asp:Label>

                <div class="team-members-grid">

                    <asp:TextBox
                        ID="TextMembers1"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="200">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="TextMembers2"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="200">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="TextMembers3"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="200">
                    </asp:TextBox>

                    <asp:TextBox
                        ID="TextMembers4"
                        runat="server"
                        ReadOnly="true"
                        MaxLength="200">
                    </asp:TextBox>

                </div>

            </div>


            <div class="team-leader-actions">

                <asp:Button
                    ID="ButAddMember"
                    runat="server"
                    Text="إضافة عضو"
                    Visible="false"
                    CausesValidation="false"
                    OnClick="ButAddMember_Click">
                </asp:Button>

                <asp:Label
                    ID="LabInvitationStatus"
                    runat="server"
                    Visible="false">
                </asp:Label>

            </div>

        </div>


        <asp:Panel
            ID="PanelRequests"
            runat="server"
            Visible="false"
            CssClass="team-requests">

            <h3>طلبات الانضمام</h3>

            <asp:Repeater
                ID="RepeaterRequests"
                runat="server"
                OnItemCommand="RepeaterRequests_ItemCommand">

                <ItemTemplate>

                    <div class="team-request-item">

                        <asp:Label
                            ID="LabRequestMessage"
                            runat="server"
                            Text='<%# "المتدرب " + Eval("MemberName") + " يريد الانضمام إلى فريقك." %>'>
                        </asp:Label>

                        <div class="team-request-actions">

                            <asp:Button
                                ID="ButAcceptRequest"
                                runat="server"
                                Text="قبول"
                                CommandName="Accept"
                                CommandArgument='<%# Eval("RequestID") %>'
                                CausesValidation="false">
                            </asp:Button>

                            <asp:Button
                                ID="ButRejectRequest"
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

    </div>

</asp:Content>