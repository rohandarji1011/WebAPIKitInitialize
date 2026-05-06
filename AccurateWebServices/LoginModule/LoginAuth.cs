using System;

namespace PSoft_API.LoginModule
{
    [Serializable]
    public class UMSettingRead
    {
        public static int PasswordExpiryDays { get; set; }
        public static bool PasswordExpiryDay_En { get; set; }
        public static int SetNotifyPasswordExpiryDays { get; set; }
        public static bool NotifyPasswordExpiryDay_En { get; set; }
        public static int SetIncorrectAttemptNo { get; set; }
        public static bool SetIncorrectAttemptNo_En { get; set; }
        public static int MinLength_Password { get; set; }
    }
}