using System.Windows;
using System.Windows.Controls;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class ReportsPage : Page
    {
        private readonly DatabaseService _databaseService;

        public ReportsPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        private void ProductionOrdersReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по производственным заданиям будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void QualityControlReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по контролю качества продукции будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EquipmentLoadReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по загрузке оборудования будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void WorkshopEfficiencyReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по эффективности цехов будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MaterialsStockReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по остаткам материалов будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MaterialsMovementReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по движению ТМЦ будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SalesByPartnerReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по продажам по партнерам будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EmployeeEfficiencyReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчета по эффективности сотрудников будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ConfigurePeriodBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал настройки периода отчетности будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportToExcelBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал экспорта отчетов в Excel будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PrintReportBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал печати отчетов будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}