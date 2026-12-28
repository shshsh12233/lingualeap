# LinguaLeap

A self-paced language-learning web application: short lessons, quizzes that mark
themselves, a community forum, and a daily learning streak.

Built for **CT050-3-2-WAPP Web Applications**, Asia Pacific University.

---

## Running it

You need **Visual Studio** (2019, 2022 or 18) with the **"ASP.NET and web
development"** workload ticked. That one checkbox installs everything else the
project needs: IIS Express, SQL Server LocalDB, and the web build targets.

```
1. Open LinguaLeapWebForms.sln
2. Copy  Web.Secrets.config.example  ->  Web.Secrets.config
   and put a password of your own in SeedAdmin:Password
3. Press F5
```

That is the whole setup. On first run the application creates its own database
in LocalDB and seeds five complete courses (Spanish, Japanese, Korean, Chinese and
Malay: 25 lessons, 25 quizzes, 125 questions). It also creates two accounts for
every role, all using the password from the file you just made:

| Role | Email |
|---|---|
| Administrator | `admin@lingualeap.local` |
| Administrator | `farid.hassan@lingualeap.local` |
| Teacher / Lecturer | `meiling.lim@lingualeap.local` |
| Teacher / Lecturer | `izzati.hamid@lingualeap.local` |
| Registered Member | `aisyah.rahman@example.com` |
| Registered Member | `jason.wong@example.com` |

A brand-new database also gets about a month of sample activity (`Data/DemoData.cs`):
quiz scores and weekly leaderboards, streaks, badges, forum discussions with
replies, a pending and a resolved report, announcements and notifications. All
dates are set relative to the day the database is created, so the demo always
looks current. Nothing to install, no script to run, no connection string to edit.

To start again from fresh demo data, delete the `LinguaLeapWebForms` database
(SQL Server Object Explorer → `(localdb)\MSSQLLocalDB`) and run the site.

Step 2 is optional. Skip it and the site still runs and still seeds the
courses - you simply will not have any accounts, so register your own through
the site. Staff roles then need an administrator, which only step 2 provides.

**Never move those two keys into `Web.config`.** `Web.Secrets.config` is
gitignored, and that is the only reason the password does not end up in this
public repository.

### If the project will not load

A message about `Microsoft.WebApplication.targets` not being found means the
**ASP.NET and web development** workload is missing. The `.csproj` already
searches for those targets across VS 2019, 2022 and 18 by itself, so a path
problem is unlikely.

### If the page looks unstyled

Hard-refresh once with **Ctrl+Shift+R**. Stylesheet URLs carry a version stamp
taken from the file's timestamp, so this should not happen, but a cache from
before that was added can survive.

---

## Technology

| | |
|---|---|
| Framework | ASP.NET **Web Forms** (`.aspx` + code-behind), .NET Framework 4.8 |
| Data | Entity Framework 6, SQL Server LocalDB |
| Identity | ASP.NET Identity 2.x on OWIN |
| Layout | Master page (`Site.master`), Bootstrap 5 grid and utilities |
| Design | "Playful Bright" - Baloo 2 and Nunito Sans, 14px radius, green/blue/amber |
| Themes | Light and dark mode for the whole site, saved on each account |
| Rewards | Badges for learners (automatic, plus custom ones from admins), shown on the forum, and a weekly leaderboard (Malaysia time) |
| Notifications | A bell with an unread count for every signed-in role; admin announcements |
| Validation | Web Forms validators - client-side **and** server-side on every form |

## Roles

| Role | Can do |
|---|---|
| Guest | Browse languages, read the first lesson of any course, read and search the forum; light/dark button in the top bar |
| Registered Member | Every lesson, quizzes, dashboard, streak, profile photo; earn badges, share them on the forum, rank on the weekly leaderboard; post, reply, edit, search and report in the forum |
| Teacher / Lecturer | Write and edit lessons with a word-processor editor and reorder them (positions renumber automatically), build quizzes and questions; post and reply in the forum |
| Administrator | Manage languages and accounts (create, edit, delete), moderate the forum, review reported content, send announcements, create and award badges |

## Layout of the code

```
Account/      sign in, register, profile, settings (light/dark), access denied
Member/       dashboard, lesson, quiz, quiz result, forum posting, reporting
Teacher/      lesson editor, quiz editor, question editor
Admin/        languages, accounts, reports, announcements, badges
Models/       EF6 entities
Data/         DbContext, database setup, seeding (courses and accounts), badges and
              leaderboard, forum
              moderation and reports, profile photos, streak tracking, themes, HTML sanitiser
Content/      stylesheets       Scripts/  jQuery, Bootstrap, lesson editor
App_Start/    Identity configuration
```

Each restricted folder has its own `Web.config` with an `<authorization>` block,
so access is enforced by the framework before a page runs, not by hiding links.

## Notes for markers

- **Validation runs on both sides.** Every form has ASP.NET validators, which
  emit client-side script *and* re-check on the server. Pages also carry HTML5
  constraints so the browser catches obvious mistakes first.
- **Quiz answers never reach the browser.** The correct option is not rendered
  into the page or the ViewState; marking happens server-side on submit.
- **Lesson content is sanitised.** The lesson editor accepts real HTML by
  design, so `ValidateRequest="false"` is scoped to that one page through a
  `<location>` block, and `Data/ContentSanitizer.cs` applies an allowlist before
  anything is stored.
- **Ownership is re-checked on postback**, not only on first load, so a crafted
  request cannot edit another member's post.
- **Moderation is reversible.** Hiding a forum post sets a flag; nothing is
  destroyed, and it can be restored. Reported content is hidden at once and waits
  for an administrator to restore it, keep it hidden, or delete it.
- **A notification bell for every role.** Replies to your post, badges, moderation
  decisions and report outcomes for members; new questions and lesson edits for
  teachers; reports (with a live queue count) and sign-ups for administrators;
  announcements for everyone. Notification links are only ever followed inside the
  site, and each one can only be opened by its owner.
- **Rewards for coming back.** Members earn badges automatically (streak
  milestones, first and perfect quizzes, finishing a language, forum activity,
  topping a week). They pick one to show beside their name on the forum, can
  share any badge as a forum post, and compete on a weekly leaderboard that
  counts only each quiz's best try, so retaking a quiz cannot farm points.
  Weeks reset every Monday at midnight Malaysia time. Administrators can also
  create custom badges ("Helpful in class") and award any badge by hand, and
  change each badge's name, icon, target (for example a 10-day streak instead
  of 7) or switch it off.
- **Dark mode without a flash.** The theme is written into the page on the
  server (`<html data-bs-theme="dark">`), so the first paint is already in the
  right colours. Every signed-in role has **Settings** and a one-click **Dark
  mode** switch in the menu under their name; the choice is saved on the account
  and follows them to any computer.
- **Listen buttons on lessons.** A speaker button next to each word or phrase
  reads it aloud in the lesson's language, using the browser's built-in speech
  (Web Speech API), so no audio files are stored. Voices are chosen in
  `Data/Pronunciation.cs` and the buttons are added by `Scripts/pronounce.js`;
  a browser without speech simply shows no buttons.
- **Friendly error pages.** A wrong link shows a "page not found" page and any
  unexpected error shows "Something went wrong", never a stack trace
  (`customErrors` on, `debug="false"`).

## Team

Liew Yu Yuan (TP076230) · Loh Ee Zun (TP077055) · Seath Tan ZiRen (TP077241)
