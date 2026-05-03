using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Windows.Forms;

namespace OSRIA
{
    public class GroqAnalyzer
    {
        private readonly string apiKey;
        private readonly HttpClient httpClient;
        private const string API_URL = "https://api.groq.com/openai/v1/chat/completions";

        public GroqAnalyzer(string apiKey)
        {
            this.apiKey = apiKey;
            this.httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }

        public async Task<List<EmotionResult>> AnalyzeEmotions(string text)
        {
            try
            {
                var requestBody = new
                {
                    model = "llama-3.3-70b-versatile",
                    messages = new[]
                    {
                        new { role = "system", content = "Ești un expert în analiza emoțiilor. Identifică emoțiile dominante din text și returnează DOAR un JSON valid cu formatul: [{\"emotion\": \"nume\", \"score\": 0.95}]" },
                        new { role = "user", content = text }
                    },
                    temperature = 0.3,
                    max_tokens = 300
                };

                string json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(API_URL, content);
                string responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"HTTP Error: {response.StatusCode}\n{responseJson}");

                JObject jObject = JObject.Parse(responseJson);
                string result = jObject["choices"]?[0]?["message"]?["content"]?.ToString();

                // Extrage JSON-ul din răspuns
                int start = result.IndexOf('[');
                int end = result.LastIndexOf(']');
                if (start >= 0 && end > start)
                {
                    result = result.Substring(start, end - start + 1);
                    var emotions = JsonConvert.DeserializeObject<List<EmotionResult>>(result);
                    return emotions ?? new List<EmotionResult>();
                }

                return new List<EmotionResult>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare Groq: {ex.Message}");
                return new List<EmotionResult>();
            }
        }

        public async Task<string> AnalyzePersonality(string text)
        {
            try
            {
                var requestBody = new
                {
                    model = "llama-3.3-70b-versatile", 
                    messages = new[]
                    {
                new { role = "system", content = "Analizează textul și descrie personalitatea posibilă a persoanei. Răspunde în română, concis." },
                new { role = "user", content = text }
            },
                    temperature = 0.6,
                    max_tokens = 500
                };

                string json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(API_URL, content);
                string responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"Eroare HTTP: {response.StatusCode}";

                JObject jObject = JObject.Parse(responseJson);
                return jObject["choices"]?[0]?["message"]?["content"]?.ToString() ?? "Nu s-a putut genera analiza";
            }
            catch (Exception ex)
            {
                return $"Eroare: {ex.Message}";
            }
        }

        public void Dispose()
        {
            httpClient?.Dispose();
        }
    }

    public class EmotionResult
    {
        [JsonProperty("emotion")]
        public string Emotion { get; set; }

        [JsonProperty("score")]
        public float Score { get; set; }
    }
}