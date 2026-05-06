using PSoft_API.Configuration;
using PSoft_API.GeneralFunction;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;

namespace PSoft_API.LoginModule
{
    public class GetUserDetail
    {
       public UserDetails GetUser(string username)
        {
            string query = "SELECT * FROM View_UserManagement_Users WHERE USERNAME=@username";
            var dt = GenFunc.GenTableLoadFunction(query, new SqlParameter("@username", username));

            if (dt.Rows.Count == 0) 
            return null;
            var row = dt.Rows[0];

            return new UserDetails
            {
            UserName = row["USERNAME"]?.ToString(),
            UserGroup = row["USERGROUP"]?.ToString(),
            Password = row["PASSWORD"]?.ToString(),
            IncorrectAttempts = row["INCORRECT ATTEMPTS"] == DBNull.Value ? 0 : Convert.ToInt32(row["INCORRECT ATTEMPTS"]),
            Status = row["STATUS"]?.ToString(),
            PasswordChangeRequire = row["PASS CHANGE MANDATORY"]?.ToString(),
            LastPasswordChangeDate = row["LAST PASSWORD CHANGE DATE"] == DBNull.Value? DateTime.MinValue: Convert.ToDateTime(row["LAST PASSWORD CHANGE DATE"]),

            };
        }

        public void UpdateLoginSuccess(string username)
        {
            GenFunc.GenTableLoadFunction(
                "UPDATE [UserManagement.Users] SET [LAST LOGIN DATE]=GETDATE(), [INCORRECT ATTEMPTS]=0 WHERE USERNAME=@u",
                new SqlParameter("@u", username)
            );
        }

        public void UpdateIncorrectAttempts(string username, int attempts, bool block)
        {
            string query = block
                ? "UPDATE [UserManagement.Users] SET STATUS='BLOCK', [INCORRECT ATTEMPTS]=@a WHERE USERNAME=@u"
                : "UPDATE [UserManagement.Users] SET [INCORRECT ATTEMPTS]=@a WHERE USERNAME=@u";

            GenFunc.GenTableLoadFunction(query,
                new SqlParameter("@a", attempts),
                new SqlParameter("@u", username));
        }

        public void LoadUserManagamentSetting()
        {
            string query = @"SELECT TOP 1 * FROM [UserManagement.Setting]";

            DataTable dt = GenFunc.GenTableLoadFunction(query);

            if (dt.Rows.Count == 0)
                return;
            DataRow row = dt.Rows[0];

            // Password Expiry
            UMSettingRead.PasswordExpiryDays = row["PASSWORD EXPIRY"] == DBNull.Value? 0: Convert.ToInt32(row["PASSWORD EXPIRY"]);
            UMSettingRead.PasswordExpiryDay_En = row["PASSWORD EXPIRY EN"] != DBNull.Value && Convert.ToBoolean(row["PASSWORD EXPIRY EN"]);
            UMSettingRead.SetNotifyPasswordExpiryDays =row["NOTIFY BEFORE EXPIRY"] == DBNull.Value? 0: Convert.ToInt32(row["NOTIFY BEFORE EXPIRY"]);
            UMSettingRead.NotifyPasswordExpiryDay_En =row["NOTIFY BEFORE EXPIRY EN"] != DBNull.Value&& Convert.ToBoolean(row["NOTIFY BEFORE EXPIRY EN"]);
            UMSettingRead.SetIncorrectAttemptNo =row["BLOCK USER AFTER INCORRECT ATTEMPT"] == DBNull.Value? 0: Convert.ToInt32(row["BLOCK USER AFTER INCORRECT ATTEMPT"]);
            UMSettingRead.SetIncorrectAttemptNo_En =row["BLOCK USER AFTER INCORRECT ATTEMPT EN"] != DBNull.Value&& Convert.ToBoolean(row["BLOCK USER AFTER INCORRECT ATTEMPT EN"]);
            UMSettingRead.MinLength_Password =row["PASSWORD SETTING LENGTH"] == DBNull.Value? 0: Convert.ToInt32(row["PASSWORD SETTING LENGTH"]);
        }

        //public void LoadSettings()
        //{
        //    string query = "SELECT * FROM [View_UserManagement_Users]";
        //    DataTable dt = GenFunc.GenTableLoadFunction(query);
        //    if (dt.Rows.Count == 0)
        //        return;
        //    DataRow row = dt.Rows[0];

        //    LoginAuthroize.PasswordChangeRequired = Convert.ToBoolean(row["PASS CHANGE MANDATORY"]);
        //}

    }
}