using System;
using Microsoft.Data.SqlClient;

namespace MosaicSystem.Core
{
    public class ProductionCalculator
    {
        private readonly string _connectionString;

        public ProductionCalculator(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Рассчитывает количество продукции, получаемой из сырья с учетом потерь
        /// </summary>
        /// <param name="productId">Идентификатор типа продукции</param>
        /// <param name="materialId">Идентификатор типа материала</param>
        /// <param name="rawMaterialAmount">Количество используемого сырья</param>
        /// <param name="param1">Первый параметр продукции</param>
        /// <param name="param2">Второй параметр продукции</param>
        /// <returns>Количество получаемой продукции или -1 при ошибке</returns>
        public int CalculateProductQuantity(
            int productId,
            int materialId,
            int rawMaterialAmount,
            double param1,
            double param2)
        {
            try
            {
                // Проверка входных параметров
                if (productId <= 0 || materialId <= 0 || rawMaterialAmount < 0 ||
                    param1 <= 0 || param2 <= 0)
                {
                    return -1;
                }

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Получение данных о продукции
                    SqlCommand productCmd = new SqlCommand(
                        "SELECT ProductCoefficient FROM Products WHERE ProductID = @ProductId",
                        connection);
                    productCmd.Parameters.AddWithValue("@ProductId", productId);

                    object productResult = productCmd.ExecuteScalar();
                    if (productResult == null || productResult == DBNull.Value)
                    {
                        return -1;
                    }

                    double productCoefficient = Convert.ToDouble(productResult);

                    // Получение данных о материале
                    SqlCommand materialCmd = new SqlCommand(
                        "SELECT LossPercent FROM Materials WHERE MaterialID = @MaterialId",
                        connection);
                    materialCmd.Parameters.AddWithValue("@MaterialId", materialId);

                    object materialResult = materialCmd.ExecuteScalar();
                    if (materialResult == null || materialResult == DBNull.Value)
                    {
                        return -1;
                    }

                    double lossPercent = Convert.ToDouble(materialResult);

                    // Расчет количества продукции
                    double baseMaterialPerUnit = param1 * param2 * productCoefficient;
                    double effectiveMaterialPerUnit = baseMaterialPerUnit * (1 + lossPercent / 100.0);

                    if (effectiveMaterialPerUnit <= 0 || double.IsInfinity(effectiveMaterialPerUnit) || double.IsNaN(effectiveMaterialPerUnit))
                    {
                        return -1;
                    }

                    int productQuantity = (int)(rawMaterialAmount / effectiveMaterialPerUnit);
                    return productQuantity;
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}