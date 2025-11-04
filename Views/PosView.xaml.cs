using System.Windows;
using System.Windows.Controls;

namespace TableauChef.Views
{
    public partial class PosView : UserControl
    {
        public PosView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Récupérer le montant total de la commande
            // Exemple statique pour test : tu peux remplacer par le montant réel depuis ton DataContext
            string montantTotal = "56.40 XOF";

            // Crée et affiche la fenêtre PaiementCommande en passant le montant
            PaiementCommande paiementWindow = new PaiementCommande(montantTotal);
            paiementWindow.Show();
        }
    }
}
