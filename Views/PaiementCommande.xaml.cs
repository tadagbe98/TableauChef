using System.Windows;

namespace TableauChef.Views
{
    public partial class PaiementCommande : Window
    {
        public PaiementCommande(string montantTotal)
        {
            InitializeComponent();
            TxtMontant.Text = $"Montant : {montantTotal}";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Espèces_Click(object sender, RoutedEventArgs e)
        {
            string montant = TxtMontant.Text.Replace("Montant : ", "");
            MessageBox.Show("Paiement en espèces confirmé ✅");

            OpenPostPaiement(montant);
        }

        private void Carte_Click(object sender, RoutedEventArgs e)
        {
            string montant = TxtMontant.Text.Replace("Montant : ", "");
            MessageBox.Show("Paiement par carte confirmé ✅");

            OpenPostPaiement(montant);
        }

        private void Mobile_Click(object sender, RoutedEventArgs e)
        {
            string montant = TxtMontant.Text.Replace("Montant : ", "");
            MessageBox.Show("Paiement Mobile Money confirmé ✅");

            OpenPostPaiement(montant);
        }

        private void OpenPostPaiement(string montant)
        {
            // Ouvrir la fenêtre PostPaiement avec le montant
            PostPaiement postPaiementWindow = new PostPaiement(montant);
            postPaiementWindow.Show();

            // Fermer la fenêtre de paiement
            this.Close();
        }
    }
}
