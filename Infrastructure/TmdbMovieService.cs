using System.Net.Http.Json;
using RandomMovieApp.Core;

namespace RandomMovieApp.Infrastructure;

public class TmdbMovieService : IMovieService
{
    private readonly HttpClient _httpClient;
    // FURPS (Supportability): In a real app, store this in appsettings.json or Secret Manager.
    private readonly string _apiKey = "0ec2594de738e1acb2b32573e23dfca8"; 

    public TmdbMovieService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MovieDetails?> GetRandomMovieAsync()
    {
        try
        {
            // FURPS (Performance/Reliability): TMDB 'discover' has a max page limit of 500. 
            // Randomizing the page is the fastest way to get a random slice of the database.
            var random = new Random();
            int randomPage = random.Next(1, 501);

            var response = await _httpClient.GetFromJsonAsync<TmdbResponse>(
                $"https://api.themoviedb.org/3/discover/movie?api_key={_apiKey}&page={randomPage}");

            if (response?.Results == null || response.Results.Count == 0) 
                return null;

            // Pick a random movie from that specific page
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
            // FURPS (Reliability): Handle network failures gracefully
            return null; 
        }
    }

    // Private classes to map the JSON REST response (Single Responsibility)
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