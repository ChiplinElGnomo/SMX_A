using Firebase.Auth;
using Firebase.Auth.Providers;
using System.Threading.Tasks;

namespace SMX_A
{
    static class Firebasethings
    {

        private static readonly FirebaseAuthClient _fireAuth = new FirebaseAuthClient(new FirebaseAuthConfig {ApiKey = "AIzaSyDUU-TRbwdLg-0jmDNXKEYFYbaZIza0Y38", AuthDomain = "smx-activities-app.firebaseapp.com", Providers = new FirebaseAuthProvider[] { new EmailProvider() } });
        public static UserCredential? Sesion {  get; private set; }

        public static async Task<bool> IniciarSesionAsync(string email, string password)
        {
            try
            {
                Sesion = await _fireAuth.SignInWithEmailAndPasswordAsync(email, password);
                return true;

            }
            catch (FirebaseAuthException){

                return false;
            }
                

            

        }
    }
}
