using System;

namespace SupportApp
{
    /// <summary>Содержит точку входа в приложение.</summary>
    internal static class Program
    {
        /// <summary>Инициализирует Windows Forms и открывает главную форму.</summary>
        [STAThread]
        private static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application
                .SetCompatibleTextRenderingDefault(false);
            System.Windows.Forms.Application.Run(new MainForm());
        }
    }
}
