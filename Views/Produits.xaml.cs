using System.Windows.Controls;
using TableauChef.ViewModels;

namespace TableauChef.Views
{
    public partial class Produits : UserControl
    {
        private readonly ProduitsViewModel _vm;

        public Produits()
        {
            InitializeComponent();

            _vm = new ProduitsViewModel();
            this.DataContext = _vm;
        }
    }
}
