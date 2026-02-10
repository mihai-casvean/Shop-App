using Org.BouncyCastle.Crypto.Generators;
using Shop_App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_App.Services
{
    public class DBService
    {
        private SQLite.SQLiteAsyncConnection _dbConnection;

        async Task Init()
        {
            if (_dbConnection != null)
            {
                return;
            }
            _dbConnection = new SQLite.SQLiteAsyncConnection(DB.DBPath, DB.Flags);

            await _dbConnection.CreateTableAsync<User>();
            await _dbConnection.CreateTableAsync<Product>();
            await _dbConnection.CreateTableAsync<Category>();

            var admin = await _dbConnection.Table<User>().Where(u => u.UserName == "admin").FirstOrDefaultAsync();
            if (admin == null)
            {
                string salt = PasswordHash.GenerateSalt();
                string hash = PasswordHash.HashPassword("admin", salt);

                await _dbConnection.InsertAsync(new User
                {
                    UserName = "admin",
                    PasswordSalt = salt,
                    PasswordHash = hash,
                    Role = userRole.Admin,
                    FullName = "Administrator"
                });
            }
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            await Init();
            var user = await _dbConnection.Table<User>()
                .Where(u => u.UserName == username)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            string hash = PasswordHash.HashPassword(password, user.PasswordSalt);

            bool isValid = PasswordHash.VerifyPassword(password, user.PasswordHash, user.PasswordSalt);
            if (isValid)
            {
                return user;
            }
            else return null;
        }

        public async Task<int> SaveUserAsync(User user, string plainPassword)
        {
            await Init();
            string salt = PasswordHash.GenerateSalt();
            string hash = PasswordHash.HashPassword(plainPassword, salt);
            user.PasswordSalt = salt;
            user.PasswordHash = hash;
            if (user.Id != 0)
            {
                return await _dbConnection.UpdateAsync(user);
            }
            else
            {
                return await _dbConnection.InsertAsync(user);
            }
        }
        public async Task<List<User>> GetUsersAsync()
        {
            await Init();
            return await _dbConnection.Table<User>().ToListAsync();
        }
        public async Task<int> DeleteUserAsync(User user)
        {
            await Init();
            return await _dbConnection.DeleteAsync(user);
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            await Init();
            return await _dbConnection.Table<Product>().ToListAsync();
        }
        public async Task<int> SaveProductAsync(Product product)
        {
            await Init();
            if (product.Id != 0)
            {
                return await _dbConnection.UpdateAsync(product);
            }
            else
            {
                return await _dbConnection.InsertAsync(product);
            }
        }
        public async Task<int> DeleteProductAsync(Product product)
        {
            await Init();
            return await _dbConnection.DeleteAsync(product);
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            await Init();
            return await _dbConnection.Table<Category>().ToListAsync();
        }
    }
}
