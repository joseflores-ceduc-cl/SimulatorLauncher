
using System.Diagnostics;

namespace SimulatorLauncher
{
    public static class LauncherConfigurationManager
    {
        public static LauncherConfiguration Current { get; } = CreateCurrentConfiguration();

        static LauncherConfiguration CreateCurrentConfiguration()
        {
            // Nota: la configuración genérica para todos los proyectos, se realiza en el archivo Settings.settings.
#if TRUCK
            return CreateTruckConfiguration();
#elif PORT                
            return CreatePortConfiguration();
#else
            throw new InvalidOperationException($"LauncherConfigurationManager: Seleccione un build de configuración antes de compilar.");
#endif
        }

        public static LauncherConfiguration CreateTruckConfiguration()
        {
            return new LauncherConfiguration()
            {
                WindowTitle = "Simulador Camión Minero Ceduc UCN - Asistente de Instalación",
                EnableCheckForLauncherUpdate = true,
                LauncherVersionSharedFolder = "Launcher",
                EnableLicenseValidation = true,
                BuildsSharedFolder = string.Empty, // No hay una carpeta adicional a los builds del simulador del camión
                SimulatorFolderName = "CeducMiningTruck",
                EnablePipeHandshake = true,
                ShortcutName = "Simulador Minero Ceduc UCN",
            };
        }

        public static LauncherConfiguration CreatePortConfiguration()
        {
            return new LauncherConfiguration()
            {
                WindowTitle = "Simulador Portuario Ceduc UCN - Asistente de Instalación",
                EnableCheckForLauncherUpdate = true,
                LauncherVersionSharedFolder = "PortLauncher",
                EnableLicenseValidation = false,
                BuildsSharedFolder = "PortBuilds", // Dentro de SharedPath, esta carpeta tiene los builds del simulador portuario.
                SimulatorFolderName = "CeducPort",
                EnablePipeHandshake = false,
                ShortcutName = "Simulador Portuario Ceduc UCN",
            };
        }
    }
}
