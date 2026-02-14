using System;
using System.IO;
using System.Windows;
using CefSharp;
using CefSharp.Wpf;
using log4net;
using log4net.Config;

namespace InvoiceManager
{
    public partial class App : Application
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(App));

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialize Logging
            var logConfig = new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config"));
            XmlConfigurator.Configure(logConfig);
            Log.Info("Application starting...");

            // Initialize CefSharp
            var settings = new CefSettings()
            {
                CachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "InvoiceManager\\CefCache")
            };
            Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null);

            // Global Exception Handling
            AppDomain.CurrentDomain.UnhandledException += (s, args) => 
                Log.Fatal($"Unhandled exception: {args.ExceptionObject}");
            
            this.DispatcherUnhandledException += (s, args) => {
                Log.Error($"UI Dispatcher exception: {args.Exception.Message}", args.Exception);
                args.Handled = true;
                MessageBox.Show("A critical error occurred. Please check logs.", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Cef.Shutdown();
            base.OnExit(e);
        }
    }
}
