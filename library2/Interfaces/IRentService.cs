using library2.Requests;
using Microsoft.AspNetCore.Mvc;
using library2.Requests;

namespace library2.Interfaces
{
    public interface IRent_BookService
    {
        Task<IActionResult> CreateNewRentAsync(CreateNewRent_Book newRent_book);
        Task<IActionResult> GetRentsByReaderId(int id);
        Task<IActionResult> GetRentsByBookIdAsync(int id);
        Task<IActionResult> GetCurrentRents();
        Task<IActionResult> PostRentReturnAsync(int id);
    }
}
