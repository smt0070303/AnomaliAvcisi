namespace AnomaliAvcisi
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

            // --- EKLEMEN GEREKEN SATIR BURASI ---
            // "muzik.wav" yerine kendi dosyanýn adýný tam olarak yazmalýsýn.
            MusicManager.PlayBackgroundMusic("muzik.wav");
            // ------------------------------------

            Application.Run(new Form1());
        }
    }
}