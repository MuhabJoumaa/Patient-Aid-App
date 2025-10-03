using System;
using System.Windows.Forms;

namespace PatientAidApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        static readonly string connectionString = "Server=isabelle.db.elephantsql.com;Port=5432;Database=xzpivbdj;User Id=xzpivbdj;Password=sRAkldAqjf9ID4zA-WxJjNJI2rf7Upyz;";
        [STAThread]
        static void Main()
        {
            DatabaseManager databaseManager = new DatabaseManager(connectionString);
            databaseManager.Connect();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CreateAccountForm(databaseManager));
        }
    }
}
