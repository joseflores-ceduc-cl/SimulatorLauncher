using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace SimulatorLauncher
{
    public static class LicenseServiceMock
    {
        private static readonly string secretKeyToGenerateLicenseID = "5HGR0;Q6LTM+KXI7P¿7FE28(744EF!@#";
        public static readonly int BaseIdLength = 15;
        public static readonly int HashLength = 10;

        public static string GenerateLicenseID()
        {
            // 1. Parte base (string random)
            Guid guid = Guid.NewGuid();
            string baseId = GenerateLicenseKeySegment(guid.ToString());

            // 2. Generar hash HMAC-SHA256 usando la clave del servidor
            string hash = GetHashFromBase(baseId);
            
            // 3. Concatenar
            return $"{baseId}{hash}";
        }

        static string GenerateHash(string input)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKeyToGenerateLicenseID)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
        }

        public static string GetHashFromBase(string baseId)
        {
            string hash = GenerateHash(baseId);
            string hashSegment = hash.Substring(0, HashLength).ToUpper();
            return hashSegment;
        }

        static string GenerateLicenseKeySegment(string value)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(value));
                char[] result = new char[BaseIdLength];

                for (int i = 0; i < result.Length; i++)
                {
                    // Usamos el valor del hash para seleccionar un carácter alfanumérico
                    result[i] = chars[hashBytes[i] % chars.Length];
                }

                return new string(result);
            }
        }

        public static string FormatLicenseId(string licenseId, int blockLength)
        {
            if (string.IsNullOrEmpty(licenseId))
                return string.Empty;

            var segments = new List<string>();

            for (int i = 0; i < licenseId.Length; i += blockLength)
            {
                int length = Math.Min(blockLength, licenseId.Length - i);
                segments.Add(licenseId.Substring(i, length));
            }

            return string.Join("-", segments);
        }
    }
}
