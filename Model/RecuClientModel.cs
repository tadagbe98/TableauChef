using System;
using System.Collections.Generic;

namespace TableauChef.Models
{
    public class RecuClientModel
    {
        public string RestaurantName { get; set; } = "DryoChap";
        public string LogoPath { get; set; } = "pack://application:,,,/Assets/logo.png";
        public string CommandeNumero { get; set; } = "Commande #480";
        public string DateCommande { get; set; } = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        public List<ArticleRecu> Articles { get; set; } = new();
        public string SousTotalTexte { get; set; } = "Sous-total: 41.00 XOF";
        public string TvaTexte { get; set; } = "TVA (20%): 8.20 XOF";
        public string TotalTexte { get; set; } = "Total: 49.20 XOF";
        public string ModePaiement { get; set; } = "Payé en Espèces";
    }

    public class ArticleRecu
    {
        public string Nom { get; set; }
        public int Quantite { get; set; }
        public double Prix { get; set; }
    }
}
