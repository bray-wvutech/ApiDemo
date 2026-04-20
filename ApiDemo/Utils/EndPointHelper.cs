using ApiDemo.Data;
using ApiDemo.Models;

namespace ApiDemo.Utils;

public static class EndPointHelper
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/", HelloWorld).WithName("HelloWorld");
        app.MapGet("/person", GetPerson).WithName("GetPeople");



        app.MapGet("/movies", GetAllMovies).WithName("GetAllMovies");
        app.MapGet("movie/{id:int}", GetMovieById).WithName("GetMovieById");
    }



    public static async Task<IEnumerable<Movie>> GetAllMovies(IMovieRepo repo)
    {
        return await repo.GetAllAsync();
    }

    public static async Task<Movie?> GetMovieByIdAsync(int id, IMovieRepo repo)
    {
        return await repo.GetByIdAsync(id);
    }

    public static IResult GetMovieById(int id, IMovieRepo repo)
    {
        try
        {
            Movie? movie = repo.GetById(id);
            if (movie != null)
            {
                return Results.Ok(movie);
            }
            else
            {
                return Results.NotFound();
            }
        }
        catch (Exception e)
        {
            return Results.Problem(e.Message);
        }
    }



    public static Person GetPerson()
    {
        return new Person
        {
            Name = "John Doe",
            Age = 30
        };
    }


    public static string HelloWorld()
    {
        return "Hello, World!";
    }
}
