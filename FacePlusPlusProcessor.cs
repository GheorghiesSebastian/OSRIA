using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace OSRIA
{
    public class FacePlusPlusProcessor
    {
        private readonly string _apiKey;
        private readonly string _apiSecret;
        private readonly HttpClient _client;

        public FacePlusPlusProcessor(string apiKey, string apiSecret)
        {
            _apiKey = apiKey;
            _apiSecret = apiSecret;
            _client = new HttpClient();
        }

        public async Task<List<ImageAnalysisResult.FaceInfo>> DetectFacesAsync(string imagePath, RichTextBox debugBox = null)
        {
            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Image not found", imagePath);

            using (var client = new HttpClient())
            {
                string url = $"https://api-us.faceplusplus.com/facepp/v3/detect?api_key={_apiKey}&api_secret={_apiSecret}&return_attributes=age,gender";
                byte[] imageData = File.ReadAllBytes(imagePath);
                string base64Image = Convert.ToBase64String(imageData);

                var content = new FormUrlEncodedContent(new[]
                {
            new KeyValuePair<string, string>("image_base64", base64Image)
        });

                debugBox?.AppendText($"Sending request to Face++...\n");
                debugBox?.AppendText($"URL: {url}\n");
                debugBox?.AppendText($"API Key: {_apiKey}\n");
                debugBox?.AppendText($"Image size: {imageData.Length} bytes\n");

                var response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                debugBox?.AppendText($"Response:\n{result}\n\n");

                if (result.Contains("error_message"))
                {
                    var errorJson = JObject.Parse(result);
                    throw new Exception($"API Error: {errorJson["error_message"]}");
                }

                JObject json = JObject.Parse(result);
                var facesJson = json["faces"] as JArray;
                List<ImageAnalysisResult.FaceInfo> faces = new List<ImageAnalysisResult.FaceInfo>();

                if (facesJson != null)
                {
                    foreach (var face in facesJson)
                    {
                        var attr = face["attributes"];
                        if (attr == null) continue;

                        int? age = attr["age"]?["value"]?.ToObject<int?>();
                        string gender = attr["gender"]?["value"]?.ToString();

                        Rectangle? boundingBox = null;
                        var rect = face["face_rectangle"];
                        if (rect != null)
                        {
                            int left = rect["left"].Value<int>();
                            int top = rect["top"].Value<int>();
                            int width = rect["width"].Value<int>();
                            int height = rect["height"].Value<int>();
                            boundingBox = new Rectangle(left, top, width, height);
                        }

                        faces.Add(new ImageAnalysisResult.FaceInfo
                        {
                            Age = age,
                            Gender = gender,
                            BoundingBox = boundingBox
                        });
                    }
                }

                return faces;
            }
        }

        private static string GetBoundary()
        {
            StringBuilder sb = new StringBuilder();
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-";
            for (int i = 0; i < 32; i++)
                sb.Append(chars[random.Next(chars.Length)]);
            return sb.ToString();
        }
    }
}