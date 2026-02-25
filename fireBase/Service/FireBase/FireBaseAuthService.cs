using fireBase.Service;
using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KasatotFireBase.Service.Firebase
{
    public class FirebaseAuthService : IAuthService
    {
        private FirebaseAuthClient? _authClient;
        private IAppLogger _logger;
        private LogService logService;

        public FirebaseAuthService(IAppLogger logger)
        {
            _logger = logger;
            var config = new FirebaseAuthConfig()
            {
                ApiKey = "AIzaSyDeVW_J8KoXLpIJdr86bEeGGf0g96gwwnw",
                AuthDomain = "hiremedb-29ad5.firebasestorage.app",
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };
        }

        public FirebaseAuthService(LogService logService)
        {
            this.logService = logService;
        }

        public Task<string> CreateAuth(string userEmail, string userPassword)
        {
            throw new NotImplementedException();
        }

        public async Task RemoveAuth(string userEmail, string userPassword)
        {
            throw new NotImplementedException();
        }

        public async Task<string> SignIn(string userEmail, string userPassword)
        {
            string errorMessage = string.Empty;
            try
            {
                await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                return _authClient.User.Info.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                if (ex.Message.Contains("Invalid_Login_credential"))
                {
                    errorMessage = "incorrect email or password";
                    _logger.LogDebug($"siginAuth failed : {userEmail} {userPassword} {errorMessage}");
                }
                else
                {
                    errorMessage = "SignInAuth failed: unknown exeption";
                    _logger.LogDebug($"siginAuth failed : {userEmail} {userPassword} unknown exeption");
                }
                throw new Exception(errorMessage);

            }
            catch (Exception ex)
            {
                _logger.LogDebug($"siginAuth failed : {userEmail} {userPassword} {ex.Message}");
                throw new Exception("SignIn failed");

            }
        }

        public async Task SignOut()
        {
            throw new NotImplementedException();
        }
    }
}