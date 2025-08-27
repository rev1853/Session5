using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5_PromotionsApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;

            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;



            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        private static System.Reflection.Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            var name = new AssemblyName(args.Name).Name + ".dll";
            var assembly = Assembly.GetExecutingAssembly();

            if (assembly.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith(name)) is string resource)
            {
                using (var stream = assembly.GetManifestResourceStream(resource))
                {
                    using (var ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return Assembly.Load(ms.ToArray());
                    }
                }
            }

            return null;
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"An error has been occurred, Detail: {(e.ExceptionObject as Exception).Message}");
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show($"An error has been occurred, Detail: {e.Exception.Message}");
        }
    }
}
