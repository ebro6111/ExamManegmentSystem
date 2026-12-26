namespace ExamPlatform.Helpers;

/// <summary>
/// Base for modal editor dialogs. Derived forms drop their controls into pnlContent
/// (in the Designer) and override OnSave() to validate and persist.
/// </summary>
public partial class DialogBase : Form
{
    public DialogBase()
    {
        InitializeComponent();
    }

    /// <summary>Return true to close the dialog with DialogResult.OK.</summary>
    protected virtual bool OnSave() => true;

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (OnSave())
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
