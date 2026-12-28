<%@ Page Title="Leaderboard" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Leaderboard.aspx.cs" Inherits="LinguaLeapWebForms.LeaderboardPage" %>

<asp:Content ID="TitleSection" ContentPlaceHolderID="TitleContent" runat="server">Leaderboard</asp:Content>

<asp:Content ID="BodySection" ContentPlaceHolderID="MainContent" runat="server">

    <section>
        <header class="mb-4">
            <h1>Weekly leaderboard</h1>
            <p class="lead text-muted mb-1">
                <asp:Literal ID="WeekText" runat="server" /> &middot; resets every Monday at midnight (Malaysia time)
            </p>
            <p class="small text-muted mb-0">
                <strong>How points work:</strong> 10 points for every correct answer. Only your best try
                at each quiz this week counts, so learn something new rather than retaking the same quiz.
            </p>
        </header>

        <%-- The signed-in member's own standing, always visible even outside the top 10. --%>
        <asp:PlaceHolder ID="YouPanel" runat="server" Visible="false">
            <div class="ll-you-card mb-4">
                <span class="ll-you-rank"><asp:Literal ID="YouRank" runat="server" /></span>
                <div class="flex-grow-1">
                    <strong><asp:Literal ID="YouHeadline" runat="server" /></strong>
                    <div class="small text-muted"><asp:Literal ID="YouDetail" runat="server" /></div>
                </div>
                <a class="btn btn-primary btn-sm" href="<%: ResolveUrl("~/Languages.aspx") %>">Take a quiz</a>
            </div>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="EmptyBoard" runat="server" Visible="false">
            <div class="ll-empty-state mb-4">
                <div class="ll-empty-icon">&#127942;</div>
                <p class="mb-0">Nobody has scored yet this week. Finish a quiz to take first place.</p>
            </div>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="BoardPanel" runat="server">
            <div class="table-responsive mb-4">
                <table class="table align-middle ll-leaderboard">
                    <thead>
                        <tr>
                            <th scope="col" class="text-center" style="width: 4.5rem;">Rank</th>
                            <th scope="col">Member</th>
                            <th scope="col" class="text-center">Quizzes</th>
                            <th scope="col" class="text-end">Points</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="BoardRows" runat="server">
                            <ItemTemplate>
                                <tr class='<%# Eval("RowCss") %>'>
                                    <td class="text-center"><span class='ll-rank <%# Eval("RankCss") %>'><%# Eval("RankText") %></span></td>
                                    <td>
                                        <span class="d-inline-flex align-items-center flex-wrap gap-2">
                                            <%# Eval("Avatar") %>
                                            <span class="fw-semibold"><%# Eval("Name") %></span>
                                            <%# Eval("Chip") %>
                                        </span>
                                    </td>
                                    <td class="text-center"><%# Eval("Quizzes") %></td>
                                    <td class="text-end fw-bold"><%# Eval("Points") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="LastWeekPanel" runat="server" Visible="false">
            <h2 class="h5 mb-3">Last week's top 3 <span class="text-muted fw-normal small">(<asp:Literal ID="LastWeekText" runat="server" />)</span></h2>
            <div class="ll-podium">
                <asp:Repeater ID="LastWeekRows" runat="server">
                    <ItemTemplate>
                        <div class="ll-podium-item">
                            <span class='ll-rank <%# Eval("RankCss") %>'><%# Eval("RankText") %></span>
                            <%# Eval("Avatar") %>
                            <span class="fw-semibold"><%# Eval("Name") %></span>
                            <span class="text-muted small ms-auto"><%# Eval("Points") %> pts</span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <p class="small text-muted mt-2 mb-0">Whoever finishes a week in first place earns the &#127942; <strong>Weekly Champion</strong> badge.</p>
        </asp:PlaceHolder>
    </section>

</asp:Content>
