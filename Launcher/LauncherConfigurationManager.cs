
using System.Diagnostics;

namespace SimulatorLauncher
{
    public enum LauncherConfigurationType { TruckSimulator, PortSimulator }

    public static class LauncherConfigurationManager
    {
        // En esta variable se debe configurar el tipo de configuración a usar para el launcher. Hacerlo antes de compilar una versión del launcher.
        public static LauncherConfigurationType LauncherConfigurationType = LauncherConfigurationType.PortSimulator;
        public static LauncherConfiguration Current { get; } = CreateCurrentConfiguration();

        static LauncherConfiguration CreateCurrentConfiguration()
        {
            switch (LauncherConfigurationType)
            {
                case LauncherConfigurationType.TruckSimulator:
                    return new LauncherConfiguration()
                    {
                        WindowTitle = "Simulador Camión Minero Ceduc UCN - Asistente de Instalación",
                        EnableCheckForLauncherUpdate = true,
                        LauncherVersionSharedFolder = "Launcher",
                        EnableLicenseValidation = true,
                        BuildsSharedFolder = string.Empty, // No hay una carpeta adicional a los builds del simulador del camión
                        SimulatorFolderName = "CeducMiningTruck",
                        //TODO revisar estas vars
                        SimulatorName = "TODO_TruckSimulator",
                        RemoteVersionFolder = "TODO_\\\\Servidor\\updatesim\\",
                        EnablePipeHandshake = true,

                    };
                case LauncherConfigurationType.PortSimulator:
                    return new LauncherConfiguration()
                    {
                        WindowTitle = "Simulador Portuario Ceduc UCN - Asistente de Instalación",
                        EnableCheckForLauncherUpdate = false, //TODO pasar a true al generar la versión Release
                        LauncherVersionSharedFolder = "PortLauncher",
                        EnableLicenseValidation = false,
                        BuildsSharedFolder = "PortBuilds", // Dentro de SharedPath, esta carpeta tiene los builds del simulador portuario.
                        SimulatorFolderName = "CeducPort",

                        SimulatorName = "TODO_STSSimulator",
                        RemoteVersionFolder = "TODO_\\\\Servidor\\updatesimSTS\\",
                        EnablePipeHandshake = false,
                    };
            }

            throw new InvalidOperationException($"LauncherConfigurationManager: '{LauncherConfigurationType}' no es soportado.");
        }
    }
}
