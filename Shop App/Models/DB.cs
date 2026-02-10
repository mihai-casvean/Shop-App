using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_App.Models
{
    internal class DB
    {
        public const string DBName = "ShopAppDB.db";

        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DBPath =>
            Path.Combine(FileSystem.AppDataDirectory, DBName);
    }
}
