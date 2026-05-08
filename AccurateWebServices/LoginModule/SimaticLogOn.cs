using PCS7LOGONSRVLib;
using System;
using System.Diagnostics;

namespace PSoft_API.Services
{
    public class SimaticLogonService
    {
        private readonly SLSLogon3 logon;
        private int registerHandle;

        public SimaticLogonService()
        {
            logon = new SLSLogon3();

            int processId = Process.GetCurrentProcess().Id;

            logon.Register(
                processId,
                "PSoft_API",
                out registerHandle,
                null
            );
        }

        public bool AuthenticateUser(
            out string domain,
            out string username,
            out string fullName)
        {
            domain = "";
            username = "";
            fullName = "";

            try
            {
                string userSID;
                string userComment;
                string workstation;

                object groupSIDs;
                object groupNames;
                object state;

                logon.AuthenticateUser(
                    registerHandle,
                    0,
                    0,
                    0,
                    0,
                    0,
                    50000,
                    out domain,
                    out username,
                    out fullName,
                    out userSID,
                    out userComment,
                    out groupSIDs,
                    out groupNames,
                    out workstation,
                    out state,
                    null,
                    null
                );

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}