
namespace SimulatorLauncher
{
    public class LauncherConfiguration
    {
        public string WindowTitle = string.Empty;
        public bool EnableCheckForLauncherUpdate;
        public string LauncherVersionSharedFolder = string.Empty;
        public bool EnableLicenseValidation;
        public string BuildsSharedFolder = string.Empty;
        public string SimulatorFolderName = string.Empty;

        // TODO agregar todas las propiedades de configuración necesarias
        public string SimulatorName = string.Empty;
        public string RemoteVersionFolder = string.Empty; // ej: \\Servidor\updatesim\
        public bool EnablePipeHandshake;

        
    }
}
