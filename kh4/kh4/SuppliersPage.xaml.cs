using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using MosaicSystem.Models;

namespace MosaicSystem.Pages
{
    public partial class SuppliersPage : Page
    {
        private readonly string _connectionString;
        private int _selectedMaterialId = -1;

        public SuppliersPage(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;
            Loaded += SuppliersPage_Loaded;
        }

        private void SuppliersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT MaterialID, Name FROM Materials ORDER BY Name",
                        connection);

                    DataTable materialsTable = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(materialsTable);
                    }

                    MaterialsComboBox.ItemsSource = materialsTable.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке материалов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MaterialsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsComboBox.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)MaterialsComboBox.SelectedItem;
                _selectedMaterialId = Convert.ToInt32(selectedRow["MaterialID"]);
                LoadSuppliers(_selectedMaterialId);
            }
        }

        private void LoadSuppliers(int materialId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("GetSuppliersForMaterial", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaterialID", materialId);

                    DataTable suppliersTable = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(suppliersTable);
                    }

                    // Преобразование данных для отображения
                    List<SupplierViewModel> suppliers = new List<SupplierViewModel>();
                    foreach (DataRow row in suppliersTable.Rows)
                    {
                        suppliers.Add(new SupplierViewModel
                        {
                            SupplierName = row["SupplierName"].ToString(),
                            UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                            Status = Convert.ToBoolean(row["IsActive"]) ? "Активен" : "Неактивен"
                        });
                    }

                    SuppliersDataGrid.ItemsSource = suppliers;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставщиков: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterialId > 0)
            {
                LoadSuppliers(_selectedMaterialId);
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите материал для просмотра поставщиков.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Невозможно вернуться назад.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}