using System.Windows;
using MosaicSystem.Core;
using MosaicSystem.Pages;
using MosaicSystem.Services;

namespace MosaicSystem
{
    public partial class MainWindow : Window
    {
        public DatabaseService DatabaseService { get; private set; }
        public NotificationService NotificationService { get; private set; }
        private readonly ProductionCalculator _calculator;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация сервисов
            var connectionString = "Server=DESKTOP-MN18R1C\\SQLEXPRESS;Database=MosaicDB;Trusted_Connection=True;TrustServerCertificate=True;";
            DatabaseService = new DatabaseService(connectionString);
            _calculator = new ProductionCalculator(connectionString);
            NotificationService = new NotificationService(DatabaseService);

            // Загрузка начального контента
            MainContentFrame.Navigate(new HomePage());
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ProductsPage(DatabaseService));
        }

        private void MaterialsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new MaterialsPage(DatabaseService));
        }

        private void ProductionBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ProductionPage(DatabaseService));
        }

        private void EmployeesBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new EmployeesPage(DatabaseService));
        }

        private void PartnersBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new PartnersPage(DatabaseService));
        }

        private void ReportsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ReportsPage(DatabaseService));
        }

        private void CalculatorBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new CalculatorPage(_calculator));
        }
    }
}