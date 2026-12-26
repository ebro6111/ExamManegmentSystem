namespace ExamPlatform.Services;

/// <summary>
/// Logs the user out after a period without mouse/keyboard input.
/// Uses a WinForms Timer plus an application-wide message filter. Paused during exams.
/// </summary>
public sealed class InactivityService : IMessageFilter
{
    public static InactivityService Instance { get; } = new();

    private const int WM_KEYDOWN = 0x0100;
    private const int WM_MOUSEMOVE = 0x0200;
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_MOUSEWHEEL = 0x020A;

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private TimeSpan _timeout = TimeSpan.FromMinutes(15);
    private DateTime _lastActivity = DateTime.Now;
    private bool _filterInstalled;

    public bool Paused { get; private set; }
    public event EventHandler? TimedOut;

    private InactivityService()
    {
        _timer.Tick += OnTick;
    }

    public void Start(int minutes)
    {
        if (minutes <= 0) return;
        _timeout = TimeSpan.FromMinutes(minutes);
        _lastActivity = DateTime.Now;
        Paused = false;
        if (!_filterInstalled)
        {
            Application.AddMessageFilter(this);
            _filterInstalled = true;
        }
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        if (_filterInstalled)
        {
            Application.RemoveMessageFilter(this);
            _filterInstalled = false;
        }
    }

    public void Pause() => Paused = true;

    public void Resume()
    {
        _lastActivity = DateTime.Now;
        Paused = false;
    }

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg is WM_KEYDOWN or WM_MOUSEMOVE or WM_LBUTTONDOWN or WM_RBUTTONDOWN or WM_MOUSEWHEEL)
            _lastActivity = DateTime.Now;
        return false;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (Paused)
        {
            _lastActivity = DateTime.Now;
            return;
        }
        if (DateTime.Now - _lastActivity >= _timeout)
        {
            _timer.Stop();
            TimedOut?.Invoke(this, EventArgs.Empty);
        }
    }
}
