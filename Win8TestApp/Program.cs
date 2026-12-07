using Windows.UI.Xaml;

namespace Win8TestApp
{
    /// <summary>Entry point of the application.</summary>
    public static class Program
    {
        /// <summary>Starts the application.</summary>
        private static void Main(string[] args)
        {
            Application.Start(parameters => new App());
        }
    }
}
