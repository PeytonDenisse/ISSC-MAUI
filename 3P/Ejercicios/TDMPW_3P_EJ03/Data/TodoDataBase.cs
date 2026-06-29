using System;
using SQLite;
using TDMPW_3P_EJ03.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TDMPW_3P_EJ03.Data;

public class TodoDataBase
{
    private readonly SQLiteAsyncConnection _database;

    public TodoDataBase(string dbPath){
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<TodoItem>().Wait();
    }

    public async Task<List<TodoItem>>GetItemsAsync(){
        return await _database.Table<TodoItem>().ToListAsync();
    }

    public async Task<TodoItem> GetItemAsync(int id){
        return await _database.Table<TodoItem>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }

    //agregar u nuevo item
    public async Task<int> SaveItemAsync(TodoItem item){
        if(item.Id != 0)
            return await _database.UpdateAsync(item);
        else
            return await _database.InsertAsync(item);  
    }

    //delete
    public async Task<int> DeleteItemAsync(TodoItem item){
        return await _database.DeleteAsync<TodoItem>(item);
    }

}
