using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace MachineIDLib
{
    public static class MachineIDGenerator
    {
        public const string UNKNOWN_CPU = "UNKNOWN_CPU";
        public const string UNKNOWN_BIOS = "UNKNOWN_BIOS";
        public const string UNKNOWN_DISK = "UNKNOWN_DISK";

        public static string GenerateMachineIDSimple()
        {            
            string cpu = GetCPUSerialSimple();
            string bios = GetBIOSUUIDSimple();
            string disk = GetDiskSerialSimple();

            Debug.WriteLine($"CPU: {cpu}");
            Debug.WriteLine($"BIOS: {bios}");
            Debug.WriteLine($"DISK: {disk}");

            string combined = cpu + bios + disk;
            return HashSHA256(combined);
        }

        public static HardwareIdResult GenerateMachineID()
        {
            var cpu = GetCPUSerial();
            if (!cpu.Success)
                return HardwareIdResult.Fail("CPU Error: " + cpu.Error);

            var bios = GetBIOSUUID();
            if (!bios.Success)
                return HardwareIdResult.Fail("BIOS Error: " + bios.Error);

            var disk = GetDiskSerial();
            if (!disk.Success)
                return HardwareIdResult.Fail("Disk Error: " + disk.Error);

            var ram = GetRAMSerial();
            if (!ram.Success)
                return HardwareIdResult.Fail("RAM Error: " + ram.Error);

            try
            {
                string combined = cpu.Id + bios.Id + disk.Id + ram.Id;
                string hash = HashSHA256(combined);
                return HardwareIdResult.Ok(hash);
            }
            catch (Exception ex)
            {
                return HardwareIdResult.Fail("Error al generar MachineID: " + ex.Message);
            }
        }

        public static string GetCPUSerialSimple()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["ProcessorId"]?.ToString() ?? UNKNOWN_CPU;
                    }
                }
            }
            catch 
            {
                return UNKNOWN_CPU;
            }

            return UNKNOWN_CPU;
        }

        public static HardwareIdResult GetCPUSerial()
        {
            try
            {
                // Principal: ProcessorId
                using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var id = obj["ProcessorId"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(id))
                            return HardwareIdResult.Ok(id);
                    }
                }
            }
            catch 
            {
                // continuar a fallback
            }

            try
            {
                // Fallback 1: CPU Name
                using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var name = obj["Name"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(name))
                            return HardwareIdResult.Ok("CPU_NAME_" + name);
                    }
                }
            }
            catch { }

            try
            {
                // Fallback 2: PseudoID
                string fallbackId = $"CPUCOUNT_{Environment.ProcessorCount}_MACHINE_{Environment.MachineName}";
                return HardwareIdResult.Ok(fallbackId);
            }
            catch (Exception ex)
            {
                return HardwareIdResult.Fail("Error en GetCPUSerial: " + ex.Message);
            }
        }

        public static string GetBIOSUUIDSimple()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["UUID"]?.ToString() ?? UNKNOWN_BIOS;
                    }
                }
            }
            catch 
            {
                return UNKNOWN_BIOS;
            }

            return UNKNOWN_BIOS;
        }

        public static HardwareIdResult GetBIOSUUID()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BIOS"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var id = obj["SerialNumber"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(id))
                            return HardwareIdResult.Ok(id);
                    }
                }
            }
            catch { }

            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SMBIOSBIOSVersion FROM Win32_BIOS"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var id = obj["SMBIOSBIOSVersion"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(id))
                            return HardwareIdResult.Ok("BIOS_VER_" + id);
                    }
                }
            }
            catch (Exception ex)
            {
                return HardwareIdResult.Fail("Error en GetBIOSUUID: " + ex.Message);
            }

            return HardwareIdResult.Fail("No se pudo obtener ningún BIOS ID.");
        }

        public static string GetDiskSerialSimple()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return obj["SerialNumber"]?.ToString() ?? UNKNOWN_DISK;
                    }
                }
            }
            catch 
            {
                return UNKNOWN_DISK;
            }

            return UNKNOWN_DISK;
        }
        public static HardwareIdResult GetDiskSerial()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE Index = 0"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var id = obj["SerialNumber"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(id))
                            return HardwareIdResult.Ok(id);
                    }
                }
            }
            catch { }

            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT DeviceID FROM Win32_DiskDrive WHERE Index = 0"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        var id = obj["DeviceID"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(id))
                            return HardwareIdResult.Ok("DISK_DEV_" + id);
                    }
                }
            }
            catch (Exception ex)
            {
                return HardwareIdResult.Fail("Error en GetDiskSerial: " + ex.Message);
            }

            return HardwareIdResult.Fail("No se pudo obtener ningún Disk ID.");
        }

        public static HardwareIdResult GetRAMSerial()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT SerialNumber, PartNumber, Tag, Capacity FROM Win32_PhysicalMemory"))
                {
                    var ramIds = new List<string>();

                    foreach (var obj in searcher.Get())
                    {
                        string serial = obj["SerialNumber"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(serial))
                        {
                            ramIds.Add(serial);
                        }
                        else
                        {
                            // fallback si SerialNumber no existe
                            string partNumber = obj["PartNumber"]?.ToString()?.Trim();
                            string tag = obj["Tag"]?.ToString()?.Trim();
                            string capacity = obj["Capacity"]?.ToString()?.Trim();

                            ramIds.Add($"{partNumber}-{tag}-{capacity}");
                        }
                    }

                    if (ramIds.Count > 0)
                    {
                        // Combinar todos los módulos
                        string combined = string.Join("|", ramIds);
                        return HardwareIdResult.Ok(combined);
                    }
                }
            }
            catch (Exception ex)
            {
                return HardwareIdResult.Fail($"Error obteniendo Serial de RAM: {ex.Message}");
            }

            return HardwareIdResult.Fail("No se pudo obtener información de RAM.");
        }

        private static string HashSHA256(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("X2")); // hexadecimal
                return sb.ToString();
            }
        }

    }

    public class HardwareIdResult
    {
        public bool Success { get; }
        public string Id { get; }
        public string Error { get; }

        private HardwareIdResult(bool success, string id, string error)
        {
            Success = success;
            Id = id;
            Error = error;
        }

        public static HardwareIdResult Ok(string id) => new HardwareIdResult(true, id, string.Empty);
        public static HardwareIdResult Fail(string error) => new HardwareIdResult(false, string.Empty, error);
    }

}
