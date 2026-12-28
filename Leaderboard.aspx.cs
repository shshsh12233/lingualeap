using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using LinguaLeapWebForms.Data;
using LinguaLeapWebForms.Models;
using Microsoft.AspNet.Identity;

namespace LinguaLeapWebForms
{
    // Weekly leaderboard (rules in Data/Leaderboard.cs). Anyone can view it; only members are ranked.
    // Named LeaderboardPage because Leaderboard is the class in Data.
    public partial class LeaderboardPage : Page
    {
        private const int TopCount = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            using (var db = new ApplicationDbContext())
            {
                var thisWeek = Leaderboard.ThisWeek;
                var board = Leaderboard.ForWeek(db, thisWeek);
                var me = Request.IsAuthenticated ? User.Identity.GetUserId() : null;
                var isMember = User.IsInRole(Roles.RegisteredMember);

                WeekText.Text = "This week: " + HttpUtility.HtmlEncode(Leaderboard.WeekLabel(thisWeek));

                var top = board.Where(x => x.Rank <= TopCount).ToList();
                var mine = board.FirstOrDefault(x => x.UserId == me);

                // Outside the top 10, the member's own row is added at the bottom.
                if (mine != null && !top.Contains(mine))
                {
                    top.Add(mine);
                }

                var showcase = Badges.ShowcaseFor(db, top.Select(x => x.UserId));
                BoardRows.DataSource = top.Select(x => Row(x, showcase, x.UserId == me)).ToList();
                BoardRows.DataBind();
                BoardPanel.Visible = top.Count > 0;
                EmptyBoard.Visible = top.Count == 0;

                if (isMember)
                {
                    YouPanel.Visible = true;
                    if (mine == null)
                    {
                        YouRank.Text = "&ndash;";
                        YouHeadline.Text = "You're not on the board yet this week.";
                        YouDetail.Text = "Finish a quiz to score points.";
                    }
                    else
                    {
                        YouRank.Text = "#" + mine.Rank;
                        YouHeadline.Text = "You're #" + mine.Rank + " with " + mine.Points + " points.";
                        var ahead = board.Where(x => x.Points > mine.Points).OrderBy(x => x.Points).FirstOrDefault();
                        YouDetail.Text = ahead == null
                            ? "You're in first place. Keep going to stay there."
                            : (ahead.Points - mine.Points) + " more points to move up.";
                    }
                }

                var lastWeek = thisWeek.AddDays(-7);
                var podium = Leaderboard.ForWeek(db, lastWeek).Where(x => x.Rank <= 3).ToList();
                LastWeekPanel.Visible = podium.Count > 0;
                LastWeekText.Text = HttpUtility.HtmlEncode(Leaderboard.WeekLabel(lastWeek));
                LastWeekRows.DataSource = podium.Select(x => Row(x, new Dictionary<string, Badges.Badge>(), false)).ToList();
                LastWeekRows.DataBind();
            }
        }

        private object Row(Leaderboard.Entry x, Dictionary<string, Badges.Badge> showcase, bool isMe)
        {
            return new
            {
                RankText = x.Rank == 1 ? "&#129351;" : x.Rank == 2 ? "&#129352;" : x.Rank == 3 ? "&#129353;" : x.Rank.ToString(),
                RankCss = x.Rank <= 3 ? "ll-rank-top ll-rank-" + x.Rank : string.Empty,
                RowCss = isMe ? "ll-row-you" : string.Empty,
                Avatar = Avatars.Html(x.UserId, x.UserName, "ll-avatar-sm"),
                Name = HttpUtility.HtmlEncode(Forum.DisplayNameOf(x.UserName)) + (isMe ? " <span class=\"text-muted small\">(you)</span>" : string.Empty),
                Chip = Badges.ChipFor(showcase, x.UserId),
                x.Quizzes,
                x.Points
            };
        }
    }
}
