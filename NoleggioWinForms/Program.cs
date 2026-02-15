using System;
using System.Windows.Forms;
using NoleggioLibrary;

namespace NoleggioWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}