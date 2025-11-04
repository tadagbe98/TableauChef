using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace TableauChef.Views
{
    public partial class PostPaiement : Window
    {
        public PostPaiement(string montant)
        {
            InitializeComponent();
            MontantTexte.Text = $"Montant payé : {montant}";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void PrintRecuClient_Click(object sender, RoutedEventArgs e)
        {
            var recu = new RecuClient(); // ton UserControl RecuClient
            ImprimerControl(recu, "Reçu Client");
        }

        private void PrintTicketCuisine_Click(object sender, RoutedEventArgs e)
        {
            var ticket = new TicketCuisineControl();
            ImprimerControl(ticket, "Ticket Cuisine");
        }

        private void NouvelleCommande_Click(object sender, RoutedEventArgs e)
        {
            // Parcourt toutes les fenêtres ouvertes
            foreach (Window window in Application.Current.Windows)
            {
                if (window is PosView) // si c'est la fenêtre POS
                {
                    window.Activate(); // la ramène au premier plan
                    break;
                }
            }

            // Ferme la fenêtre actuelle PostPaiement
            this.Close();
        }



        private void ImprimerControl(UserControl control, string description)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                control.Measure(new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight));
                control.Arrange(new Rect(new Point(0, 0), control.DesiredSize));
                printDialog.PrintVisual(control, description);
            }
        }
    }
}
