using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TableauChef
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        // Modèle simple pour le menu latéral
        public class MenuItemModel
        {
            public string Nom { get; set; } = string.Empty;
            public Type? PageType { get; set; }   // peut être null si la page n’existe pas encore
        }

        // Commande réutilisable
        public class DelegateCommand : ICommand
        {
            private readonly Action<object?> _execute;
            private readonly Predicate<object?>? _canExecute;

            public DelegateCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
            {
                _execute = execute ?? throw new ArgumentNullException(nameof(execute));
                _canExecute = canExecute;
            }

            public event EventHandler? CanExecuteChanged;
            public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
            public void Execute(object? parameter) => _execute(parameter);
            public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        // -----------------------
        // 🔹 Propriétés liées au XAML
        // -----------------------
        private UserControl? _currentPage;
        public UserControl? CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MenuItemModel> MenuItems { get; } = new();
        public ICommand NavigateCommand { get; }

        // -----------------------
        // 🔹 Constructeur principal
        // -----------------------
        public MainWindow()
        {
            InitializeComponent();

            // 🧭 Remplissage du menu latéral
            MenuItems.Add(new MenuItemModel { Nom = "Dashboard", PageType = SafeGetPageType("DashboardView") });
            MenuItems.Add(new MenuItemModel { Nom = "POS", PageType = SafeGetPageType("PosView") });
            MenuItems.Add(new MenuItemModel { Nom = "Produits", PageType = SafeGetPageType("Produits") });
            MenuItems.Add(new MenuItemModel { Nom = "Inventaires", PageType = SafeGetPageType("Inventaire") });
            MenuItems.Add(new MenuItemModel { Nom = "Point Journalier", PageType = SafeGetPageType("PointJournalier") });
            MenuItems.Add(new MenuItemModel { Nom = "Utilisateurs", PageType = SafeGetPageType("Utilisateurs") });
            MenuItems.Add(new MenuItemModel { Nom = "Paramètres", PageType = SafeGetPageType("Parametres") });
            MenuItems.Add(new MenuItemModel { Nom = "Aide", PageType = SafeGetPageType("Contact") });

            // Commande de navigation
            NavigateCommand = new DelegateCommand(OnNavigate);

            // Page d’accueil
            Type? defaultPage = SafeGetPageType("DashboardView");
            if (defaultPage != null)
                CurrentPage = (UserControl?)Activator.CreateInstance(defaultPage);

            // Définit le contexte de données pour les bindings XAML
            DataContext = this;
        }

        // -----------------------
        // 🔹 Navigation dynamique
        // -----------------------
        private void OnNavigate(object? param)
        {
            if (param is Type pageType)
            {
                try
                {
                    UserControl? pageInstance = (UserControl?)Activator.CreateInstance(pageType);
                    if (pageInstance != null)
                        CurrentPage = pageInstance;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement de la page : {ex.Message}", "Navigation", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // -----------------------
        // 🔹 Méthode utilitaire : recherche d’un type de page sans planter
        // -----------------------
        private static Type? SafeGetPageType(string pageName)
        {
            try
            {
                // Cherche le type complet dans l'assembly courant
                string fullName = $"TableauChef.Views.{pageName}";
                return Type.GetType(fullName)
                       ?? AppDomain.CurrentDomain.GetAssemblies()
                                   .Select(a => a.GetType(fullName))
                                   .FirstOrDefault(t => t != null);
            }
            catch
            {
                return null;
            }
        }


        // -----------------------
        // 🔹 Gestion du PropertyChanged
        // -----------------------
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
