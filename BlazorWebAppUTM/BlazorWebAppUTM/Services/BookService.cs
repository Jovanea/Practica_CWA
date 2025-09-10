using BlazorWebAppUTM.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebAppUTM.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> AddBookAsync(Book book);
        Task<Book?> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
    }

    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;
        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            try
            {
                Console.WriteLine("[BookService.GetAllBooksAsync] Starting to fetch books from database...");
                var books = await _context.Books.AsNoTracking().ToListAsync();
                Console.WriteLine($"[BookService.GetAllBooksAsync] Found {books.Count} books in database");
                foreach (var book in books)
                {
                    Console.WriteLine($"[BookService.GetAllBooksAsync] Book: Id={book.Id}, Title='{book.Title}', Author='{book.Author}', Genre='{book.Genre}', ISBN='{book.Isbn}'");
                }
                return books;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BookService.GetAllBooksAsync] Error: {ex.Message}");
                Console.WriteLine($"[BookService.GetAllBooksAsync] Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            try
            {
                Console.WriteLine($"[BookService.AddBookAsync] Adding book: Title='{book.Title}', Author='{book.Author}'");
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                
                // Detach the entity to prevent tracking issues
                _context.Entry(book).State = EntityState.Detached;
                
                Console.WriteLine($"[BookService.AddBookAsync] Book added successfully with ID: {book.Id}");
                return book;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BookService.AddBookAsync] Error: {ex.Message}");
                throw;
            }
        }

        public async Task<Book?> UpdateBookAsync(Book book)
        {
            var existing = await _context.Books.FindAsync(book.Id);
            if (existing == null) return null;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Genre = book.Genre;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
