using library2.DatabaseContext;
using library2.Interfaces;
using library2.Service;
using Microsoft.EntityFrameworkCore;
using praclibrary2tice_7_api.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ContextDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TestDbString")), ServiceLifetime.Scoped);

builder.Services.AddScoped<IGenreService, GenreService>();

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IReaderService, ReaderService>();

builder.Services.AddScoped<IRent_BookService, Rent_BookService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
