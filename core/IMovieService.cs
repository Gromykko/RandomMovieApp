namespace RandomMovieApp.Core;

public interface IMovieService
{
    Task<MovieDetails?> GetRandomMovieAsync();
}