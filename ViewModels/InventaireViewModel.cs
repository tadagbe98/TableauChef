using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace TableauChef.Views
{
    // Classe de l'article
    public class Article : INotifyPropertyChanged
    {
        public string Nom { get; set; } = "";
        public string Categorie { get; set; } = "";
        public double StockPourcentage { get; set; } // 0 à 100
        public string StockText { get; set; } = "";

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    // Classe du mouvement
    public class Mouvement : INotifyPropertyChanged
    {
        public string Article { get; set; } = "";
        public string Action { get; set; } = "";
        public string Par { get; set; } = "";
        public string DateText { get; set; } = "";

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    // Commande simple
    public class InventaireRelayCommand : ICommand
    {
        private readonly Action _execute;
        public InventaireRelayCommand(Action execute) => _execute = execute;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute();
    }

    // ViewModel
    public class InventaireViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Article> Articles { get; set; } = new ObservableCollection<Article>();
        public ObservableCollection<Mouvement> HistoriqueMouvements { get; set; } = new ObservableCollection<Mouvement>();

        public ICommand AjouterArticleCommand { get; }

        public InventaireViewModel()
        {
            // Commande
            AjouterArticleCommand = new InventaireRelayCommand(AjouterArticle);

            // Données factices pour tester l'affichage
            Articles.Add(new Article { Nom = "Produit A", Categorie = "Catégorie 1", StockPourcentage = 75, StockText = "15 pcs" });
            Articles.Add(new Article { Nom = "Produit B", Categorie = "Catégorie 2", StockPourcentage = 50, StockText = "10 pcs" });
            Articles.Add(new Article { Nom = "Produit C", Categorie = "Catégorie 1", StockPourcentage = 25, StockText = "5 pcs" });

            HistoriqueMouvements.Add(new Mouvement { Article = "Produit A", Action = "Ajout", Par = "Admin", DateText = DateTime.Now.ToString("dd/MM/yyyy") });
            HistoriqueMouvements.Add(new Mouvement { Article = "Produit B", Action = "Retrait", Par = "Admin", DateText = DateTime.Now.ToString("dd/MM/yyyy") });
        }

        private void AjouterArticle()
        {
            // Exemple simple : ajoute un article factice
            Articles.Add(new Article
            {
                Nom = $"Produit {Articles.Count + 1}",
                Categorie = "Nouvelle Catégorie",
                StockPourcentage = 10,
                StockText = "2 pcs"
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
