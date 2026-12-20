using System.Diagnostics;

namespace Presentation;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        if (!Debugger.IsAttached)
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                ShowUnexpectedError(e.ExceptionObject as Exception);
        }

        Application.Run(new MainForm());
    }

    private static void ShowUnexpectedError(Exception ex)
    {
        MessageBox.Show(
            "Произошла непредвиденная ошибка.\n\n" + (ex?.Message ?? "Неизвестная ошибка") +
            "\n\nЕсли ошибка повторяется, перезапустите приложение.",
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
