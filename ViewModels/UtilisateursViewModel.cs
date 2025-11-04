namespace TableauChef.ViewModels
{
    public class UtilisateursViewModel
    {
        public System.Collections.ObjectModel.ObservableCollection<string> Utilisateurs { get; set; }

        public UtilisateursViewModel()
        {
            Utilisateurs = new System.Collections.ObjectModel.ObservableCollection<string>
            {
                "Alice", "Bob"
            };
        }
    }
}
