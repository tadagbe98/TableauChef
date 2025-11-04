using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using TableauChef.Models;
using Google.Cloud.Firestore;

namespace TableauChef.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private double totalRevenue;
        public double TotalRevenue
        {
            get => totalRevenue;
            set { totalRevenue = value; OnPropertyChanged(nameof(TotalRevenue)); }
        }

        private int totalClients;
        public int TotalClients
        {
            get => totalClients;
            set { totalClients = value; OnPropertyChanged(nameof(TotalClients)); }
        }

        private int totalOrders;
        public int TotalOrders
        {
            get => totalOrders;
            set { totalOrders = value; OnPropertyChanged(nameof(TotalOrders)); }
        }

        private double netMargin;
        public double NetMargin
        {
            get => netMargin;
            set { netMargin = value; OnPropertyChanged(nameof(NetMargin)); }
        }

        public ObservableCollection<TopProduct> TopSellingProducts { get; set; } = new ObservableCollection<TopProduct>();

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        // Méthode pour charger les données depuis Firestore
        public async Task LoadMetricsAsync(string restaurantName)
        {
            FirestoreDb db = FirestoreDb.Create("VOTRE_PROJECT_ID");

            // Revenu total
            var ordersQuery = db.Collection("orders").WhereEqualTo("restaurantName", restaurantName);
            var ordersSnapshot = await ordersQuery.GetSnapshotAsync();

            double revenue = 0;
            int clientsCount = 0;
            int totalOrders = 0;
            Dictionary<string, int> productSales = new Dictionary<string, int>();

            foreach (var doc in ordersSnapshot.Documents)
            {
                var order = doc.ToDictionary();
                totalOrders++;
                revenue += Convert.ToDouble(order["total"]);

                // Compter les clients uniques
                if (order.ContainsKey("customer") && order["customer"] != null)
                    clientsCount++;

                // Comptabiliser les produits
                if (order.ContainsKey("items"))
                {
                    var items = order["items"] as IEnumerable<object>;
                    if (items != null)
                    {
                        foreach (var itemObj in items)
                        {
                            var item = itemObj as Dictionary<string, object>;
                            if (item != null)
                            {
                                string name = item["name"].ToString();
                                int qty = Convert.ToInt32(item["quantity"]);
                                if (productSales.ContainsKey(name))
                                    productSales[name] += qty;
                                else
                                    productSales[name] = qty;
                            }
                        }
                    }
                }
            }

            TotalRevenue = revenue;
            TotalClients = clientsCount;
            TotalOrders = totalOrders;
            NetMargin = revenue * 0.2; // Exemple : marge 20%

            TopSellingProducts.Clear();
            foreach (var kvp in productSales.OrderByDescending(x => x.Value).Take(5))
            {
                TopSellingProducts.Add(new TopProduct { Name = kvp.Key, SoldQuantity = kvp.Value });
            }
        }
    }
}
