using System;

using SQLite;
namespace TDMPW_3P_EJ03.Models;

public class TodoItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Tittle {get; set;}

    public bool IsCompleted {get; set;}

}
