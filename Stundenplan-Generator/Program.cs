namespace Stundenplan_Generator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //check on every start if the database exists, if not it gets created (incl. all tables)
            Sql.databaseCheck();


            Application.Run(new MainForm());


        }
    }
}