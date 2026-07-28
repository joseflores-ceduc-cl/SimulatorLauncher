using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace SimulatorLauncher
{
    public class NetworkShareAccesser : IDisposable
    {
        private string _networkPath;

        private NetworkShareAccesser(string networkPath)
        {
            _networkPath = networkPath;
        }

        public static NetworkShareAccesser Access(string networkPath, string username, string password)
        {
            var netResource = new NetResource
            {
                Type = 1, // RESOURCETYPE_DISK
                RemoteName = networkPath
            };

            int result = WNetAddConnection2(netResource, password, username, 0);

            if (result != 0)
                throw new InvalidOperationException($"Error al conectar con el recurso compartido donde se almacenan las versiones del simulador.");
                //throw new Win32Exception(result, $"Error conectando al recurso compartido: {networkPath}"); //InvalidOperationException //Win32Exception

            return new NetworkShareAccesser(networkPath);
        }

        public void Dispose()
        {
            WNetCancelConnection2(_networkPath, 0, true);
        }

        // ----------- NATIVE DEFINITIONS -----------
        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(
            NetResource netResource,
            string password,
            string username,
            int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(
            string name,
            int flags,
            bool force);

        [StructLayout(LayoutKind.Sequential)]
        private class NetResource
        {
            public int Scope = 0;
            public int Type;          // usamos solo este → 1 = DISK
            public int DisplayType = 0;
            public int Usage = 0;
            public string LocalName = null;
            public string RemoteName;
            public string Comment = null;
            public string Provider = null;
        }
    }
}
