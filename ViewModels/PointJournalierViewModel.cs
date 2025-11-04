// File: PointJournalierViewModel.cs
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows; 

namespace TableauChef.Views
{
    // Modèle pour l'historique (Journal)
    public class Journal
    {
        // Propriétés de l'historique (laissées vides car la liste est vide dans l'image)
    }

    // Commande simple (RelayCommand) - Réutilisée de l'exemple précédent
    public class RelayCommand : ICommand
    {
        // ... (Définition complète du RelayCommand comme dans les exemples précédents)
        private readonly Action _execute;
        public RelayCommand(Action execute) => _execute = execute;
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute?.Invoke();
    }
    
    public class PointJournalierViewModel
    {
        // Propriété pour le champ de saisie
        public string FondsInitial { get; set; }

        // Collection pour l'historique (vide par défaut)
        public ObservableCollection<Journal> Journaux { get; set; }
        
        public ICommand OuvrirCaisseCommand { get; }

        public PointJournalierViewModel()
        {
            Journaux = new ObservableCollection<Journal>(); // Vide, comme dans l'image
            OuvrirCaisseCommand = new RelayCommand(OnOuvrirCaisse);
        }

        private void OnOuvrirCaisse()
        {
            MessageBox.Show($"Ouverture de caisse demandée avec un fonds initial de : {FondsInitial ?? "0"} XOF.");
            // Implémenter ici la logique d'enregistrement et d'ouverture de caisse.
        }
    }
}