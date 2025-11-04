using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TableauChef.Models;
using TableauChef.Helpers;

namespace TableauChef.ViewModels
{
    public class ProduitsViewModel
    {
        public ObservableCollection<Produit> Produits { get; } = new ObservableCollection<Produit>();

        public ICommand ModifierProduitCommand { get; }
        public ICommand SupprimerProduitCommand { get; }
        public ICommand AjouterProduitCommand { get; }

        public ProduitsViewModel()
        {
            // Exemple de données initiales — remplace par Firestore plus tard
            Produits.Add(new Produit { Nom = "Pizza Margherita", Categorie = "Plats Principaux", Stock = 12, Prix = 8500m });
            Produits.Add(new Produit { Nom = "Burger Classique", Categorie = "Plats Principaux", Stock = 20, Prix = 6000m });
            Produits.Add(new Produit { Nom = "Coca-Cola", Categorie = "Boissons", Stock = 50, Prix = 1500m });

            ModifierProduitCommand = new RelayCommand(p => ModifierProduit(p as Produit));
            SupprimerProduitCommand = new RelayCommand(p => SupprimerProduit(p as Produit));
            AjouterProduitCommand = new RelayCommand(p => AjouterProduit());
        }

        private void ModifierProduit(Produit? produit)
        {
            if (produit == null) return;
            // TODO: ouvrir fenêtre d'édition — placeholder simple :
            MessageBox.Show($"Modifier : {produit.Nom}", "Modifier", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SupprimerProduit(Produit? produit)
        {
            if (produit == null) return;
            if (MessageBox.Show($"Supprimer {produit.Nom} ?", "Confirmer", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Produits.Remove(produit);
                // TODO: supprimer aussi dans Firestore
            }
        }

        private void AjouterProduit()
        {
            // TODO: ouvrir fenêtre AjouterProduit
            MessageBox.Show("Ouvrir formulaire d'ajout", "Ajouter", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
