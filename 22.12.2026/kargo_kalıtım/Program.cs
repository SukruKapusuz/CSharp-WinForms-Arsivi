namespace kargo_kalıtım
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new kargo()); // anaFor yerine kargo yazıldı
        }
    }
}
