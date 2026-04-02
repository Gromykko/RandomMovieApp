using System.Net.Http.Json;
using RandomMovieApp.Core;
using Microsoft.Extensions.Configuration;

namespace RandomMovieApp.Infrastructure;

public class TmdbMovieService : IMovieService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public TmdbMovieService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["TmdbApiKey"] ?? throw new InvalidOperationException("API Key is missing!");
    }

    public async Task<MovieDetails?> GetRandomMovieAsync()
    {
        try
        {
            var random = new Random();
            int randomPage = random.Next(1, 501);

            var response = await _httpClient.GetFromJsonAsync<TmdbResponse>(
                $"https://api.themoviedb.org/3/discover/movie?api_key={_apiKey}&page={randomPage}");

            if (response?.Results == null || response.Results.Count == 0) 
                return null;

            var randomMovie = response.Results[random.Next(response.Results.Count)];

            return new MovieDetails
            {
                Title = randomMovie.Title,
                Overview = randomMovie.Overview,
                PosterUrl = $"https://image.tmdb.org/t/p/w500{randomMovie.PosterPath}"
            };
        }
        catch
        {
            return null; 
        }
    }

    private class TmdbResponse
    {
        public List<TmdbMovie> Results { get; set; } = new();
    }

    private class TmdbMovie
    {
        public string Title { get; set; } = string.Empty;
        public string Overview { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonPropertyName("poster_path")]
        public string PosterPath { get; set; } = string.Empty;
    }
}