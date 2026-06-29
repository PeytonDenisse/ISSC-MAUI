using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TDMPW_3P_EJ02.Models;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;


namespace TDMPW_3P_EJ02.ViewModels;

public partial class LibreryViewModels : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Book> books = new ObservableCollection<Book>();

    [ObservableProperty] 
    private string newTitle;

    [ObservableProperty]
    private string newAuthor;

    [ObservableProperty]
    private DateTime newPublicationDate = DateTime.Now;

    public LibreryViewModels(){
    }

    [RelayCommand]
    protected void AddBook()
    {
        var book = new Book{
            Title = NewTitle,
            Author = NewAuthor,
            PublicationDate = NewPublicationDate

        };

        books.Add(book);

        NewTitle = string.Empty;
        NewAuthor = string.Empty;
        NewPublicationDate = DateTime.Now;

    }
}
