using PSoft_API.Configuration;
using PSoft_API.Response;
using PSoft_API.Services;
using System.Collections.Generic;
using System.Reflection;


namespace PSoft_API.LoginModule
{
    public class AuthService
    {
        private readonly  GetUserDetail repo =  new GetUserDetail();
        private const int MaxAttempts = 3;


        public ApiResponse Login(string username, string password)
        {
            // STEP 1 : Load Runtime Settings Locally
            bool passwordExpiryEnabled           = UMSettingRead.PasswordExpiryDay_En;
            int  passwordExpiryDays              = UMSettingRead.PasswordExpiryDays;
            bool notifyPasswordExpiryEnabled     = UMSettingRead.NotifyPasswordExpiryDay_En;
            int  notifyPasswordExpiryDays        = UMSettingRead.SetNotifyPasswordExpiryDays;
            int  maxAttempts                     = UMSettingRead.SetIncorrectAttemptNo;

            // STEP 2 : Get User
            var user = repo.GetUser(username);

            if (user == null)
                return Fail("INVALID USER");

            // STEP 3 : User Block Check
            if (user.Status == "BLOCK")
                return Fail("USER BLOCKED. CONTACT ADMIN.");

            // STEP 4 : Password Validation
            if (password != user.Password)
            {
                int attempts = user.IncorrectAttempts + 1;

                bool block = attempts >= maxAttempts;

                repo.UpdateIncorrectAttempts(
                    username,
                    attempts,
                    block);

                return block
                    ? Fail("USER BLOCKED DUE TO WRONG ATTEMPTS")
                    : Fail($"INVALID PASSWORD. REMAINING : {maxAttempts - attempts}");
            }

            // STEP 5 : Login Success
            //repo.UpdateLoginSuccess(username);

            // STEP 6 : Password Expiry Logic
            string passMandatory = user.PasswordChangeRequire;
            bool passRecommend = false;
            double totalDays = 0;

            if (user.LastPasswordChangeDate != System.DateTime.MinValue)
            {
                totalDays =(System.DateTime.Now - user.LastPasswordChangeDate).TotalDays;
            }

            // Mandatory Expiry
            if (passwordExpiryEnabled && totalDays > passwordExpiryDays)
            {   
                passMandatory = "1";
            }

            // Warning Notification
            if (notifyPasswordExpiryEnabled && totalDays > (passwordExpiryDays - notifyPasswordExpiryDays))
            {
                passRecommend = true;
            }

            // STEP 7 : Mandatory Password Change
            if (passMandatory == "1")
            {
                return new ApiResponse
                {
                    Module = "LoginModule",
                    Status = true,
                    MessageDescription = "PASSWORD CHANGE REQUIRED",
                    Data = new 
                    {
                        UserName = user.UserName,
                        UserGroup = user.UserGroup,
                        PasswordChangeRequired = true,
                        PasswordExpiryWarning = false
                    }
                };
            }

            // STEP 8 : Password Warning
            if (passRecommend)
            {
                repo.UpdateLoginSuccess(username);
                return new ApiResponse
                {
                    Module = "LoginModule",
                    Status = true,
                    MessageDescription = "PASSWORD WILL EXPIRE SOON",
                    Data = new
                    {
                        UserName = user.UserName,
                        UserGroup = user.UserGroup,
                        PasswordChangeRequired = false,
                        PasswordExpiryWarning = true,
                        RemainingDays = passwordExpiryDays - (int)totalDays
                    }
                };
            }

            // STEP 9 : Normal Success Login
            repo.UpdateLoginSuccess(username);
            return new ApiResponse
            {
                Module = "LoginModule",
                Status = true,
                MessageDescription = "LOGIN SUCCESS",
                Data = new
                {
                    UserName = user.UserName,
                    UserGroup = user.UserGroup,
                    PasswordChangeRequired = false,
                    PasswordExpiryWarning = false
                }
            };
        }

        //public ApiResponse Login_NotInUse(string username, string password)
        //{
        //    // Step 1: Get user from DB
            
        //    var user = repo.GetUser(username);

        //    if (user == null)
        //        return Fail("INVALID USER");

        //    // Step 2: Check if blocked
        //    if (user.Status == "BLOCK")
        //        return Fail("USER BLOCKED. CONTACT ADMIN.");

        //    // Step 3: Password check (TEMP: plain text)
        //    if (password != user.Password)  
        //    {
        //        int attempts = user.IncorrectAttempts + 1;
        //        bool block = attempts >= MaxAttempts;

        //        repo.UpdateIncorrectAttempts(username, attempts, block);

        //        return block
        //            ? Fail("USER BLOCKED DUE TO WRONG ATTEMPTS")
        //            : Fail($"INVALID PASSWORD. REMAINING: {MaxAttempts - attempts}");
        //    }

        //    // Step 4: Success login
        //    //repo.UpdateLoginSuccess(username);

        //    if (UserDetails.PasswordChangeRequire)
        //    {
        //        return new ApiResponse
        //        {
        //            Module = "LoginModule",
        //            Status = true,
        //            MessageDescription = "PASSWORD CHANGE REQUIRED",
        //            Data = new
        //            {
        //                UserName = user.UserName,
        //                UserGroup = user.UserGroup
        //            }
        //        };

        //    }
        //    // Step 5: Prepare response (LoginAuth belongs here, not repo)
        //    repo.UpdateLoginSuccess(username);
        //    return new ApiResponse
        //    {
        //        Module = "LoginModule",
        //        Status = true,
        //        MessageDescription = "LOGIN SUCCESS",
        //        Data = new
        //        {
        //            UserName = user.UserName,
        //            UserGroup = user.UserGroup
        //        }
        //    };
        //}
        public ApiResponse SimaticLogin()
        {
            SimaticLogonService simatic = new SimaticLogonService();

            string domain;
            string username;
            string fullname;

            bool ok = simatic.AuthenticateUser(
                out domain,
                out username,
                out fullname);

            if (!ok)
                return Fail("SIMATIC LOGIN FAILED");

            var user = repo.GetUser(username);

            if (user == null)
                return Fail("USER NOT AUTHORIZED");

            return new ApiResponse
            {
                Module = "SimaticLogin",
                Status = true,
                MessageDescription = "LOGIN SUCCESS",
                Data = new
                {
                    Domain = domain,
                    UserName = username,
                    FullName = fullname,
                    UserGroup = user.UserGroup
                }
            };
        }
        private ApiResponse Fail(string message)
        {
            return new ApiResponse
            {
                Module = "LoginModule",
                Status = false,
                MessageDescription = message,
                Data = null
            };
        }
    }
}