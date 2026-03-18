using System.Net.Http.Json;
using LinkedInMonitor.Domain.Entities;

namespace LinkedInMonitor.Infrastructure.Services;

public class GoogleSearchService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;

    public GoogleSearchService(string apiKey, string searchEngineId)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient();
    }

    public async Task<List<JobPost>> SearchPostsAsync(string query)
    {
        var timeFilter = "qdr:d";

        var url = $"https://serpapi.com/search.json?engine=google" +
                  $"&q={Uri.EscapeDataString(query + " site:linkedin.com/posts/")}" +
                  $"&tbs={timeFilter}" +
                  $"&api_key={_apiKey}";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<SerpApiResponse>(url);
            var posts = new List<JobPost>();

            if (response?.organic_results != null)
            {
                foreach (var item in response.organic_results)
                {
                    posts.Add(new JobPost
                    {
                        Id = item.link,
                        Title = item.title,
                        Snippet = item.snippet,
                        Link = item.link
                    });
                }
            }
            return posts;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar no Google: {ex.Message}");
            return new List<JobPost>();
        }
    }
}

// Classes auxiliares para ler o JSON da SerpApi
public class SerpApiResponse
{
    public List<OrganicResult>? organic_results { get; set; }
}

public class OrganicResult
{
    public string title { get; set; } = string.Empty;
    public string link { get; set; } = string.Empty;
    public string snippet { get; set; } = string.Empty;
}