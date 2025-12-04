using System;
using System.Windows;
using MosaicSystem.Services;

namespace MosaicSystem.Services
{
    public class NotificationService
    {
        private readonly DatabaseService _databaseService;

        public NotificationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            CheckLowStockMaterials();
            CheckPrepaymentDeadlines();
        }

        public void CheckLowStockMaterials()
        {
            var lowStockMaterials = _databaseService.GetLowStockMaterials();

            if (lowStockMaterials.Rows.Count > 0)
            {
                string message = $"Внимание! Низкие остатки материалов:\n";
                foreach (System.Data.DataRow row in lowStockMaterials.Rows)
                {
                    string materialName = row["Name"].ToString();
                    decimal currentStock = Convert.ToDecimal(row["CurrentStock"]);
                    decimal minStock = Convert.ToDecimal(row["MinStockLevel"]);
                    message += $"- {materialName}: {currentStock} (минимум: {minStock})\n";
                }

                MessageBox.Show(message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        public void CheckPrepaymentDeadlines()
        {
            // Проверка приближающихся сроков предоплаты
            var query = @"
                SELECT o.OrderID, p.CompanyName, o.PrepaymentAmount, o.OrderDate
                FROM Orders o
                INNER JOIN Partners p ON o.PartnerID = p.PartnerID
                WHERE o.Status = 'Created' 
                  AND DATEDIFF(day, o.OrderDate, GETDATE()) >= 2
                  AND DATEDIFF(day, o.OrderDate, GETDATE()) < 3";

            var orders = _databaseService.ExecuteQuery(query);

            if (orders.Rows.Count > 0)
            {
                string message = $"Внимание! Истекают сроки предоплаты для заказов:\n";
               

                MessageBox.Show(message, "Предупреждение о предоплате", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}