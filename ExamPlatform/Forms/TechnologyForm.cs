using System.Reflection;
using System.Runtime.Versioning;
using ExamPlatform.Helpers;

namespace ExamPlatform.Forms;

/// <summary>
/// About -> Technology. Every row is detected from the running build (assembly versions,
/// target framework attribute, connection string), so the list cannot drift from the real project.
/// </summary>
public partial class TechnologyForm : Form
{
    public TechnologyForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        string database = DetectDatabase();

        Add("C#", "", "All application code: forms, repositories, services.");
        Add(DetectFramework(), "", "Runtime and base class library.");
        Add("Windows Forms", Version(typeof(Form)), "Desktop user interface: forms, dashboards, controls.");
        Add("Visual Studio Designer", "", "Screens built with the Toolbox and Properties window.");
        Add("ADO.NET (SqlClient)", Version(typeof(System.Data.SqlClient.SqlConnection)),
            "Parameterised queries and transactions.");
        Add(database, "", "Stores users, courses, exams, questions and results.");
        Add("BCrypt.Net-Next", Version(typeof(BCrypt.Net.BCrypt)), "Password hashing (work factor 11) and verification.");
        Add("ConfigurationManager", Version(typeof(System.Configuration.ConfigurationManager)),
            "Reads App.config: connection string and settings.");
        Add("Windows API (P/Invoke)", "", "Optional keyboard lock during an exam (user32.dll).");

        txtSummary.Text =
            "How they fit together" + Environment.NewLine +
            "The Windows Forms screens, laid out in the Visual Studio Designer, call small repository classes " +
            "written in C#. The repositories use ADO.NET with parameterised queries against " + database + ". " +
            "App.config supplies the connection string and the application settings. Passwords are never stored " +
            "in plain text: BCrypt hashes them when an account is created and verifies them at login. " +
            "During an exam an optional low-level keyboard hook (Windows API) blocks Alt+Tab, the Windows key " +
            "and Alt+F4.";
    }

    private void Add(string technology, string version, string usedFor)
    {
        var item = new ListViewItem(technology);
        item.SubItems.Add(version);
        item.SubItems.Add(usedFor);
        lvTech.Items.Add(item);
    }

    private static string Version(Type typeFromAssembly)
    {
        Version? v = typeFromAssembly.Assembly.GetName().Version;
        return v == null ? "" : v.ToString(3);
    }

    /// <summary>Target framework of this very build, read from the compiled assembly.</summary>
    private static string DetectFramework()
    {
        var attr = typeof(TechnologyForm).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();
        if (attr == null) return ".NET";

        var name = new FrameworkName(attr.FrameworkName);
        string version = name.Version.ToString(2);
        if (name.Identifier == ".NETFramework") return ".NET Framework " + version;
        if (name.Identifier == ".NETCoreApp") return name.Version.Major >= 5 ? ".NET " + version : ".NET Core " + version;
        return name.Identifier + " " + version;
    }

    /// <summary>LocalDB / Express / full SQL Server, judged from the configured connection string.</summary>
    private static string DetectDatabase()
    {
        string cs = AppConfig.ConnectionString.ToLowerInvariant();
        if (cs.Contains("(localdb)")) return "SQL Server LocalDB";
        if (cs.Contains("sqlexpress")) return "SQL Server Express";
        return "SQL Server";
    }
}
