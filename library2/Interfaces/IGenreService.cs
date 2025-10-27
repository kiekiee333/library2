using library2.Requests;
using Microsoft.AspNetCore.Mvc;
using library2.Requests;

namespace library2.Interfaces
{
    public interface IGenreService
    {
        Task<IActionResult> GetAllGenresAsync();
        Task<IActionResult> CreateNewGenreAsync(CreateNewGenre NewGenre);
        Task<IActionResult> DeleteGenreAsync(int id);
        Task<IActionResult> UpdateGenreAsync(int id, UpdateGenre NewGenre);
    }
}