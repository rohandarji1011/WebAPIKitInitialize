using PSoft_API.Response;
using PSoft_API.Services;
using PSoft_API.LoginModule;
using System;
using System.Collections.Generic;
using System.Reflection;


namespace PSoft_API.LoginModule
{
    public class AuthService
    {
        private readonly  GetUserDetail repo =  new GetUserDetail();
        private const int MaxAttempts = 3;
        UserDetails UserDetails = new UserDetails();    


        public ApiResponse Login(string username, string password)
        {

            // STEP 1 : Load Runtime Settings Locally
            bool passwordExpiryEnabled           = UMSettingRead.PasswordExpiryDay_En;
            int  passwordExpiryDays              = UMSettingRead.PasswordExpiryDays;
            bool notifyPasswordExpiryEnabled     = UMSettingRead.NotifyPasswordExpiryDay_En;
            int  notifyPasswordExpiryDays        = UMSettingRead.SetNotifyPasswordExpiryDays;
            int  maxAttempts                     = UMSettingRead.SetIncorrectAttemptNo;
            DateTime LastPasswordChangeDate      = UserDetails.LastPasswordChangeDate;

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
            //totalDays = (DateTime.Now - user.LastPasswordChangeDate).TotalDays;
           

            if (user.LastPasswordChangeDate != DateTime.MinValue)
            {
                totalDays = (DateTime.Now - user.LastPasswordChangeDate).TotalDays;
            }

            // Mandatory Expiry
            if ((passwordExpiryEnabled && totalDays > passwordExpiryDays) ||user.LastPasswordChangeDate == DateTime.MinValue)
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
                    MessageDescription = "LOGIN SUCCESS...!!! PASSWORD CHANGE REQUIRED",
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