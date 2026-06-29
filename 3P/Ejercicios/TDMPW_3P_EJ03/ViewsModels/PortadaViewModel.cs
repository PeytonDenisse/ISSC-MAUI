using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using TDMPW_3P_EJ03.Models;

namespace TDMPW_3P_EJ03.ViewsModels;

public partial class PortadaViewModel : ObservableObject
{
    [ObservableProperty]
    private Brush _backgroundBrush;

    [ObservableProperty]
    private ObservableCollection<TodoItem> _items;

    public PortadaViewModel(){
        GenerarFondo();
    }

    [RelayCommand]
    private void GenerarFondo(){
        var random = new Random();

        Color color1 = new Color(random.Next(255), random.Next(255), random.Next(255));
        Color color2 = new Color(random.Next(255), random.Next(255), random.Next(255));
        Color color3 = new Color(random.Next(255), random.Next(255), random.Next(255));
        Color color4 = new Color(random.Next(255), random.Next(255), random.Next(255));
        Color color5 = new Color(random.Next(255), random.Next(255), random.Next(255));

        //Crear un nuevo gardiente brush
        BackgroundBrush = new LinearGradientBrush{
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
            GradientStops = {
                new GradientStop{Color = color1, Offset = 0.0f},
                new GradientStop{ Color = color2, Offset = 0.25f},
                new GradientStop{ Color = color3, Offset = 0.50f},
                new GradientStop{ Color = color4, Offset = 0.75f},
                new GradientStop{ Color = color5, Offset = 1.0f}
            }
        };
    }

    [RelayCommand]

    private async void LoadItems(){
        Items = new ObservableCollection<TodoItem>();
        var items = await App.DataBase.GetItemsAsync();
        foreach (var item in items)
            Items.Add(item);
            
    }

    [RelayCommand]
    private async void AddItem()
    {
        var newitem = new TodoItem { Tittle = "Nueva Tarea ", IsCompleted = false };
        await App.DataBase.SaveItemAsync(newitem);
        LoadItems();
    }


}
