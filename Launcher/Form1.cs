using MachineIDLib;
using System.Diagnostics;
using System.IO.Compression;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SimulatorLauncher
{
    public enum LauncherState { None, CheckForLauncherUpdate, CheckingLicense, LicenseValid, LicenseInvalid, InstallingUpdate, ReadyToLaunch, Error }
    public partial class Form1 : Form
    {
        private const string secretKeyForPipe = "gch-Ha4kl9RnI/t36F{ibV18y5L&sQhm";
        private const string PipeName = "LauncherToSimulatorPipe";
        private const int BlockSize = 5; // Cada bloque de 5 caracteres para la licenseID.
        readonly HttpClient http;
        readonly CancellationTokenSource cts = new CancellationTokenSource();

        string remoteVersion;  // versión leída desde version.txt
        string localVersion;   // versión actual instalada
        List<Panel> panels;
        LauncherState currentState = LauncherState.None;

        bool DEBUG_TEST_LICENSE_ID = false;

        LicenseTextBox[] licenseTextBoxes;

        // Un setter de property no puede ser async.
        public LauncherState CurrentState
        {
            get => currentState;
            private set
            {
                // switch (currentState): aqui pueden ir los métodos Exit.

                // No se permite transicionar al mismo estado
                if (currentState == value)
                {
                    return;
                }

                currentState = value;

                switch (currentState)
                {
                    case LauncherState.None:
                        break;

                    case LauncherState.CheckForLauncherUpdate:
                        CheckForLauncherUpdate();
                        break;
                    case LauncherState.CheckingLicense:
                        LicenseValidation();
                        break;
                    case LauncherState.LicenseValid:
                        CheckForUpdate();
                        break;
                    case LauncherState.LicenseInvalid:
                        break;
                    case LauncherState.InstallingUpdate:
                        break;
                    case LauncherState.ReadyToLaunch:
                        break;
                    case LauncherState.Error:
                        break;
                    default:
                        break;
                }
            }
        }


        public Form1()
        {
            //LicenseValidator.TEST_CalculateSignature(); // TEST

            InitializeComponent();

            http = new HttpClient
            {
                Timeout = TimeSpan.FromMilliseconds(AppConfig.HttpTimeoutMs)
            };

            remoteVersion = string.Empty;
            localVersion = Properties.Settings.Default.LocalVersion;
            panels = new List<Panel>() { panelInsallation, panelNavigationButtons, panelProgressBar };

            licenseTextBoxes = new LicenseTextBox[] { textBoxCodePart1, textBoxCodePart2, textBoxCodePart3, textBoxCodePart4, textBoxCodePart5 };

            foreach (var tb in licenseTextBoxes)
            {
                tb.PasteIntercepted += LicenseTextBox_PasteIntercepted;
            }
        }        

        private void Form1_Load(object sender, EventArgs e)
        {
            Text = LauncherConfigurationManager.Current.WindowTitle;
            progressBarLabel.Text = string.Empty;
            errorLabel.Text = string.Empty;
            simulatorPathTextBox.Text = Properties.Settings.Default.InstallationPath;
            labelErrorLicense.Text = string.Empty;
            ComboBoxListProvider.LoadComboBox(comboBoxCategory, CategoryListProvider.GetCategories());
            ComboBoxListProvider.LoadComboBox(comboBoxCampus, CampusListProvider.GetCampuses());
            SetLauncherVersion();
        }

        void SetLauncherVersion()
        {
            string versionDesc = "Asistente instalación Simulador Ceduc " + AppConfig.FileVersion;
            labelVersionInstallationTab.Text = versionDesc;
            labelVersionLicenseTab.Text = versionDesc;
        }

        async void LicenseValidation()
        {
            if (!LauncherConfigurationManager.Current.EnableLicenseValidation)
            {
                CurrentState = LauncherState.LicenseValid;
                return;
            }

            try
            {
                string licenseID = LicenseServiceMock.GenerateLicenseID();
                DebugWriteLine($"Test: licenseID para probar: {licenseID}. Con formato: {LicenseServiceMock.FormatLicenseId(licenseID, 5)}");

                string licenseDataJson = Properties.Settings.Default.LicenseData;
                if (string.IsNullOrEmpty(licenseDataJson))
                {
                    // Se debe solicitar la licencia al server
                    tabControlLicenseAndInstallation.SelectedTab = LicenseTab;
                    SetFormTitles("Activación de licencia", "Ingrese el código de licencia y seleccione la sede y categoría correspondientes.");
                    return;
                }
                else
                {
                    // Se debe validar la data que viene en la licencia ya almacenada en el equipo
                    tabControlLicenseAndInstallation.SelectedTab = LicenseValidationTab;
                    SetFormTitles("Validando licencia", "Comprobando su licencia y el ID de este equipo.");

                    DebugWriteLine("Validando licencia almacenada...");
                    Refresh();

                    //Thread.Sleep(3000); // Test

                    var licenseData = System.Text.Json.JsonSerializer.Deserialize<LicenseData>(licenseDataJson) ?? new LicenseData();
                    var resultLicenseData = LicenseValidator.ValidateLicenseData(licenseData, validateMachineID: true);

                    if (!resultLicenseData.IsValid)
                    {
                        ShowUILicenseIsInvalid(resultLicenseData);
                        return;
                    }

                    DebugWriteLine("La licencia ya almacenada está OK");

                    // Validar si se puede usar offline
                    // En este caso, siempre hay que intentar conectarse con el server para actualizar la licencia.
                    // Si hay error de conexión con el server Y la licencia actual permite conexión offline, se acepta la licencia como válida.
                    // Si el server retorna una licencia, se debe hacer la misma validación que se hace cuando se ingresa una licencia nueva.
                    var licenseFullValidation = await ValidateLicenseIdAndMachineIdOnServerAndSaveAsync(licenseData.LicenseId, licenseData.MachineId, licenseData.Category, licenseData.CODSEDE, licenseData.AllowOffline);

                    if (!licenseFullValidation.IsValid)
                    {
                        ShowUILicenseIsInvalid(licenseFullValidation);
                        return;
                    }

                    DebugWriteLine("Se han pasado todas las validaciones de la licencia");
                    // Se han pasado todas las validaciones de la licencia
                    CurrentState = LauncherState.LicenseValid;
                }
            }
            catch (Exception ex)
            {
                SetFormTitles("Error de licencia", "Su licencia no es válida");
                ShowLicenseError(ex.Message);
            }

        }

        void ShowLicenseError(string error)
        {
            tabControlLicenseAndInstallation.SelectedTab = LicenseTab;
            labelErrorLicense.Text = error;
        }

        private void ShowUILicenseIsInvalid(LicenseDataValidationResult resultLicenseData)
        {
            tabControlLicenseAndInstallation.SelectedTab = LicenseTab;
            SetFormTitles("Error de licencia", "Su licencia no es válida");
            ManageErrorInValidateLicenseData(resultLicenseData);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // Antes de validar la licencia, se debe validar si hay una nueva versión del launcher.
            CurrentState = LauncherState.CheckForLauncherUpdate;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            Application.Exit();
        }

        private void examineButton_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Selecciona la carpeta de instalación";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    simulatorPathTextBox.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void installButton_Click(object sender, EventArgs e)
        {
            string path = simulatorPathTextBox.Text;
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                MessageBox.Show("Selecciona una ruta válida.");
                return;
            }

            installButton.Enabled = false;
            installationProgressBar.Value = 0;
            Properties.Settings.Default.InstallationPath = simulatorPathTextBox.Text;
            Properties.Settings.Default.Save();

            DebugWriteLine($"InstallationPath grabado: {Properties.Settings.Default.InstallationPath}");

            InstallNewVersion();
        }

        bool TryToEnableButtonLocalVersion()
        {
            try
            {
                string exePath = GetSimulatorExePath();
                if (!string.IsNullOrEmpty(exePath))
                {
                    buttonExecLocalVersion.Enabled = true;
                    return true;
                }
            }
            catch (Exception)
            {
                // no-op
            }
            return false;
        }

        void PrepareUIForReadFile(string title, string subtitle, string progressBarText)
        {
            tabControlLicenseAndInstallation.SelectedTab = InstallationTab;
            HideAllPanels();
            panelProgressBar.Visible = true;
            MarqueeProgressBar();
            SetFormTitles(title, subtitle);
            progressBarLabel.Text = progressBarText;
        }

        async void CheckForUpdate()
        {
            try
            {
                PrepareUIForReadFile(title: "Buscando actualizaciones",
                    subtitle: "Estamos comprobando si hay una nueva versión del simulador.",
                    progressBarText: "Conectando al servidor...");

                // Leer version.txt.
                // En caso de leer el archivo version.txt desde una ruta HTTP: string versionTxt = await http.GetStringAsync(AppConfig.VersionTxtUrl);
                // Pero ahora estamos usando una nuta compartida: el contiendo del archivo es el nombre del .zip con la ultima version.

                // Como la carpeta compartida puede tener builds de diferentes simuladores (camión, grúa STS),
                // hay un folder adicional dentro del cual están los builds y el archivo version.txt para cada proyecto.
                string versionPath = Path.Combine(AppConfig.BuildsSharedFolder, AppConfig.VersionFilename);
                string versionTxt = await ReadSharedFileAsync(versionPath);

                ResetProgressBar(0);
                string downloadUrl = versionTxt.Trim();

                if (string.IsNullOrWhiteSpace(downloadUrl)) // Yo no se lee con HTTP: !downloadUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    throw new InvalidOperationException("version.txt está vacío o es inválido.");
                else
                {
                    DebugWriteLine($"Contenido archivo version.txt: {downloadUrl}");
                }

                // El archivo a descargar debe estar en la misma carpeta que el archivo version.txt
                remoteVersion = Path.Combine(AppConfig.BuildsSharedFolder, downloadUrl);

                if (remoteVersion == localVersion)
                {
                    bool statusLaunch = TryLaunchCurrentBuild();

                    if (statusLaunch)
                    {
                        DebugWriteLine("CheckForUpdate.Launch: OK");
                        Application.Exit();
                    }
                    else
                    {
                        // Hubo un error al tratar de ejecutar la versión local. Se debe permitir volver a instalar la versión remota.
                        DebugWriteLine("CheckForUpdate.Launch: ERROR");
                        PrepareToInstall("Reinstalar versión",
                            "La instalación actual presenta un error. Puede reinstalar la última versión disponible. Seleccione la carpeta de instalación y presione \"Instalar\" para continuar con la instalación.");
                    }
                }
                else
                {
                    PrepareToInstall("Nueva versión disponible",
                        "Se ha detectado una nueva versión del simulador. Seleccione la carpeta de instalación y presione \"Instalar\" para continuar con la actualización.");
                    //Validamos si ya hay una versión local
                    TryToEnableButtonLocalVersion();
                }
            }
            catch (Exception ex)
            {
                //Validamos si ya hay una versión local
                panelNavigationButtons.Visible = true;
                installButton.Enabled = false;
                TryToEnableButtonLocalVersion();
                panelProgressBar.Visible = false;
                ManageException(ex);
            }
        }


        async void CheckForLauncherUpdate()
        {
            if (!LauncherConfigurationManager.Current.EnableCheckForLauncherUpdate)
            {
                CurrentState = LauncherState.CheckingLicense;
                return;
            }

            try
            {
                PrepareUIForReadFile(title: "Buscando actualizaciones del launcher",
                    subtitle: "Estamos comprobando si hay una nueva versión del launcher.",
                    progressBarText: "Conectando al servidor...");

                // Leer launcherVersion.json
                string launcherVersionPath = Path.Combine(AppConfig.LauncherVersionSharedFolder, AppConfig.LauncherVersionFilename);
                string launcherVersionJSON = await ReadSharedFileAsync(launcherVersionPath);
                var launcherVersion = System.Text.Json.JsonSerializer.Deserialize<LauncherVersionInfo>(launcherVersionJSON);

                string launcherRemoteVersion = launcherVersion?.version ?? string.Empty;
                string localVersion = AppConfig.FileVersion ?? string.Empty;

                DebugWriteLine($"Versión local: {localVersion}. Versión remota: {launcherRemoteVersion}");

                if (Version.TryParse(localVersion, out var local) &&
                    Version.TryParse(launcherRemoteVersion, out var remote) &&
                    remote > local)
                {
                    // Descargar la nueva versión del launcher.
                    string remoteFilename = launcherVersion?.filename ?? string.Empty;
                    string launcherRemotePath = Path.Combine(AppConfig.LauncherVersionSharedFolder, remoteFilename);

                    await DownloadNewVersion(remoteFileName: launcherRemotePath, destinationPath: AppConfig.TempZipPathLauncher,
                    title: "Descargando la última versión del launcher", subtitle: "Por favor, espere mientras se descarga la aplicación.");

                    // Después de descargar el .zip: ejecutar el updater.
                    if (RunUpdaterProcess())
                    {
                        // Terminar la ejecución del launcher:
                        DebugWriteLine("Launcher: fin de su ejecución.");
                        Application.Exit(); // No termina inmediatamente el proceso, por eso usamos un return también.
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                // Si hay problemas de conexión para validar una nueva versión del launcher, se permite seguir ejecutándose normalmente.
                DebugWriteLine($"Error tratando de actualizar el launcher: {ex.Message}");
            }

            // Después de tratar de actualizar el launcher, si no hay nueva versión, seguimos con la ejecución normal.
            CurrentState = LauncherState.CheckingLicense;
        }

        bool RunUpdaterProcess()
        {
            string launcherBasePath = AppDomain.CurrentDomain.BaseDirectory;
            launcherBasePath = launcherBasePath.TrimEnd(Path.DirectorySeparatorChar);
            string downloadedZipPath = AppConfig.TempZipPathLauncher;
            string updaterExe = AppConfig.UpdaterPath;

            //var dirInfo = new DirectoryInfo(launcherBasePath);
            //string parentDir = dirInfo?.Parent?.FullName ?? string.Empty;            

            var psi = new ProcessStartInfo
            {
                FileName = updaterExe,
                Arguments = $"\"{launcherBasePath}\" \"{downloadedZipPath}\"", // Argumentos: Folder del Launcher; Path del .zip
                UseShellExecute = false
            };

            var process = Process.Start(psi);

            if (process == null)
            {
                DebugWriteLine("Error: No se pudo iniciar el proceso Updater.exe.");
                return false;
            }

            DebugWriteLine($"Ejecución del Updater.exe: OK. Argumentos: {launcherBasePath} {downloadedZipPath}");

            return true;
        }

        async Task<string> ReadSharedFileAsync(string filename)
        {
            return await Task.Run(() => ReadSharedFile(filename));
        }

        string ReadSharedFile(string filename)
        {
            string sharedPath = AppConfig.SharedPath;
            string username = AppConfig.Username;
            string password = AppConfig.Password;
            string versionTxtPath = Path.Combine(sharedPath, filename);

            DebugWriteLine($"ReadSharedFile: versionTxtPath: {versionTxtPath}");

            string versionContent;

            using (NetworkShareAccesser.Access(sharedPath, username, password))
            {
                versionContent = File.ReadAllText(versionTxtPath).Trim();
            }

            string remoteFileName = versionContent;

            return remoteFileName;
        }

        void PrepareToInstall(string titleText, string subtitleText)
        {
            SetFormTitles(titleText, subtitleText);
            panelInsallation.Visible = true;
            panelNavigationButtons.Visible = true;
            panelProgressBar.Visible = false;
        }

        bool TryLaunchCurrentBuild()
        {
            try
            {
                // Ejecutar simulador: primero debemos buscar la ruta completa del archivo .exe
                SetFormTitles("Iniciando el simulador", "El simulador estará listo en un momento.");
                HideAllPanels();
                errorLabel.Text = string.Empty;

                string exePath = GetSimulatorExePath();

                DebugWriteLine($"LaunchCurrentBuild.exe Path: {exePath}");

                if (string.IsNullOrEmpty(exePath))
                {
                    return false;
                }

                DebugWriteLine($"Ruta de .exe: {exePath}");
                Refresh();
                return StartSimulatorProcess(exePath);
            }
            catch (Exception ex)
            {
                DebugWriteLine($"TryLaunchCurrentBuild.Error: {ex.Message}");
                return false;
            }
        }

        private bool StartSimulatorProcess(string exePath)
        {
            // 1. Lanzar el simulador Unity
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exePath,
                WorkingDirectory = AppConfig.SimulatorInstallPath,
                UseShellExecute = false // siempre será un .exe, queremos tener control sobre el process.
            };
            var process = Process.Start(psi);

            if (process == null)
            {
                DebugWriteLine("Error: No se pudo iniciar el proceso del simulador.");
                return false;
            }

            if (!LauncherConfigurationManager.Current.EnablePipeHandshake)
            {
                DebugWriteLine("La configuración del launcher no requiere comunicación con pipes.");
                return true;
            }

            float timeoutInSeconds = AppConfig.TimeoutSimulatorProcess;

            using (var server = new NamedPipeServerStream(PipeName, PipeDirection.Out, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
            {
                // 2. Esperar conexión del simulador
                IAsyncResult result = server.BeginWaitForConnection(null, null);

                if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(timeoutInSeconds)))
                {
                    process.Kill();
                    DebugWriteLine("Timeout: El simulador no se conectó al pipe.");
                    return false;
                }

                server.EndWaitForConnection(result); // Confirmar conexión
                DebugWriteLine("Conexión al pipe Confirmada.");

                try
                {
                    // 3. Generamos token con la fecha actual en formato yyyyMMdd
                    string token = DateTime.UtcNow.ToString("yyyyMMdd");
                    // 3.1 Codificamos el token con llave única
                    string hash = GenerateHashForToken(token, secretKeyForPipe);

                    // Ahora enviamos más datos, además del hash: la lista de módulos habilitados.
                    // No debemos enviar dos Write independientes: debe ir toda la data en un solo Write.
                    string licenseDataJson = Properties.Settings.Default.LicenseData;
                    var licenseData = System.Text.Json.JsonSerializer.Deserialize<LicenseData>(licenseDataJson) ?? new LicenseData();

                    PipePayload payload = new()
                    {
                        ProtocolVersion = AppConfig.ProtocolVersionPipePayload,
                        TokenHash = hash,
                        EnabledModules = licenseData.EnabledModules
                    };

                    // La data del payload la pasamos a un string en formato JSON
                    string jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
                    DebugWriteLine($"JSON PipePayload: {jsonPayload}");

                    // Y ADICIONALMENTE, el texto del json lo encriptamos usando Aes
                    string encryptedPayload = AesHelper.Encrypt(jsonPayload, AppConfig.CRYPTO_KEY);

                    // Ahora, finalmente, enviamos el texto encriptado al pipe
                    byte[] buffer = Encoding.UTF8.GetBytes(encryptedPayload);
                    server.Write(buffer, 0, buffer.Length);
                    server.Flush();

                    DebugWriteLine($"PipePayload enviado encriptado al simulador. Largo mensaje: {buffer.Length}");
                }
                catch (Exception ex)
                {
                    process.Kill();
                    DebugWriteLine($"Error al tratar de escribir en el pipe: {ex.Message}");
                    return false;
                }
                
            }

            return true;
        }

        static string GenerateHashForToken(string token, string secretKey)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(token));
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
        }

        public static void DebugWriteLine(string message)
        {
            Debug.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - {message}");
        }

        private static string GetSimulatorExePath()
        {
            if (string.IsNullOrEmpty(Properties.Settings.Default.InstallationPath))
            {
                return "";
            }

            // Buscamos el archivo .exe dentro de la carpeta descomprimida (incluyendo subcarpetas)
            string[] exeFiles = Directory.GetFiles(AppConfig.SimulatorInstallPath, "*.exe", SearchOption.AllDirectories);
            if (exeFiles == null || exeFiles.Length == 0)
            {
                return "";
            }
            string exePath = exeFiles[0]; // tomamos el primero encontrado
            return exePath;
        }

        async void InstallNewVersion()
        {
            try
            {
                panelProgressBar.Visible = true;
                panelInsallation.Visible = false;
                buttonExecLocalVersion.Enabled = false;
                await DownloadNewVersion(remoteFileName: remoteVersion, destinationPath: AppConfig.TempZipPath, 
                    title: "Descargando la última versión", subtitle: "Por favor, espere mientras se descarga el simulador.");
                await ExtractNewVersion();
                Properties.Settings.Default.LocalVersion = remoteVersion;
                Properties.Settings.Default.Save();
                TryLaunchCurrentBuild(); // TODO: en caso que la instalación actual tenga problemas habría que validar el retorno de esta función y solicitar la reinstalación, como se hace en el caso cuando remoteVersion == localVersion.
                Application.Exit();
            }
            catch (Exception ex)
            {
                ManageException(ex);
            }
            finally
            {
                installButton.Enabled = true;
                TryDeleteTempZip();
            }
        }

        private async Task DownloadNewVersion(string remoteFileName, string destinationPath, string title, string subtitle)
        {
            // Descargar el .zip con progreso
            SetFormTitles(title, subtitle);
            progressBarLabel.Text = "Descargando archivos...";

            // Si el archivo .zip esta en una ruta HTTP se usa esta función: DownloadFileWithProgressAsync()
            // Pero ahora estamos usando una carpeta compartida.
            await DownloadFileFromSharedFolderAsync(remoteFileName, destinationPath, cts.Token,
                progress => installationProgressBar.Value = progress);

            DebugWriteLine($"Ruta archivo descargado: {destinationPath}");
        }

        private async Task ExtractNewVersion()
        {
            // Extraer en carpeta de instalación (limpia extracción previa)
            SetFormTitles("Extrayendo archivos", "Descomprimiendo el paquete en la carpeta de instalación seleccionada.");
            progressBarLabel.Text = "Extrayendo el contenido, no cierre la aplicación...";
            DebugWriteLine($"Ruta de instalación: {AppConfig.SimulatorInstallPath}");
            EnsureCleanDirectory(AppConfig.SimulatorInstallPath);
            //La barra de progreso no mostrará un porcentaje real, pero se moverá mientras trabaja.
            MarqueeProgressBar();
            await Task.Run(() =>
            {
                ZipFile.ExtractToDirectory(AppConfig.TempZipPath, AppConfig.SimulatorInstallPath);
            });
            ResetProgressBar(100);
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

        private void ManageException(Exception ex)
        {
            SetFormTitles("Ha ocurrido un error", "Se produjo un problema durante la operación.");
            errorLabel.Text = "Error: " + ex.Message;
            //MessageBox.Show(this, ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        void EnsureCleanDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            Directory.CreateDirectory(path);
        }

        void TryDeleteTempZip()
        {
            try
            {
                if (File.Exists(AppConfig.TempZipPath))
                    File.Delete(AppConfig.TempZipPath);
            }
            catch
            {
                /* no-op */
            }
        }


        /// <summary>
        /// Descarga un archivo mostrando progreso (0..100) en el callback.
        /// </summary>
        private async Task DownloadFileWithProgressAsync(string url, string destinationPath, CancellationToken ct, Action<int> onProgress)
        {
            using (var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                response.EnsureSuccessStatusCode();

                var total = response.Content.Headers.ContentLength;
                using (var input = await response.Content.ReadAsStreamAsync())
                using (var output = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var buffer = new byte[81920];
                    long totalRead = 0;
                    int read;
                    int lastProgress = 0;

                    while ((read = await input.ReadAsync(buffer, 0, buffer.Length, ct)) > 0)
                    {
                        await output.WriteAsync(buffer, 0, read, ct);
                        totalRead += read;

                        if (total.HasValue && total.Value > 0)
                        {
                            int progress = (int)(totalRead * 100L / total.Value);
                            if (progress != lastProgress)
                            {
                                lastProgress = progress;
                                if (progress < 0) progress = 0; if (progress > 100) progress = 100;
                                onProgress?.Invoke(progress);
                            }
                        }
                    }

                    // Si no hay Content-Length, al terminar marcamos 100%
                    onProgress?.Invoke(100);
                }
            }
        }

        public async Task DownloadFileFromSharedFolderAsync(string remoteFileName, string destinationPath, CancellationToken ct, Action<int> onProgress)
        {
            string sharedPath = AppConfig.SharedPath;
            string username = AppConfig.Username;
            string password = AppConfig.Password;
            string remoteZipPath = Path.Combine(sharedPath, remoteFileName);
            
            using (NetworkShareAccesser.Access(sharedPath, username, password))
            {
                await CopyFileWithProgressAsync(
                    remoteZipPath,
                    destinationPath,
                    ct,
                    onProgress
                );
            }
        }

        public async Task CopyFileWithProgressAsync(string sourcePath, string destinationPath, CancellationToken ct, Action<int> onProgress)
        {
            const int bufferSize = 81920;

            using (var sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var destinationStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                long total = sourceStream.Length;
                long totalRead = 0;
                int lastProgress = 0;

                var buffer = new byte[bufferSize];
                int read;

                while ((read = await sourceStream.ReadAsync(buffer, 0, buffer.Length, ct)) > 0)
                {
                    await destinationStream.WriteAsync(buffer, 0, read, ct);
                    totalRead += read;

                    int progress = (int)(totalRead * 100L / total);
                    if (progress != lastProgress)
                    {
                        lastProgress = progress;
                        if (progress < 0) progress = 0;
                        if (progress > 100) progress = 100;

                        onProgress?.Invoke(progress);
                    }
                }

                onProgress?.Invoke(100);
            }
        }

        void HideAllPanels()
        {
            foreach (var panel in panels)
            {
                panel.Visible = false;
            }
        }

        private void buttonExecLocalVersion_Click(object sender, EventArgs e)
        {
            TryLaunchCurrentBuild(); // TODO: en caso que la instalación actual tenga problemas habría que validar el retorno de esta función y solicitar la reinstalación, como se hace en el caso cuando remoteVersion == localVersion.
            Application.Exit();
        }

        void SetFormTitles(string titleText, string subtitleText)
        {
            title.Text = titleText;
            subtitle.Text = subtitleText;
        }

        // Funcion no usada
        static string GetDirectDownloadUrlForGoogleDrive(string driveLink)
        {
            // Buscar el ID del archivo usando una expresión regular
            var match = Regex.Match(driveLink, @"/d/([^/]+)/view");

            if (!match.Success)
            {
                throw new ArgumentException($"Invalid Google Drive sharing URL: {driveLink}");
            }

            string fileId = match.Groups[1].Value;

            // Construir la URL directa
            return $"{AppConfig.GOOGLE_DRIVE_DIRECT_DOWNLOAD_PREFIX}{fileId}";
        }

        private void LicenseTextBox_TextChanged(object sender, EventArgs e)
        {
            if (sender == null)
                return;

            labelErrorLicense.Text = string.Empty;

            TextBox? current = sender as TextBox;
            if (current?.Text.Length == BlockSize)
            {
                this.SelectNextControl(current, true, true, true, true);
            }
        }

        private void LicenseTextBox_Enter(object sender, EventArgs e)
        {
            if (sender == null)
                return;

            TextBox? tb = sender as TextBox;
            if (!string.IsNullOrEmpty(tb?.Text))
            {
                tb.SelectAll(); // selecciona todo el texto automáticamente
            }
        }

        private async void buttonValidateLicense_Click(object sender, EventArgs e)
        {
            string campusCode = ComboBoxListProvider.GetSelectedCodeFromComboBox(comboBoxCampus);
            string categoryCode = ComboBoxListProvider.GetSelectedCodeFromComboBox(comboBoxCategory);
            DebugWriteLine($"campusCode: {campusCode}. categoryCode: {categoryCode}.");

            labelErrorLicense.Text = string.Empty;
            string licenseID = $"{textBoxCodePart1.Text}{textBoxCodePart2.Text}{textBoxCodePart3.Text}{textBoxCodePart4.Text}{textBoxCodePart5.Text}";
            //DebugWriteLine($"Licencia ingresada: {licenseID}");

            if (string.IsNullOrEmpty(licenseID) || licenseID.Length < (LicenseServiceMock.BaseIdLength + LicenseServiceMock.HashLength))
            {
                ShowLicenseError($"El código debe tener {LicenseServiceMock.BaseIdLength + LicenseServiceMock.HashLength} caracteres. Verifica tu ingreso.");
                return;
            }

            string baseID = licenseID.Substring(0, LicenseServiceMock.BaseIdLength);
            string hashSection = licenseID.Substring(LicenseServiceMock.BaseIdLength);
            string getHash = LicenseServiceMock.GetHashFromBase(baseID);

            if (!string.Equals(hashSection, getHash, StringComparison.OrdinalIgnoreCase))
            {
                if (DEBUG_TEST_LICENSE_ID && string.Equals(licenseID, "1111122222333334444499999"))
                {
                    DebugWriteLine($"DEBUG_TEST_LICENSE_ID: se usa licencia de prueba: {licenseID}");
                }
                else
                {
                    DebugWriteLine($"Licencia ingresada es inválida. Base: {baseID} HashSection: {hashSection} HashCalculado: {getHash}");
                    ShowLicenseError("Código de licencia inválido. Por favor, verifica e intenta nuevamente.");
                    return;
                }
            }

            DebugWriteLine("La licencia ingresada tiene código hash válido.");

            var machineIdResult = MachineIDGenerator.GenerateMachineID();

            if (!machineIdResult.Success)
            {
                ShowLicenseError($"No se pudo generar el Machine ID en este equipo. Esto impide validar la licencia. Contacte a soporte. Detalle: {machineIdResult.Error}");
                return;
            }

            DebugWriteLine($"MachineId: {machineIdResult.Id}");

            //var cpu = MachineIDGenerator.GetCPUSerial();
            //var bios = MachineIDGenerator.GetBIOSUUID();
            //var disk = MachineIDGenerator.GetDiskSerial();
            //var ram = MachineIDGenerator.GetRAMSerial();
            //DebugWriteLine($"cpu: [{cpu.Id}] bios: [{bios.Id}] disk: [{disk.Id}] ram: [{ram.Id}]");

            // Conectarse al servidor enviando el machineID y la licenseID para que se registre esa licencia a esta máquina.
            tabControlLicenseAndInstallation.SelectedTab = LicenseValidationTab; // Para mostrar el mensaje que se validará la licencia.
            Refresh();
            var fullLicenseValidation = await ValidateLicenseIdAndMachineIdOnServerAndSaveAsync(licenseID, machineIdResult.Id, categoryCode, campusCode);            
        }

        private async Task<LicenseDataValidationResult> ValidateLicenseIdAndMachineIdOnServerAndSaveAsync(string licenseID, string machineId, string categoryCode, string campusCode, bool allowOffline = false)
        {
            var result = await LicenseValidator.ValidateLicenseOnServerAsync(licenseID, machineId, categoryCode, campusCode);

            // En caso que la licenseID tenga problemas o no esté válida, el server retorna un error.
            if (!result.Success)
            {
                string errorLicense = string.Empty;
                if (result.ErrorType == LicenseErrorType.ConnectionError)
                {
                    if (allowOffline)
                    {
                        DebugWriteLine("Error de conexión con el servidor de licencias. Pero la licencia permite uso offline.");
                        return LicenseDataValidationResult.Ok();
                    }

                    errorLicense = $"No se pudo conectar con el servidor de licencias. Verifique su conexión a internet e intente nuevamente. Detalle: {result.Message}";
                }
                else if (result.ErrorType == LicenseErrorType.ServerError)
                {
                    errorLicense = $"La licencia ingresada no es válida o ha sido rechazada por el servidor. Contacte al administrador. Detalle: {result.Message}";
                }

                ShowLicenseError(errorLicense);
                return LicenseDataValidationResult.Error(errorLicense);                
            }


            // Si está OK, el server retorna todos los datos de la licencia: se guardan en la máquina local.
            var licenseData = result.License;
            // Solo test
            //DebugWriteLine($"LicenseId: {licenseData.LicenseId}");
            //DebugWriteLine($"MachineId: {licenseData.MachineId}");
            //DebugWriteLine($"Status: {licenseData.Status}");
            //DebugWriteLine($"CreatedAt: {licenseData.CreatedAt}");
            //DebugWriteLine($"ExpiresAt: {licenseData.ExpiresAt}");
            //DebugWriteLine($"AllowOffline: {licenseData.AllowOffline}");
            //DebugWriteLine($"Signature: {licenseData.Signature}");

            // Ahora igual hay que validar la firma que nos manda el server: Status, Fecha de expiración, validar la firma.
            var resultLicenseData = LicenseValidator.ValidateLicenseData(licenseData);

            if (!resultLicenseData.IsValid)
            {
                ManageErrorInValidateLicenseData(resultLicenseData);
                return LicenseDataValidationResult.Error(resultLicenseData.ErrorMessage);                
            }

            // En este punto, la licencia está OK: se guarda en la máquina para las sgtes ejecuciones del launcher.
            // y se pasa a la fase de CheckUpdates del build.
            string jsonLicenseData = System.Text.Json.JsonSerializer.Serialize(licenseData);
            //DebugWriteLine($"Licencia en formato JSON: {jsonLicenseData}");
            Properties.Settings.Default.LicenseData = jsonLicenseData;
            Properties.Settings.Default.Save();
            CurrentState = LauncherState.LicenseValid;
            return LicenseDataValidationResult.Ok();
        }

        private void ManageErrorInValidateLicenseData(LicenseDataValidationResult resultLicenseData)
        {
            string errorLicenseData = $"La licencia ya no se puede usar. Contacte al administrador. Detalle: {resultLicenseData.ErrorMessage}";
            ShowLicenseError(errorLicenseData);
        }

        private void LicenseTextBox_PasteIntercepted(object? sender, EventArgs e)
        {
            string clipboardText = Clipboard.GetText()?.Trim() ?? string.Empty;

            // Limpiar posibles guiones o espacios
            clipboardText = clipboardText.Replace("-", "").Replace(" ", "");

            var current = sender as LicenseTextBox;
            int startIndex = Array.IndexOf(licenseTextBoxes, current);

            for (int i = 0; i < licenseTextBoxes.Length - startIndex; i++)
            {
                int index = startIndex + i;

                int from = i * BlockSize;
                if (from < clipboardText.Length)
                {
                    int length = Math.Min(BlockSize, clipboardText.Length - from);
                    licenseTextBoxes[index].Text = clipboardText.Substring(from, length);
                }
                // Por ahora quitamos esta funcionalidad, porque el usuario podría ir pegando de atrás.
                //else
                //{
                //    licenseTextBoxes[index].Text = string.Empty; // Si no hay más caracteres, limpiar el textbox
                //}
            }
        }
    }

    public class LauncherVersionInfo
    {
        public string version { get; set; } = string.Empty; // Notar que System.Text.Json solo funciona con propiedades públicas, no con campos.
        public string filename { get; set; } = string.Empty;
    }
}
