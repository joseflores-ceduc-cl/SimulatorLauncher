using System.Text;
using System.Security.Cryptography;
using System.Diagnostics;
using MachineIDLib;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace SimulatorLauncher
{
    public enum LicenseErrorType
    {
        None,           // Sin error (caso de éxito)
        ServerError,    // Error devuelto por el servidor
        ConnectionError // No hubo comunicación con el servidor
    }    

    public static class LicenseValidator
    {
        private const string SecretKeyToSignLicense = "AZc=S97Ak#a4g5hJ_O1FoOuZeaTR1'jJ";
        private static readonly string BaseUrl = "https://academico.ceduc.cl/AcompanamientoAPISegura/api/Simulador";


        public static bool VerifySignature(LicenseData licenseData)
        {
            string calculatedSignature = CalculateSignature(licenseData);
            return string.Equals(calculatedSignature, licenseData.Signature, StringComparison.OrdinalIgnoreCase); // Comparar de forma segura
        }

        public static string CalculateSignature(LicenseData licenseData)
        {
            // Se agrega la lista de módulos a la firma de la licencia
            string modulesPart = string.Empty;
            if (licenseData.EnabledModules != null && licenseData.EnabledModules.Count > 0)
            {
                modulesPart = "|" + string.Join(",", licenseData.EnabledModules.OrderBy(m => m)); // Determinística: el orden no rompe la firma.
            }

            // 1. Concatenar los datos de la licencia:
            string data = $"{licenseData.LicenseId}|{licenseData.MachineId}|{licenseData.Status}|{licenseData.CreatedAt:o}|{licenseData.ExpiresAt?.ToString("o") ?? "null"}|{licenseData.AllowOffline}{modulesPart}";
            Form1.DebugWriteLine($"[CalculateSignature] Data: {data}");

            // 2. Calcular la firma
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKeyToSignLicense)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));

                StringBuilder sb = new StringBuilder();
                foreach (var b in hashBytes)
                    sb.Append(b.ToString("X2"));

                string calculatedSignature = sb.ToString();

                Form1.DebugWriteLine($"Firma esperada: {calculatedSignature}");
                
                return calculatedSignature;
            }

        }

        public static async Task<LicenseValidationResult> ValidateLicenseOnServerAsync(string licenseId, string machineId, string categoryCode, string campusCode)
        {
            bool testDebugCallLicenseServerAsync = false;
            try
            {                
                string machineName = Environment.MachineName;
                string ip = Dns.GetHostAddresses(Dns.GetHostName())
                    .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)?.ToString() ?? string.Empty;
                Form1.DebugWriteLine($"machineName: {machineName}. IP: {ip}");

                // Llamada al servidor de licencias (HTTP request)
                string jsonResponse = testDebugCallLicenseServerAsync ? 
                    await Test_CallLicenseServerAsync(licenseId, machineId, categoryCode, campusCode, machineName, ip) :
                    await CallLicenseServerAsync(licenseId, machineId, categoryCode, campusCode, machineName, ip);

                // Deserializar respuesta
                var response = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonResponse);

                if (response["status"].ToString() == "OK")
                {
                    // Mapear a LicenseData
                    var license = JsonSerializer.Deserialize<LicenseData>(response["license"].ToString());

                    return new LicenseValidationResult
                    {
                        Success = true,
                        License = license
                    };
                }
                else
                {
                    return new LicenseValidationResult
                    {
                        Success = false,
                        ErrorType = LicenseErrorType.ServerError,
                        Message = response["message"].ToString()
                    };
                }
            }
            catch (HttpRequestException ex)
            {
                Form1.DebugWriteLine($"Error de conexión: {ex.Message}");
                return new LicenseValidationResult
                {
                    Success = false,
                    ErrorType = LicenseErrorType.ConnectionError,
                    Message = $"Connection error: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                Form1.DebugWriteLine($"Error inesperado: {ex.Message}");
                return new LicenseValidationResult
                {
                    Success = false,
                    ErrorType = LicenseErrorType.ServerError,
                    Message = $"Unexpected error: {ex.Message}"
                };
            }
        }


        private static async Task<string> CallLicenseServerAsync(string licenseId, string machineId, string categoryCode, string campusCode, string machineName, string ip)
        {
            // Código producción: comunicación con la API del Servidor de Licencias.
            string endpoint = "/License/Activate";
            string url = BaseUrl + endpoint;
            // Crear el cuerpo del JSON
            var requestBody = new
            {
                LicenseId = licenseId,
                MachineId = machineId,
                Category = categoryCode,
                MachineIP = ip,
                MachineName = machineName,
                CODSEDE = campusCode,
            };

            // Convertir a JSON
            string jsonBody = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            Form1.DebugWriteLine($"jsonBody: {jsonBody}");

            // Token JWT
            const string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6IjEzMDY0NDM4IiwibmJmIjoxNzUxOTg3MjM2LCJleHAiOjE3NTE5ODkwMzYsImlhdCI6MTc1MTk4NzIzNiwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NDQzMTIiLCJhdWQiOiJodHRwczovL2xvY2FsaG9zdDo0NDMxMiJ9.7lnGm_Uc-EceqrvpJ6V2oKt7gf9NDQ-YDz0mfngFSF0";

            using (HttpClient client = new HttpClient())
            {
                // Limpiar y configurar encabezados
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                // Agregar el token JWT al encabezado de autorización
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                HttpResponseMessage response = await client.PostAsync(url, content); // Realizar POST                
                string responseContent = await response.Content.ReadAsStringAsync(); // Leer respuesta como texto

                Form1.DebugWriteLine($"Código HTTP: {(int)response.StatusCode} ({response.StatusCode})");
                Form1.DebugWriteLine($"Respuesta: {responseContent}");

                // Retorna el contenido JSON como string
                return responseContent;
            }
        }

        private static async Task<string> Test_CallLicenseServerAsync(string licenseId, string machineId, string categoryCode, string campusCode, string machineName, string ip)
        {
            // Código de Test
            await Task.Delay(3000); // Simula una espera asíncrona.

            string jsonResponse = string.Empty;
            int testID = 0; // 0: OK, 1: Error en licencia, 2: Error de conexión con el server.
            
            switch (testID)
            {
                case 0: // Prueba OK
                    jsonResponse = TEST_CallLicenseServerSuccess(licenseId, machineId);
                    //Form1.DebugWriteLine($"Ejemplo de json de respuesta del server: {jsonResponse}");
                    break;
                case 1: //  responede ERROR en la licencia
                    jsonResponse = TEST_CallLicenseServerError(licenseId, machineId);
                    break;
                case 2: // Error de conexión con el server
                    jsonResponse = TEST_CallLicenseServerHttpError(licenseId, machineId);
                    break;
                default:
                    break;
            }

            return jsonResponse;
        }

        public static LicenseDataValidationResult ValidateLicenseData(LicenseData license, bool validateMachineID = false)
        {
            if (license == null)
                return LicenseDataValidationResult.Error("No se proporcionaron datos de licencia.");

            // 1. Validar estado
            if (!string.Equals(license.Status, "active", StringComparison.OrdinalIgnoreCase))
                return LicenseDataValidationResult.Error("La licencia no está activa.");

            // 2. Validar expiración
            if (license.ExpiresAt.HasValue && DateTime.UtcNow > license.ExpiresAt.Value)
                return LicenseDataValidationResult.Error("La licencia ha expirado.");

            // 3. Validar firma
            if (!VerifySignature(license))
                return LicenseDataValidationResult.Error("La firma de la licencia no es válida.");

            // 4. Validar MachineID
            if (validateMachineID)
            {
                var machineIdResult = MachineIDGenerator.GenerateMachineID();
                if (!machineIdResult.Success)
                    return LicenseDataValidationResult.Error("No se pudo generar el Machine ID en este equipo.");

                if (!string.Equals(license.MachineId, machineIdResult.Id, StringComparison.OrdinalIgnoreCase))
                    return LicenseDataValidationResult.Error("El valor de Machine ID no es válido.");
            }


            return LicenseDataValidationResult.Ok();
        }

        public static string TEST_CallLicenseServerSuccess(string licenseId, string machineId)
        {            
            bool testAllowOffline = true;

            LicenseData license = new LicenseData()
            {
                LicenseId = licenseId,
                MachineId = machineId,
                Status = "active",
                CreatedAt = new DateTime(year: 2025, month: 9, day: 1, hour: 15, minute: 20, second: 0),
                ExpiresAt = new DateTime(year: 2026, month: 9, day: 2, hour: 15, minute: 20, second: 0), // Nota: Para licencia sin expiración: ""ExpiresAt"": null,            
                AllowOffline = testAllowOffline,
                EnabledModules = new List<string>() { "DumpTruck", "WheelLoader" }
            };

            var signature = CalculateSignature(license);
            license.Signature = signature;

            string enabledModulesJson = string.Join(", ", license.EnabledModules.Select(m => $"\"{m}\""));

            string jsonResponse = $@"
            {{
              ""status"": ""OK"",
              ""license"": {{
                ""LicenseId"": ""{licenseId}"",
                ""MachineId"": ""{machineId}"",
                ""Status"": ""{license.Status}"",
                ""CreatedAt"": ""{license.CreatedAt:o}"",
                ""ExpiresAt"": ""{license.ExpiresAt?.ToString("o") ?? "null"}"",
                ""AllowOffline"": {license.AllowOffline.ToString().ToLowerInvariant()},
                ""EnabledModules"": [{enabledModulesJson}],
                ""Signature"": ""{license.Signature}""
              }}
            }}";
            return jsonResponse;
        }

        public static string TEST_CallLicenseServerError(string licenseId, string machineId)
        {
            return $@"
            {{
              ""status"": ""ERROR"",
              ""message"": ""The license ID '{licenseId}' is invalid or does not exist.""
            }}";
        }

        //HttpRequestException
        public static string TEST_CallLicenseServerHttpError(string licenseId, string machineId)
        {
            throw new HttpRequestException("Prueba de error de conexión con el servidor.");
        }



        public static string TEST_CalculateSignature()
        {
            // 1. Concatenar los datos de la licencia:
            string data = "QDL9MSB7ZWR8UC557F1C98BAA|91BC0539C4CEAC75B90FF922B44CDB63D12CA0AD74683AA20986B0CB9952DA40|active|2025-10-09T14:43:12|2026-12-31T00:00:00|True";
            Form1.DebugWriteLine($"[TEST][CalculateSignature] Data: {data}");

            // 2. Calcular la firma
            string SecretKeyToSignLicense = "AZc=S97Ak#a4g5hJ_O1FoOuZeaTR1'jJ";
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKeyToSignLicense)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));

                StringBuilder sb = new StringBuilder();
                foreach (var b in hashBytes)
                    sb.Append(b.ToString("X2"));

                string calculatedSignature = sb.ToString();

                Form1.DebugWriteLine($"[TEST][CalculateSignature] Firma esperada: {calculatedSignature}");

                return calculatedSignature;
            }

        }

    }

    public class LicenseValidationResult
    {
        public bool Success { get; set; }
        public LicenseErrorType ErrorType { get; set; }
        public string Message { get; set; } = string.Empty; // Ej: "The license ID is invalid."
        public LicenseData License { get; set; } = new LicenseData();        
    }

    public class LicenseData
    {
        public string LicenseId { get; set; } = string.Empty;
        public string MachineId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool AllowOffline { get; set; }
        public List<string> EnabledModules { get; set; } = new();
        public string Signature { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string CODSEDE { get; set; } = string.Empty;
    }

    public class PipePayload
    {
        public string ProtocolVersion { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;
        public List<string> EnabledModules { get; set; } = new();
    }


    public class LicenseDataValidationResult
    {
        public bool IsValid { get; }
        public string ErrorMessage { get; }

        private LicenseDataValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        public static LicenseDataValidationResult Ok() => new LicenseDataValidationResult(true, string.Empty);
        public static LicenseDataValidationResult Error(string message) => new LicenseDataValidationResult(false, message);
    }

}
