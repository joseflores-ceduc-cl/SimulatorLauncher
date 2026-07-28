
namespace SimulatorLauncher
{
    public class LauncherConfiguration
    {
        public string WindowTitle = string.Empty;
        public bool EnableCheckForLauncherUpdate;
        public string LauncherVersionSharedFolder = string.Empty; // ej: \\Servidor\updatesim\

        public bool EnableLicenseValidation;
        // TODO agregar todas las propiedades de configuración necesarias
        public string SimulatorName = string.Empty;
        public string RemoteVersionFolder = string.Empty; // ej: \\Servidor\updatesim\
        public bool EnablePipeHandshake;
        
    }
}
