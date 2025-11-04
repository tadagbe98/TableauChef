using System;

namespace TableauChef.Models
{
    public class Produit
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nom { get; set; } = string.Empty;
        public string Categorie { get; set; } = string.Empty;
        public int Stock { get; set; } = 0;
        public decimal Prix { get; set; } = 0m;
        public string ImageUrl { get; set; } = string.Empty;
        public string NotesRecette { get; set; } = string.Empty;

        // Propriétés utilitaires pour l'affichage dans le XAML
        public string StockText => $"{Stock} en stock";
        public string PrixText => $"{Prix:N2} XOF";
    }
}
