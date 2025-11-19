using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MauiApp3.Models; // 👈 esto apunta a tus modelos (los crearemos en el siguiente bloque)

namespace MauiApp3.Services
{
    public class DataService
    {
        private List<User> _users;
        private List<Book> _books;
        private int _userIdCounter = 1;
        private int _bookIdCounter = 1;

        public DataService()
        {
            // Datos de ejemplo
            _users = new List<User>
            {
                new User { Id = _userIdCounter++, Username = "lauta", FullName = "Lautaro Lopez", Email = "lauta@example.com", ImagePath = "images/user1.jpg" },
                new User { Id = _userIdCounter++, Username = "ana", FullName = "Ana Perez", Email = "ana@example.com", ImagePath = "images/user2.jpg" }
            };

            _books = new List<Book>
            {
              new Book { Id = _bookIdCounter++, Title = "El Señor de los Anillos: El regreso del rey", Author = "J.R.R. Tolkien", Description = "La última parte de la trilogía épica de Tolkien.", Imagen = "images/senor_anllos_1.jpg" },
new Book { Id = _bookIdCounter++, Title = "El Señor de los Anillos: La comunidad del anillo", Author = "J.R.R. Tolkien", Description = "El inicio de la gran aventura en la Tierra Media.",Imagen = "images/senor_anillos_2.jpg" },
new Book { Id = _bookIdCounter++, Title = "Harry Potter y la piedra filosofal", Author = "J.K. Rowling", Description = "El comienzo de la saga del joven mago.", Imagen = "images/harry_1.jpg" },
new Book { Id = _bookIdCounter++, Title = "Harry Potter y la orden del Fénix", Author = "J.K. Rowling", Description = "Harry enfrenta nuevos desafíos en su quinto año en Hogwarts.", Imagen = "images/harry_2.jpg" }


            };
        }

        // ===== USERS =====
        public Task<List<User>> GetUsersAsync() => Task.FromResult(_users.ToList());
        public Task<User?> GetUserAsync(int id) => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        public Task AddUserAsync(User user)
        {
            user.Id = _userIdCounter++;
            _users.Add(user);
            return Task.CompletedTask;
        }

        public Task UpdateUserAsync(User user)
        {
            var idx = _users.FindIndex(u => u.Id == user.Id);
            if (idx >= 0) _users[idx] = user;
            return Task.CompletedTask;
        }

        public Task DeleteUserAsync(int id)
        {
            _users.RemoveAll(u => u.Id == id);
            return Task.CompletedTask;
        }

        // ===== BOOKS =====
        public Task<List<Book>> GetBooksAsync() => Task.FromResult(_books.ToList());
        public Task<Book?> GetBookAsync(int id) => Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
        public Task AddBookAsync(Book book)
        {
            book.Id = _bookIdCounter++;
            _books.Add(book);
            return Task.CompletedTask;
        }

        public Task UpdateBookAsync(Book book)
        {
            var idx = _books.FindIndex(b => b.Id == book.Id);
            if (idx >= 0) _books[idx] = book;
            return Task.CompletedTask;
        }

        public Task DeleteBookAsync(int id)
        {
            _books.RemoveAll(b => b.Id == id);
            return Task.CompletedTask;
        }

        // ===== LOGIN (simple demo) =====
        public Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username.Equals(username, System.StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user != null && password == "1234");
        }
     
    }
}
