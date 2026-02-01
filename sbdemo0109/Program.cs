using OpenAI_API;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

var api = new OpenAIAPI("Your API key");

var request = new OpenAI_API.Images.ImageGenerationRequest
{
    Prompt = "A cute kitten in a basket"
};
var response = await api.ImageGenerations.CreateImageAsync(request);
Console.WriteLine("Image URL: {0}", response.Data[0].Url);