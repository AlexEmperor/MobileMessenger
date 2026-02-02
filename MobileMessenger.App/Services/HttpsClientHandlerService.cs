namespace MobileMessenger.App.Services
{
    internal class HttpsClientHandlerService
    {
        public HttpMessageHandler GetHandlerByPlatform()
        {
#if ANDROID
            var handler = new Xamarin.Android.Net.AndroidMessageHandler
            {
                ServerCertificateCustomValidationCallback
                = (message, cert, chain, errors) =>
                {
                    return cert != null || cert.Issuer.Equals("CN=localhost") ? true :
                    errors == System.Net.Security.SslPolicyErrors.None;
                }
            };
            return handler;
#elif IOS
            var handler = new NSUrlSessionHandler
            {
                TrustOverrideForUrl = (sender, url, trust) => 
                url.StartsWith("https://localhost")
            };
            return handler;
#else
            throw new PlatformNotSupportedException("Only ANdorid and iOS supported");
#endif
        }
    }
}
