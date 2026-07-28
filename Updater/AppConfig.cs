using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Updater
{
    public static class AppConfig
    {        
        public static float UpdaterDelay => Properties.Settings.Default.UpdaterDelay;

        public static string TempCurrentFolder => Properties.Settings.Default.TempCurrentFolder;
        public static string? FileVersion => FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; // Versión del updater (esta aplicación). Se configura en las Propiedades/Paquete/Version del archivo.

    }
}
