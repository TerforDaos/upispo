using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class ProductsPage : Page
    {
        private readonly DatabaseService _databaseService;
        private DataRowView _selectedProduct;

        public ProductsPage()
        {
            InitializeComponent();
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                _databaseService = mainWindow.DatabaseService;
            }
            else
            {
                var connectionString = "Server=DESKTOP-MN18R1C\\SQLEXPRESS;Database=MosaicDB;Trusted_Connection=True;TrustServerCertificate=True;";
                _databaseService = new DatabaseService(connectionString);
            }
            Loaded += ProductsPage_Loaded;
        }

        public ProductsPage(DatabaseService databaseService) : this()
        {
            _databaseService = databaseService;
        }

        private void ProductsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var productsTable = _databaseService.GetProducts();

                // Добавляем вычисляемые столбцы для отображения
                productsTable.Columns.Add("PackageSize", typeof(string));
                productsTable.Columns.Add("WeightInfo", typeof(string));

                foreach (DataRow row in productsTable.Rows)
                {
                    decimal l = Convert.ToDecimal(row["PackageSizeL"]);
                    decimal w = Convert.ToDecimal(row["PackageSizeW"]);
                    decimal h = Convert.ToDecimal(row["PackageSizeH"]);
                    decimal weightWithout = Convert.ToDecimal(row["WeightWithoutPackage"]);
                    decimal weightWith = Convert.ToDecimal(row["WeightWithPackage"]);

                    row["PackageSize"] = $"{l}×{w}×{h} см";
                    row["WeightInfo"] = $"{weightWithout} / {weightWith} кг";
                }

                ProductsDataGrid.ItemsSource = productsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке продукции: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem != null)
            {
                _selectedProduct = (DataRowView)ProductsDataGrid.SelectedItem;
            }
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            var addProductWindow = new AddProductWindow(_databaseService);
            addProductWindow.ShowDialog();
            LoadProducts();
        }

        private void EditProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Пожалуйста, выберите продукт для редактирования.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var editProductWindow = new AddProductWindow(_databaseService, _selectedProduct.Row);
            editProductWindow.ShowDialog();
            LoadProducts();
        }

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Пожалуйста, выберите продукт для удаления.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Вы уверены, что хотите удалить продукт \"{_selectedProduct["Name"]}\"?",
                                "Подтверждение удаления", MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    int productId = Convert.ToInt32(_selectedProduct["ProductID"]);

                    var parameters = new[] { new SqlParameter("@ProductID", productId) };
                    _databaseService.ExecuteNonQuery(
                        "DELETE FROM Products WHERE ProductID = @ProductID",
                        parameters);

                    MessageBox.Show("Продукт успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении продукта: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CertificatesBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Пожалуйста, выберите продукт для просмотра сертификатов.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var certificatePath = _selectedProduct["QualityCertificatePath"] as string;
            var standardNumber = _selectedProduct["StandardNumber"] as string;

            if (string.IsNullOrWhiteSpace(certificatePath))
            {
                MessageBox.Show("Для данного продукта сертификат качества не загружен.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = $"Сертификат качества для {_selectedProduct["Name"]}",
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Сертификат качества для \"{_selectedProduct["Name"]}\"",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var content = new TextBlock
            {
                Text = $"Стандарт: {standardNumber}\n\nПуть к сертификату:\n{certificatePath}",
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 40, 0, 0)
            };

            var button = new Button
            {
                Content = "Закрыть",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            button.Click += (s, ev) => window.Close();

            grid.Children.Add(header);
            grid.Children.Add(content);
            grid.Children.Add(button);
            Grid.SetRow(button, 1);

            window.Content = grid;
            window.ShowDialog();
        }

        private void PriceHistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Пожалуйста, выберите продукт для просмотра истории цен.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var productId = Convert.ToInt32(_selectedProduct["ProductID"]);
            var productName = _selectedProduct["Name"].ToString();

            var window = new Window
            {
                Title = $"История цен для {productName}",
                Width = 700,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"История изменения цен на продукцию \"{productName}\"",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Заглушка для истории цен (в реальном приложении здесь должна быть таблица с историей)
            var historyGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 300
            };

            historyGrid.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new System.Windows.Data.Binding("Date") });
            historyGrid.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new System.Windows.Data.Binding("Price") });
            historyGrid.Columns.Add(new DataGridTextColumn { Header = "Комментарий", Binding = new System.Windows.Data.Binding("Comment") });

            // Добавляем тестовые данные
            var historyItems = new System.Collections.ObjectModel.ObservableCollection<PriceHistoryItem>
            {
                new PriceHistoryItem { Date = "01.01.2025", Price = "350.00", Comment = "Начальная цена" },
                new PriceHistoryItem { Date = "15.01.2025", Price = "375.00", Comment = "Корректировка из-за роста стоимости сырья" },
                new PriceHistoryItem { Date = "01.02.2025", Price = "360.00", Comment = "Сезонная скидка" }
            };

            historyGrid.ItemsSource = historyItems;

            var button = new Button
            {
                Content = "Закрыть",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            button.Click += (s, ev) => window.Close();

            grid.Children.Add(header);
            grid.Children.Add(historyGrid);
            grid.Children.Add(button);
            Grid.SetRow(button, 1);

            window.Content = grid;
            window.ShowDialog();
        }

        private void ProductionOrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Пожалуйста, выберите продукт для создания производственного задания.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var productId = Convert.ToInt32(_selectedProduct["ProductID"]);
            var productName = _selectedProduct["Name"].ToString();

            var window = new Window
            {
                Title = $"Производственное задание для {productName}",
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Новое производственное задание для \"{productName}\"",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для создания задания
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Требуемое количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 1, "Планируемая дата начала:", out DatePicker startDatePicker);
            AddFormRow(formGrid, 2, "Планируемая дата окончания:", out DatePicker endDatePicker);

            quantityTextBox.Text = "100";
            startDatePicker.SelectedDate = DateTime.Today;
            endDatePicker.SelectedDate = DateTime.Today.AddDays(2);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Создать задание",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0)
            };
            saveButton.Click += (s, ev) => CreateProductionOrder(productId, quantityTextBox, startDatePicker, endDatePicker, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 3);

            window.Content = grid;
            window.ShowDialog();
        }

        private void AddFormRow(Grid grid, int row, string labelText, out TextBox textBox)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            textBox = new TextBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            Grid.SetRow(textBox, row);
            Grid.SetColumn(textBox, 1);
            grid.Children.Add(textBox);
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

        private void CreateProductionOrder(int productId, TextBox quantityTextBox, DatePicker startDatePicker, DatePicker endDatePicker, Window window)
        {
            try
            {
                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!startDatePicker.SelectedDate.HasValue || !endDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите даты начала и окончания.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (endDatePicker.SelectedDate < startDatePicker.SelectedDate)
                {
                    MessageBox.Show("Дата окончания не может быть раньше даты начала.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Здесь будет код для сохранения производственного задания в БД
                // В реальном приложении это будет запрос к базе данных

                MessageBox.Show("Производственное задание успешно создано.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании производственного задания: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private class PriceHistoryItem
        {
            public string Date { get; set; }
            public string Price { get; set; }
            public string Comment { get; set; }
        }
    }
    public class AddProductWindow : Window
    {
        private readonly DatabaseService _databaseService;
        private readonly DataRow _productRow;

        public AddProductWindow(DatabaseService databaseService, DataRow productRow = null)
        {
            _databaseService = databaseService;
            _productRow = productRow;

            Title = _productRow == null ? "Добавление нового продукта" : "Редактирование продукта";
            Width = 600;
            Height = 600;
            FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS");
            Background = System.Windows.Media.Brushes.White;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            Content = CreateContent();
        }

        private UIElement CreateContent()
        {
            var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            // Заголовок
            var header = new TextBlock
            {
                Text = _productRow == null ? "Новый продукт" : $"Редактирование: {_productRow["Name"]}",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };
            grid.Children.Add(header);

            // Форма ввода
            var formGrid = new Grid { Margin = new Thickness(0, 40, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Заполнение формы
            AddFormRow(formGrid, 0, "Наименование:", out TextBox nameTextBox);
            AddFormRow(formGrid, 1, "Тип продукции:", out TextBox typeTextBox);
            AddFormRow(formGrid, 2, "Описание:", out TextBox descriptionTextBox, true);
            AddFormRow(formGrid, 3, "Мин. цена для партнеров:", out TextBox minPriceTextBox);
            AddFormRow(formGrid, 4, "Длина упаковки (см):", out TextBox lengthTextBox);
            AddFormRow(formGrid, 5, "Ширина упаковки (см):", out TextBox widthTextBox);
            AddFormRow(formGrid, 6, "Высота упаковки (см):", out TextBox heightTextBox);
            AddFormRow(formGrid, 7, "Вес без упаковки (кг):", out TextBox weightWithoutTextBox);
            AddFormRow(formGrid, 8, "Вес с упаковкой (кг):", out TextBox weightWithTextBox);
            AddFormRow(formGrid, 9, "Путь к сертификату:", out TextBox certificatePathTextBox);
            AddFormRow(formGrid, 10, "Стандарт:", out TextBox standardTextBox);
            AddFormRow(formGrid, 11, "Время изготовления (ч):", out TextBox productionTimeTextBox);
            AddFormRow(formGrid, 12, "Себестоимость:", out TextBox productionCostTextBox);
            AddFormRow(formGrid, 13, "Номер цеха:", out TextBox workshopTextBox);
            AddFormRow(formGrid, 14, "Количество рабочих:", out TextBox workersCountTextBox);

            // Заполнение данных при редактировании
            if (_productRow != null)
            {
                nameTextBox.Text = _productRow["Name"].ToString();
                typeTextBox.Text = _productRow["ProductType"].ToString();
                descriptionTextBox.Text = _productRow["Description"].ToString();
                minPriceTextBox.Text = _productRow["MinPartnerPrice"].ToString();
                lengthTextBox.Text = _productRow["PackageSizeL"].ToString();
                widthTextBox.Text = _productRow["PackageSizeW"].ToString();
                heightTextBox.Text = _productRow["PackageSizeH"].ToString();
                weightWithoutTextBox.Text = _productRow["WeightWithoutPackage"].ToString();
                weightWithTextBox.Text = _productRow["WeightWithPackage"].ToString();
                certificatePathTextBox.Text = _productRow["QualityCertificatePath"].ToString();
                standardTextBox.Text = _productRow["StandardNumber"].ToString();
                productionTimeTextBox.Text = _productRow["ProductionTimeHours"].ToString();
                productionCostTextBox.Text = _productRow["ProductionCost"].ToString();
                workshopTextBox.Text = _productRow["WorkshopNumber"].ToString();
                workersCountTextBox.Text = _productRow["WorkersCount"].ToString();
            }

            // Кнопки
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
            var saveButton = new Button { Content = "Сохранить", Style = (Style)Application.Current.FindResource("ActionBtnStyle"), Margin = new Thickness(0, 0, 10, 0) };
            var cancelButton = new Button { Content = "Отмена", Style = (Style)Application.Current.FindResource("ActionBtnStyle") };

            saveButton.Click += (s, e) => SaveProduct(nameTextBox, typeTextBox, descriptionTextBox, minPriceTextBox,
                lengthTextBox, widthTextBox, heightTextBox, weightWithoutTextBox, weightWithTextBox,
                certificatePathTextBox, standardTextBox, productionTimeTextBox, productionCostTextBox,
                workshopTextBox, workersCountTextBox);

            cancelButton.Click += (s, e) => Close();

            buttonPanel.Children.Add(saveButton);
            buttonPanel.Children.Add(cancelButton);

            grid.Children.Add(formGrid);
            grid.Children.Add(buttonPanel);
            Grid.SetRow(buttonPanel, 15);

            scrollViewer.Content = grid;
            return scrollViewer;
        }

        private void AddFormRow(Grid grid, int row, string labelText, out TextBox textBox, bool isMultiline = false)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            textBox = new TextBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5, 5, 5, 5) };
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

        private void SaveProduct(TextBox nameTextBox, TextBox typeTextBox, TextBox descriptionTextBox, TextBox minPriceTextBox,
            TextBox lengthTextBox, TextBox widthTextBox, TextBox heightTextBox, TextBox weightWithoutTextBox, TextBox weightWithTextBox,
            TextBox certificatePathTextBox, TextBox standardTextBox, TextBox productionTimeTextBox, TextBox productionCostTextBox,
            TextBox workshopTextBox, TextBox workersCountTextBox)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(typeTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните обязательные поля: Наименование и Тип продукции.",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Создание параметров
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@Name", nameTextBox.Text),
                new SqlParameter("@ProductType", typeTextBox.Text),
                new SqlParameter("@Description", (object)descriptionTextBox.Text ?? DBNull.Value),
                new SqlParameter("@MinPartnerPrice", Convert.ToDecimal(minPriceTextBox.Text)),
                new SqlParameter("@PackageSizeL", Convert.ToDecimal(lengthTextBox.Text)),
                new SqlParameter("@PackageSizeW", Convert.ToDecimal(widthTextBox.Text)),
                new SqlParameter("@PackageSizeH", Convert.ToDecimal(heightTextBox.Text)),
                new SqlParameter("@WeightWithoutPackage", Convert.ToDecimal(weightWithoutTextBox.Text)),
                new SqlParameter("@WeightWithPackage", Convert.ToDecimal(weightWithTextBox.Text)),
                new SqlParameter("@QualityCertificatePath", (object)certificatePathTextBox.Text ?? DBNull.Value),
                new SqlParameter("@StandardNumber", standardTextBox.Text),
                new SqlParameter("@ProductionTimeHours", Convert.ToDecimal(productionTimeTextBox.Text)),
                new SqlParameter("@ProductionCost", Convert.ToDecimal(productionCostTextBox.Text)),
                new SqlParameter("@WorkshopNumber", Convert.ToInt32(workshopTextBox.Text)),
                new SqlParameter("@WorkersCount", Convert.ToInt32(workersCountTextBox.Text)),
                new SqlParameter("@ProductCoefficient", 1.0) // По умолчанию
                };

                if (_productRow == null)
                {
                    // Добавление нового продукта
                    _databaseService.ExecuteNonQuery(@"
                    INSERT INTO Products (Name, ProductType, Description, MinPartnerPrice, PackageSizeL, PackageSizeW, 
                        PackageSizeH, WeightWithoutPackage, WeightWithPackage, QualityCertificatePath, StandardNumber, 
                        ProductionTimeHours, ProductionCost, WorkshopNumber, WorkersCount, ProductCoefficient)
                    VALUES (@Name, @ProductType, @Description, @MinPartnerPrice, @PackageSizeL, @PackageSizeW, 
                        @PackageSizeH, @WeightWithoutPackage, @WeightWithPackage, @QualityCertificatePath, @StandardNumber, 
                        @ProductionTimeHours, @ProductionCost, @WorkshopNumber, @WorkersCount, @ProductCoefficient)", parameters);
                }
                else
                {
                    // Обновление существующего продукта
                    Array.Resize(ref parameters, parameters.Length + 1);
                    parameters[parameters.Length - 1] = new SqlParameter("@ProductID", Convert.ToInt32(_productRow["ProductID"]));

                    _databaseService.ExecuteNonQuery(@"
                    UPDATE Products SET 
                        Name = @Name, ProductType = @ProductType, Description = @Description, 
                        MinPartnerPrice = @MinPartnerPrice, PackageSizeL = @PackageSizeL, PackageSizeW = @PackageSizeW,
                        PackageSizeH = @PackageSizeH, WeightWithoutPackage = @WeightWithoutPackage, 
                        WeightWithPackage = @WeightWithPackage, QualityCertificatePath = @QualityCertificatePath,
                        StandardNumber = @StandardNumber, ProductionTimeHours = @ProductionTimeHours,
                        ProductionCost = @ProductionCost, WorkshopNumber = @WorkshopNumber, WorkersCount = @WorkersCount
                    WHERE ProductID = @ProductID", parameters);
                }

                MessageBox.Show("Продукт успешно сохранен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении продукта: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}