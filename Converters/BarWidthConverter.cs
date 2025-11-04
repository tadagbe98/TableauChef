using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows; // Nécessaire pour le type DependencyProperty/ActualWidth, souvent implicite mais bon à inclure

namespace TableauChef.Converters
{
    // Important : Implémente IMultiValueConverter car il était dans un MultiBinding
    public class BarWidthConverter : IMultiValueConverter
    {
        // Cette méthode prend un tableau de valeurs (values) et retourne une seule valeur (la largeur)
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // Les valeurs attendues sont : 
            // values[0] = La valeur relative (ex: "95" pour 95% - Vient d'un <Binding Source="X"/> qui est une chaîne)
            // values[1] = La largeur maximale du conteneur (ActualWidth - Vient d'un <Binding Path="ActualWidth"/> qui est un double)

            // Vérification de base
            if (values.Length < 2) return 0.0;

            // 1. Tente de récupérer la valeur relative (qui est un STRING en XAML)
            if (!(values[0] is string relativeValueStr) || !double.TryParse(relativeValueStr, out double relativeValue))
            {
                // Si la première valeur n'est pas une chaîne ou ne peut pas être convertie en double
                return 0.0;
            }

            // 2. Tente de récupérer la largeur du conteneur (qui est un DOUBLE)
            // L'ActualWidth peut parfois être UnsetValue ou null au moment du rendu initial
            if (values[1] == DependencyProperty.UnsetValue || !(values[1] is double containerWidth))
            {
                return 0.0;
            }

            // Si la largeur du conteneur est négative ou nulle, retourne zéro pour éviter les erreurs
            if (containerWidth <= 0) return 0.0;

            // 3. Calcul de la largeur

            // On suppose que relativeValue représente un pourcentage (ex: 95) et que containerWidth est la base (100%).
            double finalWidth = (relativeValue / 100.0) * containerWidth;

            // Retourne la largeur calculée
            return finalWidth;
        }

        // Obligatoire, mais souvent non utilisé dans les bindings à sens unique
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}