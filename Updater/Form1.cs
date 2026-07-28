using System.Diagnostics;
using System.IO.Compression;

namespace Updater
{
    public partial class Form1 : Form
    {
        private string targetAppCurrentFolder;
        private string zipPath;

        public Form1(string[] args)
        {
            InitializeComponent();

            if (args.Length >= 2)
            {
                targetAppCurrentFolder = args[0];
                targetAppCurrentFolder = targetAppCurrentFolder.TrimEnd(Path.DirectorySeparatorChar);
                zipPath = args[1];
            }
            else
            {
                targetAppCurrentFolder = string.Empty;
                zipPath = string.Empty;
            }

        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            UpdateTargetApplication();
        }

        async void UpdateTargetApplication()
        {
            try
            {
                SetFormTitles("Proceso de actualización en curso", "Descomprimiendo archivos y preparando la nueva versión.");

                Debug.WriteLine("Inicio del Updater");
                Debug.WriteLine($"Argumentos: {targetAppCurrentFolder} {zipPath}");

                // 1. Esperar a que la aplicación target esté completamente cerrada.
                int delayMs = (int)(AppConfig.UpdaterDelay * 1000f);
                await Task.Delay(delayMs);

                // 2. Extraer el zip temporalmente en carpeta TempCurrent
                await ExtractNewVersion();

                // 3. Borrar el .zip
                if (File.Exists(zipPath))
                    File.Delete(zipPath);

                // 4. Buscar el .exe en carpeta tempCurrent y obtener la carpeta padre que se debe mover.
                string exeInsideTemp = Directory.GetFiles(AppConfig.TempCurrentFolder, "*.exe", SearchOption.AllDirectories)
                    .FirstOrDefault() ?? string.Empty;

                if (string.IsNullOrEmpty(exeInsideTemp))
                {
                    ManageError("No se encontró ningún archivo .exe dentro del ZIP extraído.");
                    return;
                }
                DebugWriteLine($"exeInsideTemp: {exeInsideTemp}");

                // Carpeta que contiene al ejecutable (ej: /tempCurrent/SimulatorLauncher_v2.0/)
                string folderToMove = Path.GetDirectoryName(exeInsideTemp) ?? string.Empty;
                DebugWriteLine($"folderToMove: {folderToMove}");

                DebugWriteLine($"Intentando borrar CONTENIDO de la carpeta: {targetAppCurrentFolder}");
                // 5. Borrar el CONTENIDO de la carpeta target, que tiene la actual versión de la aplicación.
                DeleteDirectoryContents(targetAppCurrentFolder);

                DebugWriteLine($"Carpeta borrada exitosamente: {targetAppCurrentFolder}");

                // 6. Mover folderToMove a targetAppCurrentFolder
                MoveFolderContents(folderToMove, targetAppCurrentFolder);

                // 7. Borrar tempCurrent
                if (Directory.Exists(AppConfig.TempCurrentFolder))
                {
                    DebugWriteLine($"Directorio a borrar: {AppConfig.TempCurrentFolder}");
                    Directory.Delete(AppConfig.TempCurrentFolder, true);
                }

                // 8. Buscar el .exe en la carpeta final y ejecutar
                string exeFinal = Directory.GetFiles(targetAppCurrentFolder, "*.exe", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault() ?? string.Empty;

                if (string.IsNullOrEmpty(exeFinal))
                {
                    ManageError("No se encontró un ejecutable en la carpeta final.");
                    return;
                }
                
                DebugWriteLine($"Ejecutando aplicación: {exeFinal}");
                Process.Start(exeFinal);
                Application.Exit();

            }
            catch (Exception ex)
            {
                ResetProgressBar(0);
                SetFormTitles("Error en la actualización", "El Updater no pudo completar la operación.");
                errorLabel.Text = "Se produjo un problema inesperado durante la actualización.\n" +
                                  "Contacte a soporte técnico indicando el siguiente detalle:.\n" +
                                  "Error: " + ex.Message;
                buttonClose.Enabled = true;
                DebugWriteLine($"UpdateTargetApplication.Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Mueve el contenido de una carpeta (carpetas + archivos)
        /// hacia otra carpeta destino, sin borrar la carpeta destino.
        /// </summary>
        /// <param name="sourceFolder">Carpeta desde donde se tomarán los archivos.</param>
        /// <param name="targetFolder">Carpeta destino donde se moverán los archivos.</param>
        public void MoveFolderContents(string sourceFolder, string targetFolder)
        {
            if (!Directory.Exists(sourceFolder))
                throw new DirectoryNotFoundException($"La carpeta de origen no existe: {sourceFolder}");

            if (!Directory.Exists(targetFolder))
                Directory.CreateDirectory(targetFolder);

            // Normalizar rutas (quitar \ final)
            sourceFolder = sourceFolder.TrimEnd(Path.DirectorySeparatorChar);
            targetFolder = targetFolder.TrimEnd(Path.DirectorySeparatorChar);

            // -------------------------------------------------------------------
            // 1. Mover directorios
            // -------------------------------------------------------------------
            foreach (string dir in Directory.GetDirectories(sourceFolder))
            {
                string dirName = Path.GetFileName(dir);
                string destDir = Path.Combine(targetFolder, dirName);

                // Si existe un directorio previo con el mismo nombre, lo borramos
                if (Directory.Exists(destDir))
                    Directory.Delete(destDir, true);

                Directory.Move(dir, destDir);
            }

            // -------------------------------------------------------------------
            // 2. Mover archivos
            // -------------------------------------------------------------------
            foreach (string file in Directory.GetFiles(sourceFolder))
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(targetFolder, fileName);

                // Si existe un archivo previo con el mismo nombre, lo borramos
                if (File.Exists(destFile))
                    File.Delete(destFile);

                File.Move(file, destFile);
            }
        }



        // Código para borrar SOLO el contenido de la carpeta
        void DeleteDirectoryContents(string path)
        {
            if (!Directory.Exists(path))
                return;

            // Borrar archivos
            foreach (var file in Directory.GetFiles(path))
            {
                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
            }

            // Borrar subcarpetas
            foreach (var dir in Directory.GetDirectories(path))
            {
                Directory.Delete(dir, true);
            }
        }

        private async Task ExtractNewVersion()
        {
            SetFormTitles("Extrayendo archivos", "Descomprimiendo el paquete en la carpeta de instalación seleccionada.");
            progressBarLabel.Text = "Extrayendo el contenido, no cierre la aplicación...";

            string tempExtractFolder = AppConfig.TempCurrentFolder;
            EnsureCleanDirectory(tempExtractFolder);
            DebugWriteLine($"Ruta de extracción temporal: {Path.GetFullPath(tempExtractFolder)}");

            //La barra de progreso no mostrará un porcentaje real, pero se moverá mientras trabaja.
            MarqueeProgressBar();
            await Task.Run(() =>
            {
                ZipFile.ExtractToDirectory(zipPath, tempExtractFolder);
            });
            ResetProgressBar(100);
            DebugWriteLine($"Archivo: {zipPath}: descomprimido OK.");
        }

        void SetFormTitles(string titleText, string subtitleText)
        {
            title.Text = titleText;
            subtitle.Text = subtitleText;
        }

        private void ResetProgressBar(int value)
        {
            installationProgressBar.Style = ProgressBarStyle.Blocks;
            installationProgressBar.MarqueeAnimationSpeed = 0;
            installationProgressBar.Value = value;
        }

        private void MarqueeProgressBar()
        {
            installationProgressBar.Style = ProgressBarStyle.Marquee;
            installationProgressBar.MarqueeAnimationSpeed = 30;
        }

        void EnsureCleanDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            Directory.CreateDirectory(path);
        }

        public static void DebugWriteLine(string message)
        {
            Debug.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - {message}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBarLabel.Text = string.Empty;
            errorLabel.Text = string.Empty;
            buttonClose.Enabled = false;
            SetLauncherVersion();
        }

        void SetLauncherVersion()
        {
            string versionDesc = "Asistente de Actualización Ceduc " + AppConfig.FileVersion;
            labelVersionInstallationTab.Text = versionDesc;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ManageError(string error)
        {
            SetFormTitles("Ha ocurrido un error", "Se produjo un problema durante la operación.");
            errorLabel.Text = "Error: " + error;
            buttonClose.Enabled = true;
        }
    }
}
