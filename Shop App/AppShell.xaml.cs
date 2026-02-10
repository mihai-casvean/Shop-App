namespace Shop_App
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.UserAddPage), typeof(Views.UserAddPage));
            Routing.RegisterRoute(nameof(Views.RegisterPage), typeof(Views.RegisterPage));
            Routing.RegisterRoute(nameof(Views.ProductAddPage), typeof(Views.ProductAddPage));
        }
    }
}
