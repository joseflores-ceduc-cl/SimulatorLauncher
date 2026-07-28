using System.Diagnostics;

namespace SimulatorLauncher
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            //TODO: validar el uso de este try/catch:
            // Asegurar TLS modernos en equipos antiguos
            //try
            //{
            //    System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12 | 
            //        System.Net.SecurityProtocolType.Tls11;
            //}
            //catch { }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ShortcutCreator.CreateDesktopShortcut(forceRecreate: true);

            Application.Run(new Form1());

            

            // Test cifrado/descifrado de datos
            /*
            string key = AppConfig.CRYPTO_KEY;
            string data = "test";
            string encrypted = AesHelper.Encrypt(data, key);
            string decrypted = AesHelper.Decrypt(encrypted, key);

            Debug.WriteLine($"Dato cifrado: {encrypted} Largo: {encrypted.Length}");
            Debug.WriteLine($"Dato descifrado: {decrypted}");
            */
        }
    }
}