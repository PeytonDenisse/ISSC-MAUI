using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TDMPW_3P_P01.Models;


namespace TDMPW_3P_P01.ViewModels
{
    public partial class MoviesViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Movie> movies = new ObservableCollection<Movie>();

        [ObservableProperty] 
        private string newTitle;

        [ObservableProperty]
        private string newDirector;

        [ObservableProperty]
        private DateTime newReleaseDate = DateTime.Now;

        [ObservableProperty]
        private string newGenre;  

        public MoviesViewModel()
        {
        }

        [RelayCommand]
        protected void AddMovie()
        {
            var movie = new Movie
            {
                Title = NewTitle,
                Director = NewDirector,
                ReleaseDate = NewReleaseDate,
                Genre = NewGenre
            };

            movies.Add(movie);
            OrderMoviesByDate(); 

            NewTitle = string.Empty;
            NewDirector = string.Empty;
            NewReleaseDate = DateTime.Now;
            NewGenre = string.Empty;
        }

        [RelayCommand]
        protected void DeleteMovie(Movie movie)
        {
            Movies.Remove(movie);
        }

        private void OrderMoviesByDate()
        {
            var orderedMovies = Movies.OrderBy(m => m.ReleaseDate).ToList();
            Movies.Clear();
            foreach (var movie in orderedMovies)
            {
                Movies.Add(movie);
            }
        }
    }
}
