using library2.Requests;
using Microsoft.AspNetCore.Mvc;
using library2.Requests;

namespace library2.Interfaces
{
    public interface IReaderService
    {
        Task<IActionResult> GetAllReadersAsync();
        Task<IActionResult> CreateNewReaderAsync(CreateNewReader newReader);
        Task<IActionResult> GetReaderByIdAsync(int id);
        Task<IActionResult> GetReaderBooksByIdASync(int id);
        Task<IActionResult> DeleteReaderAsync(int id);
        Task<IActionResult> PutReaderAsync(int id, UpdateReader updatedReader);
    }
}

