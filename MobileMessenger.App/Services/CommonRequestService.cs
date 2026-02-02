using MobileMessenger.App.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MobileMessenger.App.Services
{
    internal class CommonRequestService
    {
        public string Host => DeviceInfo.Platform ==
            DevicePlatform.Android ? "http://10.0.2.2:5000/" : "http://localhost:5000/";

        public async Task<(string content, HttpStatusCode httpcode)> SendActionToServer(
            string url,
            HttpMethod httpMethod, LoginPasswordModel loginPassword = null,
            AuthToken token = null,
            object data = null)
        {

            var handler = new HttpsClientHandlerService();
            HttpClient client = new HttpClient(handler.GetHandlerByPlatform());

            using var request = new HttpRequestMessage(httpMethod, url);
            if (loginPassword != null)
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", loginPassword.GetEncoded());
            }
            else if (token != null)
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token.AccessToken);
            }
            if (data != null)
            {
                request.Content = JsonContent.Create(data);
            }

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
            try
            {
                using var response = httpMethod ==
                    HttpMethod.Get ?
                    await client.GetAsync(url) :
                    await client.SendAsync(request);

                httpStatusCode = response.StatusCode;

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return (content, httpStatusCode);
                }
                throw new Exception($"Web error {httpStatusCode}");
            }
            catch (Exception)
            {
                await App.Current.MainPage?.DisplayAlert("Error", "Server is not working", "Ok");
                return (string.Empty, httpStatusCode);
            }

        }
    }
}
