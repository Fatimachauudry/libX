using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    static class Program
    {
        [STAThread]
        static void Main() // This satisfies the CS5001 requirement
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // NOTE: You will need to add a new Form here since Library.UI was deleted
            Application.Run(new LoginForm());
        }
    }
}