namespace Presentation;

internal static class UiHelper
{
    public static Label Lbl(string text, int x, int y) =>
        new Label { Text = text, Left = x, Top = y + 3, AutoSize = true };

    public static TextBox Txt(int x, int y, int w, bool multiline = false, int h = 23) =>
        new TextBox { Left = x, Top = y, Width = w, Height = h, Multiline = multiline,
                      ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };

    public static ComboBox Combo(int x, int y, int w) =>
        new ComboBox { Left = x, Top = y, Width = w, DropDownStyle = ComboBoxStyle.DropDownList };

    public static Button Btn(string text, int x, int y, int w = 120, DialogResult dr = DialogResult.None) =>
        new Button { Text = text, Left = x, Top = y, Width = w, Height = 28, DialogResult = dr };

    public static void Error(string msg) =>
        MessageBox.Show(msg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static void Info(string msg) =>
        MessageBox.Show(msg, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
