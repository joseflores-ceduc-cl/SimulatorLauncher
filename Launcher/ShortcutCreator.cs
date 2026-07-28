using IWshRuntimeLibrary;
using System.Diagnostics;

namespace SimulatorLauncher
{
    public static class ShortcutCreator
    {
        public static void CreateDesktopShortcut(bool forceRecreate = false)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);            
            string shortcutPath = Path.Combine(desktopPath, AppConfig.ShortcutName + ".lnk");

            // Si ya existe, no hacemos nada, si es que el argumento lo pide así.
            if (System.IO.File.Exists(shortcutPath) && !forceRecreate)
            {
                return;
            }

            //string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location; // Esto me retorna el .dll
            //string exePath = Process.GetCurrentProcess().MainModule!.FileName; // Esto sí me retorna el .exe
            string exePath = Application.ExecutablePath; // Esta forma es más sencilla de obtener el .exe

            Form1.DebugWriteLine($"Se creará acceso directo a este .exe: {exePath}");

            WshShell shell = new WshShell();
            IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);

            shortcut.Description = AppConfig.ShortcutName;
            shortcut.TargetPath = exePath;
            shortcut.WorkingDirectory = Path.GetDirectoryName(exePath); // Otra opción: AppDomain.CurrentDomain.BaseDirectory;
            shortcut.IconLocation = exePath;  // Usa el mismo ícono del ejecutable
            shortcut.Save();
        }
    }
}
