using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using SQLitePCL;

namespace DataBaseTutorial
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            SQLitePCL.Batteries.Init();
            using SqliteConnection con = new SqliteConnection("Data Source=test.db");
            con.Open();
            Console.WriteLine("База подключена!");

            using var command = con.CreateCommand();

            command.CommandText = @"
            CREATE TABLE IF NOT EXIST Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Age INTEGER NOT NULL
            )";

           command.ExecuteNonQuery();
        }
    }
}
