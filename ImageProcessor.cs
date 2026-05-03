using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;
using OSRIA;
using System.Drawing;
using System.Text;

internal class ImageProcessor
{
    private readonly ComputerVisionClient _client;

    public ImageProcessor(string endpoint, string key)
    {
        _client = new ComputerVisionClient(
            new ApiKeyServiceClientCredentials(key))
        {
            Endpoint = endpoint
        };
    }

    public async Task<ImageAnalysisResult> AnalyzeImageAsync(string imagePath)
    {
        if (!File.Exists(imagePath)) throw new FileNotFoundException("File not found", imagePath);

        using FileStream stream = File.OpenRead(imagePath);

        var features = new List<VisualFeatureTypes?> { VisualFeatureTypes.Description, VisualFeatureTypes.Tags };

        try
        {
            var result = await _client.AnalyzeImageInStreamAsync(stream, features);
            ImageAnalysisResult analysis = new ImageAnalysisResult();
            if (result.Description?.Captions.Count > 0)
                analysis.Caption = result.Description.Captions[0].Text;
            if (result.Tags != null)
                analysis.Tags = result.Tags.Select(t => t.Name).ToList();

            return analysis;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error analyzing image {imagePath}: {ex.Message}", ex);
        }
    }
}