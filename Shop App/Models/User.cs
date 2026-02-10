using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop_App.Models;
namespace Shop_App.Models
{
    public enum userRole
    {
        Admin,
        User
    }
    public class User
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        [Unique]
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
        public userRole Role { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
