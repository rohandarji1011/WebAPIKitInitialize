using System;

namespace PSoft_API.LoginModule
{
    [Serializable]
    public class UserDetails
    {
        public string UserName { get; set; }
        public string UserGroup { get; set; }
        public string Password { get; set; }
        public int IncorrectAttempts { get; set; }
        public string Status { get; set; }
        public string PasswordChangeRequire { get; set; }
        public DateTime LastPasswordChangeDate { get; set; }
    }
}