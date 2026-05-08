using PayPal;
using PSoft_API.Response;
using System;
using System.Data;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace PSoft_API.TimeSynchronisation
{
    public class TimeSync
    {
        ApiResponse ApiResponse = new ApiResponse();
        public string SyncTime(string UG, string UN)
        {
            try
            {
                //===============================
                // NTP SERVER
                //===============================

                string ntpServerIP = "time.google.com";
                bool ntpEnable = true;
                if (!ntpEnable)
                {
                    return "AUTO TIME SYNC DISABLED";
                }

                //===============================
                // OLD TIME
                //===============================

                DateTime oldtime = DateTime.Now;
                bool socket_error = false;
                IPAddress[] addresses = null;

                //===============================
                // CREATE NTP PACKET
                //===============================

                var ntpData = new byte[48];
                ntpData[0] = 0x1B;

                //===============================
                // GET SERVER IP
                //===============================

                try
                {
                    addresses = Dns.GetHostEntry(ntpServerIP).AddressList;
                }
                catch (Exception ex)
                {
                    return "DNS ERROR : " + ex.Message;
                }

                //===============================
                // TRY ALL IPS
                //===============================

                for (int i = 0; i < addresses.Length; i++)
                {
                    try
                    {
                        using (Socket socket = new Socket(
                            AddressFamily.InterNetwork,
                            SocketType.Dgram,
                            ProtocolType.Udp))
                        {
                            socket.ReceiveTimeout = 5000;

                            var ipEndPoint =
                                new IPEndPoint(addresses[i], 123);

                            socket.Connect(ipEndPoint);
                            socket.Send(ntpData);
                            socket.Receive(ntpData);
                            socket_error = false;
                            break;
                        }
                    }
                    catch
                    {
                        socket_error = true;
                    }
                }

                //===============================
                // SOCKET ERROR
                //===============================

                if (socket_error)
                {
                    return "NO RESPONSE FROM NTP SERVER";
                }

                //===============================
                // CONVERT NTP TIME
                //===============================

                ulong intPart = BitConverter.ToUInt32(ntpData, 40);
                ulong fractPart = BitConverter.ToUInt32(ntpData, 44);
                intPart = SwapEndianness(intPart);
                fractPart = SwapEndianness(fractPart);
                var milliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);

                var networkDateTime = (new DateTime(1900, 1, 1)).AddMilliseconds((long)milliseconds);

                //===============================
                // CONVERT UTC TO LOCAL
                //===============================

                networkDateTime = networkDateTime.ToLocalTime();

                //===============================
                // SET WINDOWS TIME
                //===============================

                SYSTEMTIME st = new SYSTEMTIME();   
                st.wYear    = (ushort)networkDateTime.Year;
                st.wMonth   = (ushort)networkDateTime.Month;
                st.wDay     = (ushort)networkDateTime.Day;
                st.wHour    = (ushort)networkDateTime.Hour;
                st.wMinute  = (ushort)networkDateTime.Minute;
                st.wSecond  = (ushort)networkDateTime.Second;
                st.wMilliseconds =(ushort)networkDateTime.Millisecond;

                bool result = SetLocalTime(ref st);

                //===============================
                // SUCCESS
                //===============================

                if (result)
                {
                    return "TIME SYNC SUCCESSFUL \nOLD TIME : "
                           + oldtime.ToString()
                           + "\nNEW TIME : "
                           + DateTime.Now.ToString();
                }
                else
                {
                    return "FAILED TO SET SYSTEM TIME";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //=========================================
        // SWAP ENDIANNESS
        //=========================================

        public static uint SwapEndianness(ulong x)
        {
            return (uint)(((x & 0x000000ff) << 24) +
                          ((x & 0x0000ff00) << 8) +
                          ((x & 0x00ff0000) >> 8) +
                          ((x & 0xff000000) >> 24));
        }

        //=========================================
        // SYSTEM TIME STRUCTURE
        //=========================================

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public ushort wYear;

            public ushort wMonth;

            public ushort wDayOfWeek;

            public ushort wDay;

            public ushort wHour;

            public ushort wMinute;

            public ushort wSecond;

            public ushort wMilliseconds;
        }

        //=========================================
        // WINDOWS API
        //=========================================

        [DllImport("kernel32.dll", SetLastError = true)]

        public static extern bool SetLocalTime(
            ref SYSTEMTIME st);
    }
}