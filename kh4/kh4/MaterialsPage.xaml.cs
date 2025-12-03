using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class MaterialsPage : Page
    {
        private readonly DatabaseService _databaseService;
        private DataRowView _selectedMaterial;

        public MaterialsPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            Loaded += MaterialsPage_Loaded;
        }

        private void MaterialsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                var materialsTable = _databaseService.GetMaterials();
                MaterialsDataGrid.ItemsSource = materialsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке материалов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MaterialsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsDataGrid.SelectedItem != null)
            {
                _selectedMaterial = (DataRowView)MaterialsDataGrid.SelectedItem;
            }
        }

        private void ReceiptBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null)
            {
                MessageBox.Show("Пожалуйста, выберите материал для поступления на склад.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var materialName = _selectedMaterial["Name"].ToString();
            var window = new Window
            {
                Title = $"Поступление материала: {materialName}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Поступление материала: {materialName}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для поступления материала
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 1, "Дата поступления:", out DatePicker datePicker);
            AddFormRow(formGrid, 2, "Поставщик:", out ComboBox supplierComboBox);
            AddFormRow(formGrid, 3, "Стоимость за ед.:", out TextBox priceTextBox);

            quantityTextBox.Text = "100";
            datePicker.SelectedDate = DateTime.Today;
            priceTextBox.Text = _selectedMaterial["UnitCost"].ToString();

            // Загрузка поставщиков
            LoadSuppliers(supplierComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Сохранить",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            saveButton.Click += (s, ev) => ProcessMaterialReceipt(_selectedMaterial, quantityTextBox, datePicker, supplierComboBox, priceTextBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 4);

            window.Content = grid;
            window.ShowDialog();
        }

        private void WriteoffBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null)
            {
                MessageBox.Show("Пожалуйста, выберите материал для списания.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var materialName = _selectedMaterial["Name"].ToString();
            var window = new Window
            {
                Title = $"Списание материала: {materialName}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Списание материала: {materialName}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для списания материала
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 1, "Дата списания:", out DatePicker datePicker);
            AddFormRow(formGrid, 2, "Производственный заказ:", out ComboBox orderComboBox);
            AddFormRow(formGrid, 3, "Цех:", out TextBox workshopTextBox);
            AddFormRow(formGrid, 4, "Комментарий:", out TextBox commentTextBox, isMultiline: true);

            quantityTextBox.Text = "10";
            datePicker.SelectedDate = DateTime.Today;
            workshopTextBox.Text = "1";

            // Загрузка производственных заказов
            LoadProductionOrders(orderComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Списать",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            saveButton.Click += (s, ev) => ProcessMaterialWriteoff(_selectedMaterial, quantityTextBox, datePicker, orderComboBox, workshopTextBox, commentTextBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 5);

            window.Content = grid;
            window.ShowDialog();
        }

        private void ReservationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null)
            {
                MessageBox.Show("Пожалуйста, выберите материал для резервирования.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var materialName = _selectedMaterial["Name"].ToString();
            var window = new Window
            {
                Title = $"Резервирование материала: {materialName}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Резервирование материала: {materialName}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для резервирования материала
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 1, "Дата резервирования:", out DatePicker datePicker);
            AddFormRow(formGrid, 2, "Производственный заказ:", out ComboBox orderComboBox);
            AddFormRow(formGrid, 3, "Цех:", out TextBox workshopTextBox);
            AddFormRow(formGrid, 4, "Комментарий:", out TextBox commentTextBox, isMultiline: true);

            quantityTextBox.Text = "50";
            datePicker.SelectedDate = DateTime.Today;
            workshopTextBox.Text = "1";

            // Загрузка производственных заказов
            LoadProductionOrders(orderComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Зарезервировать",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            saveButton.Click += (s, ev) => ProcessMaterialReservation(_selectedMaterial, quantityTextBox, datePicker, orderComboBox, workshopTextBox, commentTextBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 5);

            window.Content = grid;
            window.ShowDialog();
        }

        private void ProductReceiptBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null)
            {
                MessageBox.Show("Пожалуйста, выберите материал для поступления продукции.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var materialName = _selectedMaterial["Name"].ToString();
            var window = new Window
            {
                Title = $"Поступление готовой продукции",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Поступление готовой продукции",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для поступления продукции
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Продукция:", out ComboBox productComboBox);
            AddFormRow(formGrid, 1, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 2, "Дата поступления:", out DatePicker datePicker);
            AddFormRow(formGrid, 3, "Производственный заказ:", out ComboBox orderComboBox);
            AddFormRow(formGrid, 4, "Комментарий:", out TextBox commentTextBox, isMultiline: true);

            quantityTextBox.Text = "100";
            datePicker.SelectedDate = DateTime.Today;

            // Загрузка продукции и производственных заказов
            LoadProducts(productComboBox);
            LoadProductionOrders(orderComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Сохранить",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            saveButton.Click += (s, ev) => ProcessProductReceipt(productComboBox, quantityTextBox, datePicker, orderComboBox, commentTextBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 5);

            window.Content = grid;
            window.ShowDialog();
        }

        private void ReportsBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Отчеты по остаткам и движению ТМЦ",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = "Отчеты по остаткам и движению ТМЦ",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Таблица с остатками материалов
            var stockGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 200
            };

            stockGrid.Columns.Add(new DataGridTextColumn { Header = "Материал", Binding = new System.Windows.Data.Binding("Name") });
            stockGrid.Columns.Add(new DataGridTextColumn { Header = "Текущий остаток", Binding = new System.Windows.Data.Binding("CurrentStock") });
            stockGrid.Columns.Add(new DataGridTextColumn { Header = "Минимальный остаток", Binding = new System.Windows.Data.Binding("MinStockLevel") });
            stockGrid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new System.Windows.Data.Binding("Status") });

            // Добавляем тестовые данные
            var stockItems = new System.Collections.ObjectModel.ObservableCollection<StockItem>
            {
                new StockItem { Name = "Глина керамическая", CurrentStock = "500 кг", MinStockLevel = "100 кг", Status = "Достаточно" },
                new StockItem { Name = "Глазурь белая", CurrentStock = "100 л", MinStockLevel = "20 л", Status = "Достаточно" },
                new StockItem { Name = "Керамический пигмент", CurrentStock = "30 кг", MinStockLevel = "5 кг", Status = "Достаточно" }
            };

            stockGrid.ItemsSource = stockItems;

            // Таблица с движением материалов
            var movementGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 200
            };

            movementGrid.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new System.Windows.Data.Binding("Date") });
            movementGrid.Columns.Add(new DataGridTextColumn { Header = "Материал", Binding = new System.Windows.Data.Binding("Material") });
            movementGrid.Columns.Add(new DataGridTextColumn { Header = "Операция", Binding = new System.Windows.Data.Binding("Operation") });
            movementGrid.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new System.Windows.Data.Binding("Quantity") });

            // Добавляем тестовые данные
            var movementItems = new System.Collections.ObjectModel.ObservableCollection<MovementItem>
            {
                new MovementItem { Date = "01.12.2025", Material = "Глина керамическая", Operation = "Поступление", Quantity = "+100 кг" },
                new MovementItem { Date = "02.12.2025", Material = "Глазурь белая", Operation = "Списание", Quantity = "-50 л" },
                new MovementItem { Date = "03.12.2025", Material = "Керамический пигмент", Operation = "Поступление", Quantity = "+10 кг" }
            };

            movementGrid.ItemsSource = movementItems;

            // Кнопка экспорта
            var exportButton = new Button
            {
                Content = "Экспорт в Excel",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            exportButton.Click += (s, ev) => ExportToExcel();

            grid.Children.Add(header);
            grid.Children.Add(stockGrid);
            grid.Children.Add(movementGrid);
            grid.Children.Add(exportButton);
            Grid.SetRow(movementGrid, 1);
            Grid.SetRow(exportButton, 2);

            window.Content = grid;
            window.ShowDialog();
        }

        private void AddFormRow(Grid grid, int row, string labelText, out TextBox textBox, bool isMultiline = false)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            textBox = new TextBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            if (isMultiline)
            {
                textBox.Height = 60;
                textBox.AcceptsReturn = true;
                textBox.TextWrapping = TextWrapping.Wrap;
            }

            Grid.SetRow(textBox, row);
            Grid.SetColumn(textBox, 1);
            grid.Children.Add(textBox);
        }

        private void AddFormRow(Grid grid, int row, string labelText, out ComboBox comboBox)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            comboBox = new ComboBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            Grid.SetRow(comboBox, row);
            Grid.SetColumn(comboBox, 1);
            grid.Children.Add(comboBox);
        }

        private void AddFormRow(Grid grid, int row, string labelText, out DatePicker datePicker)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            datePicker = new DatePicker { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            Grid.SetRow(datePicker, row);
            Grid.SetColumn(datePicker, 1);
            grid.Children.Add(datePicker);
        }

        private void LoadSuppliers(ComboBox comboBox)
        {
            try
            {
                var suppliersTable = _databaseService.GetSuppliersForMaterial(Convert.ToInt32(_selectedMaterial["MaterialID"]));
                comboBox.ItemsSource = suppliersTable.DefaultView;
                comboBox.DisplayMemberPath = "SupplierName";
                comboBox.SelectedValuePath = "SupplierID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставщиков: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductionOrders(ComboBox comboBox)
        {
            try
            {
                var ordersTable = _databaseService.ExecuteQuery(@"
                    SELECT OrderID, CompanyName 
                    FROM Orders o
                    INNER JOIN Partners p ON o.PartnerID = p.PartnerID
                    WHERE o.Status IN ('Created', 'Prepaid', 'InProduction')
                    ORDER BY o.OrderDate DESC");

                comboBox.ItemsSource = ordersTable.DefaultView;
                comboBox.DisplayMemberPath = "CompanyName";
                comboBox.SelectedValuePath = "OrderID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке производственных заказов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts(ComboBox comboBox)
        {
            try
            {
                var productsTable = _databaseService.GetProducts();
                comboBox.ItemsSource = productsTable.DefaultView;
                comboBox.DisplayMemberPath = "Name";
                comboBox.SelectedValuePath = "ProductID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке продукции: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessMaterialReceipt(DataRowView material, TextBox quantityTextBox, DatePicker datePicker, ComboBox supplierComboBox, TextBox priceTextBox, Window window)
        {
            try
            {
                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!datePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату поступления.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (supplierComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите поставщика.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!decimal.TryParse(priceTextBox.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректную стоимость.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем поступление материала в БД
                var materialId = Convert.ToInt32(material["MaterialID"]);
                var supplierId = Convert.ToInt32(((DataRowView)supplierComboBox.SelectedItem)["SupplierID"]);

                var parameters = new[]
                {
                    new SqlParameter("@MaterialID", materialId),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@OperationDate", datePicker.SelectedDate.Value),
                    new SqlParameter("@ResponsibleUserID", 1), // ID текущего пользователя
                    new SqlParameter("@UnitPrice", price),
                    new SqlParameter("@Notes", "Поступление материалов")
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO InventoryOperations (MaterialID, OperationType, Quantity, OperationDate, ResponsibleUserID, UnitPrice, Notes)
                    VALUES (@MaterialID, 'Receipt', @Quantity, @OperationDate, @ResponsibleUserID, @UnitPrice, @Notes)", parameters);

                // Обновляем остаток материала
                _databaseService.UpdateMaterialStock(materialId, quantity);

                MessageBox.Show("Материал успешно поступил на склад.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поступлении материала: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessMaterialWriteoff(DataRowView material, TextBox quantityTextBox, DatePicker datePicker, ComboBox orderComboBox, TextBox workshopTextBox, TextBox commentTextBox, Window window)
        {
            try
            {
                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!datePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату списания.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (orderComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите производственный заказ.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(workshopTextBox.Text, out int workshop) || workshop <= 0)
                {
                    MessageBox.Show("Пожалуйста, укажите корректный номер цеха.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем остаток материала
                var materialId = Convert.ToInt32(material["MaterialID"]);
                var currentStock = Convert.ToDecimal(material["CurrentStock"]);

                if (quantity > currentStock)
                {
                    MessageBox.Show($"Недостаточно материала на складе. Доступно: {currentStock}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем списание материала в БД
                var orderId = Convert.ToInt32(((DataRowView)orderComboBox.SelectedItem)["OrderID"]);

                var parameters = new[]
                {
                    new SqlParameter("@MaterialID", materialId),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@OperationDate", datePicker.SelectedDate.Value),
                    new SqlParameter("@ResponsibleUserID", 1), // ID текущего пользователя
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@Notes", commentTextBox.Text)
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO InventoryOperations (MaterialID, OperationType, Quantity, OperationDate, ResponsibleUserID, OrderID, Notes)
                    VALUES (@MaterialID, 'Write-off', @Quantity, @OperationDate, @ResponsibleUserID, @OrderID, @Notes)", parameters);

                // Обновляем остаток материала
                _databaseService.UpdateMaterialStock(materialId, -quantity);

                MessageBox.Show("Материал успешно списан в производство.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при списании материала: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessMaterialReservation(DataRowView material, TextBox quantityTextBox, DatePicker datePicker, ComboBox orderComboBox, TextBox workshopTextBox, TextBox commentTextBox, Window window)
        {
            try
            {
                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!datePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату резервирования.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (orderComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите производственный заказ.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(workshopTextBox.Text, out int workshop) || workshop <= 0)
                {
                    MessageBox.Show("Пожалуйста, укажите корректный номер цеха.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем остаток материала
                var materialId = Convert.ToInt32(material["MaterialID"]);
                var currentStock = Convert.ToDecimal(material["CurrentStock"]);

                if (quantity > currentStock)
                {
                    MessageBox.Show($"Недостаточно материала на складе. Доступно: {currentStock}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем резервирование материала в БД
                var orderId = Convert.ToInt32(((DataRowView)orderComboBox.SelectedItem)["OrderID"]);

                var parameters = new[]
                {
                    new SqlParameter("@MaterialID", materialId),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@OperationDate", datePicker.SelectedDate.Value),
                    new SqlParameter("@ResponsibleUserID", 1), // ID текущего пользователя
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@Notes", commentTextBox.Text)
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO InventoryOperations (MaterialID, OperationType, Quantity, OperationDate, ResponsibleUserID, OrderID, Notes)
                    VALUES (@MaterialID, 'Reserve', @Quantity, @OperationDate, @ResponsibleUserID, @OrderID, @Notes)", parameters);

                // Обновляем остаток материала (только в отчетах, фактически не уменьшаем)
                // В реальном приложении здесь будет логика резервирования

                MessageBox.Show("Материал успешно зарезервирован для производства.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при резервировании материала: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProcessProductReceipt(ComboBox productComboBox, TextBox quantityTextBox, DatePicker datePicker, ComboBox orderComboBox, TextBox commentTextBox, Window window)
        {
            try
            {
                if (productComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите продукцию.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!datePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату поступления.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (orderComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите производственный заказ.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем поступление продукции в БД
                var productId = Convert.ToInt32(((DataRowView)productComboBox.SelectedItem)["ProductID"]);
                var orderId = Convert.ToInt32(((DataRowView)orderComboBox.SelectedItem)["OrderID"]);

                var parameters = new[]
                {
                    new SqlParameter("@ProductID", productId),
                    new SqlParameter("@Quantity", quantity),
                    new SqlParameter("@OperationDate", datePicker.SelectedDate.Value),
                    new SqlParameter("@ResponsibleUserID", 1), // ID текущего пользователя
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@Notes", commentTextBox.Text)
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO InventoryOperations (ProductID, OperationType, Quantity, OperationDate, ResponsibleUserID, OrderID, Notes)
                    VALUES (@ProductID, 'Receipt', @Quantity, @OperationDate, @ResponsibleUserID, @OrderID, @Notes)", parameters);

                MessageBox.Show("Готовая продукция успешно поступила на склад.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поступлении продукции: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToExcel()
        {
            MessageBox.Show("Функционал экспорта в Excel будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private class StockItem
        {
            public string Name { get; set; }
            public string CurrentStock { get; set; }
            public string MinStockLevel { get; set; }
            public string Status { get; set; }
        }

        private class MovementItem
        {
            public string Date { get; set; }
            public string Material { get; set; }
            public string Operation { get; set; }
            public string Quantity { get; set; }
        }
    }
}