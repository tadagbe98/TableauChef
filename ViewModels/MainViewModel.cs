// File: MainViewModel.cs (Placer dans le namespace principal, ex: TableauChef)
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;
using TableauChef.Views; // Assurez-vous d'importer le namespace de vos pages


namespace TableauChef
{
    // Utilisation des mêmes classes de base pour la cohérence
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        public RelayCommand(Action execute) => _execute = execute;
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute?.Invoke();
    }

    // Modèle pour chaque élément de menu
    public class MenuItem : ObservableObject
    {
        public string Icone { get; set; } // Pour une icône ou un symbole
        public string Nom { get; set; }
        public Type PageType { get; set; } // Le type de la Page à afficher
    }

    // ==================================================================
    // Le ViewModel Principal (MainViewModel)
    // ==================================================================
    public class MainViewModel : ObservableObject
    {
        private Page _currentPage;

        public ObservableCollection<MenuItem> MenuItems { get; set; }
        public ICommand NavigateCommand { get; }

        public Page CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            // Définir la liste des menus (alignée horizontalement)
            MenuItems = new ObservableCollection<MenuItem>
            {
                new MenuItem { Icone = "🏠", Nom = "Tableau de bord", PageType = typeof(Produits) }, // Placeholder pour TdB
                new MenuItem { Icone = "🧾", Nom = "Commandes", PageType = typeof(Produits) }, // Placeholder
                new MenuItem { Icone = "📦", Nom = "Produits", PageType = typeof(Produits) },
                new MenuItem { Icone = "📊", Nom = "Inventaire", PageType = typeof(Inventaire) },
                new MenuItem { Icone = "📈", Nom = "Rapports", PageType = typeof(Produits) }, // Placeholder
                new MenuItem { Icone = "💵", Nom = "Point Journalier", PageType = typeof(PointJournalier) },
                new MenuItem { Icone = "👤", Nom = "Utilisateurs", PageType = typeof(Utilisateurs) },
            };

            NavigateCommand = new RelayCommand(OnNavigate);

            // Définir la page d'accueil par défaut
            CurrentPage = (Page)Activator.CreateInstance(typeof(Produits));
        }

        private void OnNavigate()
        {
            // Logique de navigation (appelée par les boutons dans la barre horizontale)
            if (Application.Current.MainWindow.FindName("MainFrame") is Frame frame)
            {
                if (frame.Tag is Type targetType)
                {
                    frame.Navigate(Activator.CreateInstance(targetType));
                }
            }
        }

        // Méthode pour naviguer via le command
        private void OnNavigate(object parameter)
        {
            if (parameter is Type targetType)
            {
                // Crée une nouvelle instance de la page et la définit comme page actuelle
                CurrentPage = (Page)Activator.CreateInstance(targetType);
            }
        }
    }
}