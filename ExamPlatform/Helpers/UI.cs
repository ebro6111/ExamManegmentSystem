using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ExamPlatform.Helpers;

public static class UI
{
    private const string Title = "ExamPlatform";

    public static void Info(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Warn(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>The DataRowView behind the grid's current row, or null.</summary>
    public static DataRowView? SelectedRow(DataGridView grid) =>
        grid.CurrentRow?.DataBoundItem as DataRowView;

    public static int? SelectedId(DataGridView grid, string column = "Id")
    {
        var row = SelectedRow(grid);
        if (row == null || row[column] == DBNull.Value) return null;
        return Convert.ToInt32(row[column]);
    }

    /// <summary>Re-selects the row with the given id after a reload.</summary>
    public static void SelectRow(DataGridView grid, string column, int? id)
    {
        if (id == null) return;
        foreach (DataGridViewRow r in grid.Rows)
        {
            if (r.DataBoundItem is DataRowView v && Convert.ToInt32(v[column]) == id.Value)
            {
                r.Selected = true;
                if (r.Cells.Count > 0)
                {
                    foreach (DataGridViewCell c in r.Cells)
                    {
                        if (c.Visible) { grid.CurrentCell = c; break; }
                    }
                }
                return;
            }
        }
    }

    public static string CsvEscape(object? value)
    {
        string s = value == null || value == DBNull.Value ? "" : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "";
        // Neutralise spreadsheet formula injection.
        if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
        if (s.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
            s = "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

    /// <summary>Unbiased cryptographic random number in [0, exclusiveMax).</summary>
    private static int RandomInt(int exclusiveMax)
    {
        var buffer = new byte[4];
        uint limit = uint.MaxValue - (uint.MaxValue % (uint)exclusiveMax);
        while (true)
        {
            Rng.GetBytes(buffer);
            uint value = BitConverter.ToUInt32(buffer, 0);
            if (value < limit) return (int)(value % (uint)exclusiveMax);
        }
    }

    /// <summary>Random temporary password that satisfies the policy (letters + digits).</summary>
    public static string RandomPassword()
    {
        const string letters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
        const string digits = "23456789";
        var sb = new StringBuilder();
        for (int i = 0; i < 7; i++) sb.Append(letters[RandomInt(letters.Length)]);
        for (int i = 0; i < 3; i++) sb.Append(digits[RandomInt(digits.Length)]);
        // Shuffle
        var chars = sb.ToString().ToCharArray();
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = RandomInt(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }
        return new string(chars);
    }
}
