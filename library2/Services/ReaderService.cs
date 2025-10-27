using library2.DatabaseContext;
using library2.Interfaces;
using library2.Models;
using library2.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using library2.DatabaseContext;
using library2.Interfaces;
using library2.Models;
using library2.Requests;
using System.Reflection.PortableExecutable;

namespace library2.Service
{
    public class ReaderService : IReaderService
    {
        private readonly ContextDb _context;

        public ReaderService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> CreateNewReaderAsync(CreateNewReader newReader)
        {

            if (string.IsNullOrEmpty(newReader.last_name))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет фамилии"
                });
            }

            if (string.IsNullOrEmpty(newReader.first_name))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет имени"
                });
            }


            if (newReader.date_of_birth == new DateOnly(00001, 01, 01))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет даты рождения"
                });
            }


            if (string.IsNullOrEmpty(newReader.contact_information))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет номера телефона"
                });
            }

            var reader = new Reader()
            {
                last_name = newReader.last_name,
                first_name = newReader.first_name,
                date_of_birth = newReader.date_of_birth,
                contact_information = newReader.contact_information
            };

            await _context.AddAsync(reader);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });

        }

        public async Task<IActionResult> DeleteReaderAsync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var readers = await _context.Readers.ToListAsync();
            var our_reader = readers.FirstOrDefault(r => r.reader_ID == id);

            if (our_reader == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такого читателя"
                });
            }

            _context.Readers.Remove(our_reader);
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });

        }

        public async Task<IActionResult> GetAllReadersAsync()
        {
            var readers = await _context.Readers.ToListAsync();
            return new OkObjectResult(new
            {
                data = new { readers = readers },
                status = true
            });
        }

        public async Task<IActionResult> GetReaderBooksByIdASync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var readers = await _context.Readers.ToListAsync();
            var our_reader = readers.FirstOrDefault(r => r.reader_ID == id);

            if (our_reader == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такого читателя"
                });
            }

            var rents = await _context.Rents.Where(r => r.reader_ID == id).Include(rb => rb.Book).ToListAsync();
            var books = rents.Select(r => r.Book).ToList();

            return new OkObjectResult(new
            {
                data = new { books = books },
                status = true
            });
        }

        public async Task<IActionResult> GetReaderByIdAsync(int id)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var readers = await _context.Readers.ToListAsync();
            var our_reader = readers.FirstOrDefault(r => r.reader_ID == id);

            if (our_reader == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такого читателя"
                });
            }

            return new OkObjectResult(new
            {
                data = our_reader,
                status = true
            });
        }

        public async Task<IActionResult> PutReaderAsync(int id, UpdateReader updatedReader)
        {
            if (id == 0)
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Проблемы с Id"
                });
            }

            var existingReader = await _context.Readers.FirstOrDefaultAsync(r => r.reader_ID == id);

            if (existingReader == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Нет такого читателя"
                });
            }

            if (string.IsNullOrEmpty(updatedReader.last_name))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет фамилии"
                });
            }

            if (string.IsNullOrEmpty(updatedReader.first_name))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет имени"
                });
            }

            if (updatedReader.date_of_birth == new DateOnly(00001, 01, 01))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет даты рождения"
                });
            }


            if (string.IsNullOrEmpty(updatedReader.contact_information))
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Нет номера телефона"
                });
            }

            existingReader.last_name = updatedReader.last_name;
            existingReader.first_name = updatedReader.first_name;
            existingReader.date_of_birth = updatedReader.date_of_birth;
            existingReader.contact_information = updatedReader.contact_information;

            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });

        }
    }
}