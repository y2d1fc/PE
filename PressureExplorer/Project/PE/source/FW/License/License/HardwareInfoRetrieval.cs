using System;
using System.Collections.Generic;
using System.Text;
using System.Management;
using System.Net.NetworkInformation;
using System.Security.Cryptography;

namespace RWeb6.FW.License
{
    class HardwareInfoRetrieval
    {
        private const string DEFAULT_DRIVE = "C";

        private static string GetCPUId()
        {
            /// <summary>
            /// Return processorId from first CPU in machine
            /// </summary>
            /// <returns>[string] ProcessorId</returns>
            //create an instance of the Managemnet class with the
            //Win32_Processor class

            // Use "Win32_Processor" Constant for access processor.
            // Tested and works also on vista 64bit
            ManagementClass mgmt = new ManagementClass ("Win32_Processor");
            //create a ManagementObjectCollection to loop through
            ManagementObjectCollection objCol = mgmt.GetInstances();
            //start our loop for all processors found
            foreach (ManagementObject obj in objCol)
            {
                // only return cpuInfo from first CPU
                return obj.Properties["ProcessorId"].Value.ToString();
            }
            return "";
        }
        private static string GetHDDSerialNumber()
        {
            return GetHDDSerialNumber(DEFAULT_DRIVE);
        }
        private static string GetHDDSerialNumber(string drive)
        {
            //create our ManagementObject, passing it the drive letter to the
            //DeviceID using WQL
            ManagementObject disk = new ManagementObject("Win32_LogicalDisk.DeviceID=\"" + drive + ":\"");
            try
            {
                if (disk == null)
                {
                    return "";
                }
                disk.Get();
                //return the serial number
                return disk["VolumeSerialNumber"].ToString();
            }
            catch(ManagementException)
            {
                // returns empty string if no drive
                return "";    
            }
        }

        private static string GetMACAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface adapter in nics)
            {
                // filtering "Ethernet" and "Loopback" NetworkInterfaceType 
                if (adapter.NetworkInterfaceType.ToString().Equals("Ethernet"))
                {
                    return adapter.GetPhysicalAddress().ToString();
                }
            }
            return "";
        }
        private static string GenerateMD5(string str)
        {
            /// <summary>
            /// method to generate a MD5 hash of a string
            /// </summary>
            /// <param name="strToHash">string to hash</param>
            /// <returns>hashed string</returns>
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
            byte[] byteArray = Encoding.ASCII.GetBytes(str);
            byteArray = md5.ComputeHash(byteArray);
            StringBuilder hashedValue = new StringBuilder();
            foreach (byte b in byteArray)
            {
                hashedValue.Append(b.ToString("x2"));
            }

            return hashedValue.ToString();
        }

        public static string GetSiteKey()
        {
            // Use only CPU Id and HDD Serial number 
            // due to inconsistensy order of MAC address if multiple ethernet installed.
            string machineInfo = GetCPUId() + GetHDDSerialNumber();
            string siteKey = GenerateMD5(machineInfo);
            return siteKey.Substring(0, 3) + siteKey.Substring(siteKey.Length - 3, 3);
        }
    }
}
