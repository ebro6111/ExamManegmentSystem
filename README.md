# ExamPlatform (C# Windows Forms, .NET Framework 4.8, SQL Server LocalDB / Express)

All screens are built with the **Visual Studio Designer**: open any form or control in
the Solution Explorer, and edit it with the **Toolbox** and the **Properties** window.
Every screen has a `.Designer.cs` file; behaviour lives in the matching `.cs` file.

## Run
Visual Studio 2022 with the workloads ".NET desktop development" (includes the .NET Framework 4.8
targeting pack) and "Data storage and processing" (SQL Server LocalDB).
Open `ExamPlatform.sln` and press F5. The only NuGet package, BCrypt.Net-Next, restores automatically;
ADO.NET (System.Data.SqlClient) and ConfigurationManager are part of .NET Framework 4.8.
The database `ExamPlatformDb2` and all tables are created on first start.

First login: `admin` / `Admin@123`. You are forced to choose a new password.

While developing set `EnableLockdown` to `false` in `App.config`
(otherwise exams open full-screen and Alt+Tab / Win key / Alt+F4 are blocked).

## Roles
| Role    | Can do |
|---------|--------|
| Admin   | Manage users (add, edit, deactivate, reset password, delete), all courses (assign teachers, enroll students), all exams, all results |
| Teacher | Own courses and enrollments, exams and questions (MCQ and essay), publish exams, grade essay answers, results of own courses, CSV export |
| Student | See published exams of enrolled courses, take an exam (timer, auto-save, resume), results and answer review, profile, change password |

## Typical workflow
1. Admin creates a Teacher and some Students (Users tab). New users must change their password at first login.
2. Admin (or the teacher) creates a Course; **Enroll students**.
3. Teacher: Exams -> Add Exam -> Questions -> add questions -> Publish.
4. Student: Available Exams -> Start. MCQs are graded automatically on submit;
   essays appear under the teacher's "Grade Answers" tab. Status becomes *Graded* when nothing is pending.

## If the database name is already taken
If `ExamPlatformDb2` already exists with tables from another version, the app stops at start-up and says which
columns are missing. Change `Database=` in `App.config` to a new name (e.g. `ExamPlatformDb3`) or delete the old database.

## Project structure
```
Models/    User, Course, Exam, Question, Option, Answer, ExamSession (+ Roles / status constants)
Data/      DatabaseHelper (reads App.config, creates DB + tables), UserRepository, CourseRepository,
           ExamRepository, QuestionRepository, AnswerRepository, ExamSessionRepository
Services/  AuthService (BCrypt), InactivityService (WinForms Timer), LockdownService (Win32 hook)
Forms/     LoginForm, ChangePasswordForm, AdminDashboardForm, TeacherDashboardForm,
           StudentDashboardForm, ExamForm, ExamReviewForm, ManageQuestionsForm,
           ExamEditorForm, CourseEditorForm, UserEditorForm, EnrollStudentsForm
           (+ DashboardBase shared by the three dashboards)
Controls/  ManageUsersControl, ManageCoursesControl, ManageExamsControl, ViewResultsControl,
           GradeAnswersControl, AvailableExamsControl, StudentResultsControl, StudentProfileControl
Root/      ExamPlatform.sln, README.md; project folder holds ExamPlatform.csproj, App.config, app.manifest,
           GlobalUsings.cs, Program.cs
Helpers/   UI (message boxes, grid helpers, CSV escape), DialogBase (+Designer), AppConfig,
           Session, IRefreshable
```

### Designer notes
* `DashboardBase` and `DialogBase` are inherited forms. Their controls (`tabMain`, `pnlContent`,
  `btnOk`, `btnCancel`) are `protected`, so derived forms edit them in the Designer.
  Add controls to a dialog by dropping them on its content panel.
* Dashboards: each tab page holds one user control (drag a control from the Toolbox
  "ExamPlatform Components" section after the first build).
* `ExamForm` creates the question/option controls at runtime (their number depends on the data);
  its frame (header, timer, navigator, buttons) is designed in the Designer.
* If a Designer shows an inherited form blank, build the project first (Ctrl+Shift+B).

### Look and feel
Flat, modern theme: slate header bars, blue primary buttons, green (Start/Publish/Submit), red (Delete),
white buttons for secondary actions, striped data grids with a dark header, flat dashboard tabs and a
card layout for the About dialogs. Everything is set as normal Designer properties (BackColor, FlatStyle,
FlatAppearance, Font), so you can restyle a control in the Properties window.

| Colour | Value |
|---|---|
| Header / grid header | `30, 41, 59` |
| Primary (blue) | `37, 99, 235` |
| Success (green) | `22, 163, 74` |
| Danger (red) | `220, 38, 38` |
| Page background | `243, 244, 246` |

`Helpers/Theme.cs` holds the same colours for code that draws at run time (dashboard tabs, exam navigator),
and `Helpers/ThemeColorTable.cs` styles the About menu. Change those two files if you change the palette.

### About menu
`DashboardBase` owns the only `MenuStrip` (`menuMain`): **About -> Developer / Technology**
(Ctrl+Shift+D / Ctrl+Shift+T). Because the Admin, Teacher and Student dashboards inherit from it,
the menu appears on those three main pages and nowhere else (not on Login, the editor dialogs, or the exam).
`DeveloperForm` is plain Designer labels; `TechnologyForm` detects its rows from the running build.

## Configuration (App.config)
* `ExamDb` connection string (LocalDB by default; for SQL Server Express use `Server=.\SQLEXPRESS;Database=ExamPlatformDb2;Integrated Security=true;`)
* `InactivityTimeoutMinutes` automatic logout when idle (paused during an exam; 0 disables)
* `EnableLockdown` full-screen exam + keyboard lockdown

## Security notes
* Passwords: BCrypt (work factor 11), policy: 8+ characters with letters and digits.
* All SQL is parameterised. Login locks for 30 s after 5 failed attempts.
* Students can only start exams that are published and in a course they are enrolled in; one attempt per exam.
* CSV export neutralises spreadsheet formula injection.
* Ctrl+Alt+Del cannot be blocked by any application; lockdown is a deterrent, not a proctoring system.
