using System;
using System.Diagnostics;
using System.Reflection;

namespace SimulatorLauncher
{
    internal static class AppConfig
    {
        // === Google Drive ===
        //public static string VersionTxtFileId = Properties.Settings.Default.VersionTxtFileId;
        public const string GOOGLE_DRIVE_DIRECT_DOWNLOAD_PREFIX = "https://drive.google.com/uc?export=download&id=";

        public const string CRYPTO_KEY = "fsm/;H]NMM}l&jT+7VI(9t,B4(8nBx*1";

        //Este es el link de descarga directa, no es la URL que se obtiene desde "Compartir/Copiar enlace".
        public static string VersionTxtUrl => Properties.Settings.Default.VersionTxtUrl;//$"{GOOGLE_DRIVE_DIRECT_DOWNLOAD_PREFIX}{VersionTxtFileId}";

        // Nuevas variables para la lectura del build usando una ruta compartida
        public static string SharedPath => DecryptIfNeeded(Properties.Settings.Default.SharedPath);
        public static string Username => DecryptIfNeeded(Properties.Settings.Default.Username);
        public static string Password => DecryptIfNeeded(Properties.Settings.Default.Password);
        public static string BuildsSharedFolder => LauncherConfigurationManager.Current.BuildsSharedFolder;
        public static string VersionFilename => Properties.Settings.Default.VersionFilename; // Version del archivo build del simulador
        public static string? FileVersion => FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion; // Versión del launcher (esta aplicación). Se configura en las Propiedades/Paquete/Version del archivo.
        public static string LauncherVersionFilename => Properties.Settings.Default.LauncherVersionFilename;
        public static string LauncherVersionSharedFolder => LauncherConfigurationManager.Current.LauncherVersionSharedFolder;
        public static string UpdaterPath => Properties.Settings.Default.UpdaterPath;
        public static int TimeoutSimulatorProcess => Properties.Settings.Default.TimeoutSimulatorProcess;

        public static string ShortcutName => LauncherConfigurationManager.Current.ShortcutName;

        // === Instalación/Extracción ===
        // Carpeta donde se extraerá el simulador. Se limpia antes de cada instalación.
        public static string SimulatorInstallPath = System.IO.Path.Combine(Properties.Settings.Default.InstallationPath, LauncherConfigurationManager.Current.SimulatorFolderName);

        // Nombre del archivo temporal .zip durante la descarga
        public static readonly string TempZipPath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), "temp_simulator_latest.zip");

        // Nombre del archivo temporal .zip de la nueva versión del launcher
        public static readonly string TempZipPathLauncher = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(), "temp_launcher_latest.zip");

        public static string ProtocolVersionPipePayload => "2.0";

        // Tiempo máximo (ms) para HTTP (opcional)
        public const int HttpTimeoutMs = 1000 * 60 * 10; // 10 minutos

        

        private static string DecryptIfNeeded(string value)
        {
            if (!Properties.Settings.Default.UseCrypto)
                return value;

            if (string.IsNullOrEmpty(value))
                return value;

            return AesHelper.Decrypt(value, AppConfig.CRYPTO_KEY);
        }
    }
}
