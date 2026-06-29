using System;
using SQLite;
using TDMPW_3P_EX_78658.Models;

namespace TDMPW_3P_EX_78658.Services
{
    public class DataServices
    {
        private SQLiteAsyncConnection _database;

        public DataServices(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Materia>().Wait();
        }

        public SQLiteAsyncConnection GetDataBaseConnection()
        {
            return _database;
        }
    }
}
