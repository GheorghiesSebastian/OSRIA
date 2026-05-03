using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OSRIA
{
    public class FirebaseService
    {
        private readonly string apiKey;
        private readonly string databaseUrl;
        private readonly HttpClient httpClient;
        private const string AUTH_URL = "https://identitytoolkit.googleapis.com/v1/accounts:";

        public FirebaseService(string apiKey, string databaseUrl)
        {
            this.apiKey = apiKey;
            this.databaseUrl = databaseUrl.TrimEnd('/');
            this.httpClient = new HttpClient();
        }

        public async Task<FirebaseUser> RegisterWithEmail(string email, string password)
        {
            try
            {
                var requestBody = new
                {
                    email = email,
                    password = password,
                    returnSecureToken = true
                };

                string json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(
                    $"{AUTH_URL}signUp?key={apiKey}",
                    content
                );

                string responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = JObject.Parse(responseJson);
                    string message = error["error"]?["message"]?.ToString() ?? "Eroare necunoscută";
                    throw new Exception(message);
                }

                var user = JsonConvert.DeserializeObject<FirebaseUser>(responseJson);

                CurrentData.email = email;
                CurrentData.username = email.Split('@')[0];
                if (int.TryParse(user.LocalId?.Replace("-", "").Substring(0, 8), out int id))
                    CurrentData.ID = id;

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Eroare înregistrare: {ex.Message}");
            }
        }

        public async Task<FirebaseUser> LoginWithEmail(string email, string password)
        {
            try
            {
                var requestBody = new
                {
                    email = email,
                    password = password,
                    returnSecureToken = true
                };

                string json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(
                    $"{AUTH_URL}signInWithPassword?key={apiKey}",
                    content
                );

                string responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = JObject.Parse(responseJson);
                    string message = error["error"]?["message"]?.ToString() ?? "Eroare necunoscută";
                    throw new Exception(message);
                }

                var user = JsonConvert.DeserializeObject<FirebaseUser>(responseJson);

                CurrentData.email = email;
                CurrentData.username = email.Split('@')[0];
                if (int.TryParse(user.LocalId?.Replace("-", "").Substring(0, 8), out int id))
                    CurrentData.ID = id;

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Eroare autentificare: {ex.Message}");
            }
        }

        public async Task<bool> SaveLocalKey(string localKey)
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentData.email))
                    throw new Exception("Nu ești autentificat!");

                string userEmail = CurrentData.email.Replace(".", ","); 
                string path = $"users/{userEmail}/localKey.json";
                string url = $"{databaseUrl}/{path}?auth={CurrentData.ID}";

                var data = new
                {
                    key = localKey,
                    generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    userId = CurrentData.ID,
                    username = CurrentData.username
                };

                string json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PutAsync(url, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Eroare salvare cheie: {ex.Message}");
            }
        }

        public async Task<string> LoadLocalKey()
        {
            try
            {
                string userEmail = CurrentData.email.Replace(".", ",");
                string path = $"users/{userEmail}/localKey.json";
                string url = $"{databaseUrl}/{path}?auth={CurrentData.ID}";

                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<JObject>(json);
                    string key = data?["key"]?.ToString();
                    
                    if (!string.IsNullOrEmpty(key))
                        CurrentData.optionalKey = key;
                        
                    return key;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> DeleteLocalKey()
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentData.email))
                    return false;

                string userEmail = CurrentData.email.Replace(".", ",");
                string path = $"users/{userEmail}/localKey.json";
                string url = $"{databaseUrl}/{path}?auth={CurrentData.ID}";

                HttpResponseMessage response = await httpClient.DeleteAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    CurrentData.optionalKey = null;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            httpClient?.Dispose();
        }
    }

    public class FirebaseUser
    {
        [JsonProperty("idToken")]
        public string IdToken { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }

        [JsonProperty("expiresIn")]
        public string ExpiresIn { get; set; }

        [JsonProperty("localId")]
        public string LocalId { get; set; }

        [JsonProperty("registered")]
        public bool Registered { get; set; }
    }
}