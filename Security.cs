using System.Text.Json;


class Security
{
    public static async Task<bool> apiKeyIsValidAsync(string? apiKey)
    {
        if(String.IsNullOrEmpty(apiKey)){
            return false;
        }
        else{
            var secutityFileConetnt=await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Security","security.json"));
            using(JsonDocument doc = JsonDocument.Parse(secutityFileConetnt))
            {
                List<string> apiKeyWhiteList = doc.RootElement.GetProperty("apiKeyWhiteList").EnumerateArray().Select(x=>x.GetString()!).ToList();
                return apiKeyWhiteList.Contains(apiKey.ToString());
            }
        }
    }
}
