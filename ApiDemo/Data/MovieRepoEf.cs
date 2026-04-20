using Microsoft.EntityFrameworkCore;

namespace ApiDemo.Data;

public class MovieRepoEf : IMovieRepo
{
    private readonly RazorPagesMovieContext _context;

    public MovieRepoEf(RazorPagesMovieContext context)
    {
        _context = context;
    }

    public IEnumerable<ApiDemo.Models.Movie> GetAll()
    {
        return _context.Movie.OrderBy(m => m.Rank).ThenBy(m => m.Title).ToList();
    }

    public async Task<IEnumerable<ApiDemo.Models.Movie>> GetAllAsync()
    {
        return await _context.Movie.OrderBy(m => m.Rank).ThenBy(m => m.Title).ToListAsync();
    }

    public ApiDemo.Models.Movie? GetById(int id)
    {
        throw(new NotImplementedException());
        return _context.Movie.FirstOrDefault(m => m.Id == id);
    }

    public async Task<ApiDemo.Models.Movie?> GetByIdAsync(int id)
    {
        return await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
    }
}
