using System;
using System.Collections.Generic;
using System.Net;

namespace NetScanner
{
    public static class SubnetCalculator
    {
        public static List<string> GetUsableIPAddresses(string ipAddress, string subnetMask)
        {
            // Trim ile baştaki/sondaki boşlukları temizle!
            uint ip = IpToUInt(ipAddress.Trim());
            uint mask = IpToUInt(subnetMask.Trim());

            uint networkAddress = ip & mask;
            uint broadcastAddress = networkAddress | ~mask;

            var ipList = new List<string>();

            // Network ve broadcast hariç
            for (uint i = networkAddress + 1; i < broadcastAddress; i++)
            {
                ipList.Add(UIntToIp(i));
            }

            return ipList;
        }

        private static uint IpToUInt(string ipAddress)
        {
            var bytes = IPAddress.Parse(ipAddress.Trim()).GetAddressBytes();
            Array.Reverse(bytes); // Little-endian conversion
            return BitConverter.ToUInt32(bytes, 0);
        }

        private static string UIntToIp(uint ip)
        {
            var bytes = BitConverter.GetBytes(ip);
            Array.Reverse(bytes); // Big-endian for correct IP format
            return new IPAddress(bytes).ToString();
        }
    }
}
