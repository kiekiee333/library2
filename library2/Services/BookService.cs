using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using library2.DatabaseContext;
using library2.Interfaces;
using library2.Models;
using library2.Requests;
using System.Reflection.PortableExecutable;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Reflection.Metadata.BlobBuilder;

namespace library2.Service
{
    public class BookService : IBookService
    {
        private readonly ContextDb _context;
        public BookService(ContextDb context)
        {
            _context = context;
        }
        public async Task<IActionResult> CreateNewBookAsync(CreateNewBook newBook)
        {
            if (string.IsNullOrEmpty(newBook.title))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Название не может быть пустым"
                });
            }

            if (newBook.number_copies < 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Количество не может быть отрицательным"
                });
            }

            if (newBook.author_ID == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должен быть автор"
                });
            }

            if (newBook.number_copies == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должно быть количество экземляров"
                });
            }

            if (newBook.genre_ID == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должен быть жанр"
                });
            }

            var existingBook = await _context.Books.FirstOrDefaultAsync(b =>
                b.title.ToLower() == newBook.title.ToLower() &&
                b.author_ID == newBook.author_ID);

            if (existingBook != null)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Книга уже существует"
                });
            }


            var book = new Book()
            {
                title = newBook.title,
                publication_year = newBook.publication_year,
                description = newBook.description,
                number_copies = newBook.number_copies,
                author_ID = newBook.author_ID,
                genre_ID = newBook.genre_ID
            };


            await _context.AddAsync(book);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> DeleteBookAsync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var books = await _context.Books.ToListAsync();

            var our_book = books.FirstOrDefault(b => b.book_ID == id);

            if (our_book == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет книги с таким ID"
                });
            }

            _context.Books.Remove(our_book);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Успешно"
            });

        }

        public async Task<IActionResult> GetAllBooksAsync()
        {
            var books = await _context.Books.ToListAsync();
            return new OkObjectResult(new
            {
                data = new { books = books },
                status = true
            });
        }

        public async Task<IActionResult> GetBookByIdAsync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var books = await _context.Books.FirstOrDefaultAsync(b => b.book_ID == id);

            if (books == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет книги с таким ID"
                });
            }

            return new OkObjectResult(new
            {
                data = books,
                status = true
            });

        }

        public async Task<IActionResult> GetBookByTitleAndAuthorAsync(string title, string author_name)
        {
            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(author_name))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Необходимые поля пустые"
                });
            }

            var books = _context.Books.Where(x => x.Author.last_name.ToLower().Contains(author_name.ToLower()) ||
            x.title.ToLower().Contains(title.ToLower()));

            if (!books.Any())
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет таких книг"
                });
            }

            return new OkObjectResult(new
            {
                data = books,
                status = true
            });
        }

        public async Task<IActionResult> GetBookCountById(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var books = await _context.Books.ToListAsync();

            var our_book = books.FirstOrDefault(b => b.book_ID == id);

            if (our_book == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такой книги"
                });
            }

            return new OkObjectResult(new
            {
                data = our_book.number_copies,
                status = true
            });
        }

        public async Task<IActionResult> GetBooksByGenreAsync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var books = await _context.Books.ToListAsync();

            var genre = await _context.Genres.FirstOrDefaultAsync(g => g.genre_ID == id);

            if (genre == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет жанра с таким id"
                });
            }

            var our_book = books.Where(b => b.genre_ID == id);

            return new OkObjectResult(new
            {
                data = our_book,
                status = true
            });
        }

        public async Task<IActionResult> PutBookAsync(int id, UpdateBook updatedBook)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.book_ID == id);

            if (existingBook == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такой книги"
                });
            }

            if (string.IsNullOrEmpty(updatedBook.title))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Название не может быть пустым"
                });
            }

            if (updatedBook.number_copies < 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Количество не может быть отрицательным"
                });
            }

            if (updatedBook.author_ID == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должен быть автор"
                });
            }

            if (updatedBook.number_copies == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должно быть количество экземляров"
                });
            }

            if (updatedBook.genre_ID == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "У книги должен быть жанр"
                });
            }


            existingBook.title = updatedBook.title;
            existingBook.publication_year = updatedBook.publication_year;
            existingBook.description = updatedBook.description;
            existingBook.number_copies = updatedBook.number_copies;
            existingBook.author_ID = updatedBook.author_ID;
            existingBook.genre_ID = updatedBook.genre_ID;

            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                message = "Успешно"
            });

        }
    }
}
