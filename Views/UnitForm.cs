using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using QLHaiSan.Models;

namespace QLHaiSan.Views
{
    // ============ 1. FORM ĐƠN VỊ CƠ BẢN ============
    public partial class UnitFormWindow : Window
    {
        private Unit _currentUnit;
        private bool _isEditMode = false;

        public UnitFormWindow()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        public UnitFormWindow(Unit unit)
        {
            InitializeComponent();
            _isEditMode = true;
            _currentUnit = unit;
            LoadData();
        }

        private void InitializeComponent()
        {
            Width = 500;
            Height = 350;
            Title = _isEditMode ? "Cập nhật đơn vị" : "Thêm đơn vị mới";
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var grid = new Grid { Margin = new Thickness(30) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Title
            var title = new TextBlock
            {
                Text = _isEditMode ? "CẬP NHẬT ĐƠN VỊ" : "THÊM ĐƠN VỊ MỚI",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            };
            Grid.SetRow(title, 0);
            grid.Children.Add(title);

            // Form fields
            var stackPanel = new StackPanel();

            stackPanel.Children.Add(new TextBlock { Text = "Tên đơn vị *", Margin = new Thickness(0, 0, 0, 5) });
            txtTenDonVi = new TextBox { Height = 35, Padding = new Thickness(10), Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtTenDonVi);

            stackPanel.Children.Add(new TextBlock { Text = "Mô tả", Margin = new Thickness(0, 0, 0, 5) });
            txtMoTa = new TextBox { Height = 80, Padding = new Thickness(10), TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtMoTa);

            Grid.SetRow(stackPanel, 1);
            grid.Children.Add(stackPanel);

            // Buttons
            var buttonGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());

            var btnSave = new Button { Content = "💾 Lưu", Height = 40, Background = System.Windows.Media.Brushes.Green, Foreground = System.Windows.Media.Brushes.White };
            btnSave.Click += BtnSave_Click;
            Grid.SetColumn(btnSave, 0);
            buttonGrid.Children.Add(btnSave);

            var btnCancel = new Button { Content = "❌ Hủy", Height = 40, Background = System.Windows.Media.Brushes.Gray, Foreground = System.Windows.Media.Brushes.White };
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
            Grid.SetColumn(btnCancel, 2);
            buttonGrid.Children.Add(btnCancel);

            Grid.SetRow(buttonGrid, 2);
            grid.Children.Add(buttonGrid);

            Content = grid;
        }

        private TextBox txtTenDonVi, txtMoTa;

        private void LoadData()
        {
            txtTenDonVi.Text = _currentUnit.TenDonVi;
            txtMoTa.Text = _currentUnit.MoTa;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDonVi.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đơn vị!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_isEditMode)
            {
                _currentUnit.TenDonVi = txtTenDonVi.Text.Trim();
                _currentUnit.MoTa = txtMoTa.Text.Trim();
                UnitData.UpdateUnit(_currentUnit);
            }
            else
            {
                var newUnit = new Unit
                {
                    TenDonVi = txtTenDonVi.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim()
                };
                UnitData.AddUnit(newUnit);
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
    }

    // ============ 2. FORM QUY ĐỔI ĐƠN VỊ ============
    public partial class ConversionFormWindow : Window
    {
        private UnitConversion _currentConversion;
        private bool _isEditMode = false;

        public ConversionFormWindow()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        public ConversionFormWindow(UnitConversion conversion)
        {
            InitializeComponent();
            _isEditMode = true;
            _currentConversion = conversion;
            LoadData();
        }

        private void InitializeComponent()
        {
            Width = 550;
            Height = 450;
            Title = _isEditMode ? "Cập nhật quy đổi" : "Thêm quy đổi mới";
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var grid = new Grid { Margin = new Thickness(30) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var title = new TextBlock
            {
                Text = _isEditMode ? "CẬP NHẬT QUY ĐỔI" : "THÊM QUY ĐỔI MỚI",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            };
            Grid.SetRow(title, 0);
            grid.Children.Add(title);

            var stackPanel = new StackPanel();

            stackPanel.Children.Add(new TextBlock { Text = "Đơn vị lớn *", Margin = new Thickness(0, 0, 0, 5) });
            cboDonViLon = new ComboBox { Height = 35, DisplayMemberPath = "TenDonVi", SelectedValuePath = "Id", Margin = new Thickness(0, 0, 0, 15) };
            cboDonViLon.ItemsSource = UnitData.GetUnits();
            stackPanel.Children.Add(cboDonViLon);

            stackPanel.Children.Add(new TextBlock { Text = "Đơn vị nhỏ *", Margin = new Thickness(0, 0, 0, 5) });
            cboDonViNho = new ComboBox { Height = 35, DisplayMemberPath = "TenDonVi", SelectedValuePath = "Id", Margin = new Thickness(0, 0, 0, 15) };
            cboDonViNho.ItemsSource = UnitData.GetUnits();
            stackPanel.Children.Add(cboDonViNho);

            stackPanel.Children.Add(new TextBlock { Text = "Tỷ lệ quy đổi (1 đơn vị lớn = ? đơn vị nhỏ) *", Margin = new Thickness(0, 0, 0, 5) });
            txtTyLe = new TextBox { Height = 35, Padding = new Thickness(10), Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtTyLe);

            stackPanel.Children.Add(new TextBlock { Text = "Mô tả", Margin = new Thickness(0, 0, 0, 5) });
            txtMoTa = new TextBox { Height = 60, Padding = new Thickness(10), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtMoTa);

            Grid.SetRow(stackPanel, 1);
            grid.Children.Add(stackPanel);

            var buttonGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());

            var btnSave = new Button { Content = "💾 Lưu", Height = 40, Background = System.Windows.Media.Brushes.Green, Foreground = System.Windows.Media.Brushes.White };
            btnSave.Click += BtnSave_Click;
            Grid.SetColumn(btnSave, 0);
            buttonGrid.Children.Add(btnSave);

            var btnCancel = new Button { Content = "❌ Hủy", Height = 40, Background = System.Windows.Media.Brushes.Gray, Foreground = System.Windows.Media.Brushes.White };
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
            Grid.SetColumn(btnCancel, 2);
            buttonGrid.Children.Add(btnCancel);

            Grid.SetRow(buttonGrid, 2);
            grid.Children.Add(buttonGrid);

            Content = grid;
        }

        private ComboBox cboDonViLon, cboDonViNho;
        private TextBox txtTyLe, txtMoTa;

        private void LoadData()
        {
            cboDonViLon.SelectedValue = _currentConversion.DonViLonId;
            cboDonViNho.SelectedValue = _currentConversion.DonViNhoId;
            txtTyLe.Text = _currentConversion.TyLeQuyDoi.ToString();
            txtMoTa.Text = _currentConversion.MoTa;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cboDonViLon.SelectedValue == null || cboDonViNho.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đơn vị!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtTyLe.Text, out decimal tyLe) || tyLe <= 0)
            {
                MessageBox.Show("Tỷ lệ không hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var donViLon = UnitData.GetUnits().FirstOrDefault(u => u.Id == (int)cboDonViLon.SelectedValue);
            var donViNho = UnitData.GetUnits().FirstOrDefault(u => u.Id == (int)cboDonViNho.SelectedValue);

            if (_isEditMode)
            {
                _currentConversion.DonViLonId = (int)cboDonViLon.SelectedValue;
                _currentConversion.TenDonViLon = donViLon?.TenDonVi;
                _currentConversion.DonViNhoId = (int)cboDonViNho.SelectedValue;
                _currentConversion.TenDonViNho = donViNho?.TenDonVi;
                _currentConversion.TyLeQuyDoi = tyLe;
                _currentConversion.MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? $"1 {donViLon?.TenDonVi} = {tyLe} {donViNho?.TenDonVi}" : txtMoTa.Text.Trim();
                UnitData.UpdateConversion(_currentConversion);
            }
            else
            {
                var newConversion = new UnitConversion
                {
                    DonViLonId = (int)cboDonViLon.SelectedValue,
                    TenDonViLon = donViLon?.TenDonVi,
                    DonViNhoId = (int)cboDonViNho.SelectedValue,
                    TenDonViNho = donViNho?.TenDonVi,
                    TyLeQuyDoi = tyLe,
                    MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? $"1 {donViLon?.TenDonVi} = {tyLe} {donViNho?.TenDonVi}" : txtMoTa.Text.Trim()
                };
                UnitData.AddConversion(newConversion);
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
    }

    // ============ 3. FORM BỘ ĐƠN VỊ SẢN PHẨM ============
    public partial class ProductUnitSetFormWindow : Window
    {
        private ProductUnitSet _currentSet;
        private bool _isEditMode = false;
        private ObservableCollection<UnitLevel> _levels;

        public ProductUnitSetFormWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            _levels = new ObservableCollection<UnitLevel>();
        }

        public ProductUnitSetFormWindow(ProductUnitSet set)
        {
            InitializeComponent();
            _isEditMode = true;
            _currentSet = set;
            _levels = new ObservableCollection<UnitLevel>(set.CacCapDonVi);
            LoadData();
        }

        private void InitializeComponent()
        {
            Width = 700;
            Height = 600;
            Title = _isEditMode ? "Cập nhật bộ đơn vị" : "Thêm bộ đơn vị mới";
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var mainGrid = new Grid { Margin = new Thickness(30) };
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var title = new TextBlock
            {
                Text = _isEditMode ? "CẬP NHẬT BỘ ĐƠN VỊ SẢN PHẨM" : "THÊM BỘ ĐƠN VỊ SẢN PHẨM",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 20)
            };
            Grid.SetRow(title, 0);
            mainGrid.Children.Add(title);

            var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stackPanel = new StackPanel();

            stackPanel.Children.Add(new TextBlock { Text = "Tên bộ quy đổi *", Margin = new Thickness(0, 0, 0, 5) });
            txtTenBo = new TextBox { Height = 35, Padding = new Thickness(10), Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtTenBo);

            stackPanel.Children.Add(new TextBlock { Text = "Đơn vị cơ bản (nhỏ nhất) *", Margin = new Thickness(0, 0, 0, 5) });
            cboDonViCoBan = new ComboBox { Height = 35, DisplayMemberPath = "TenDonVi", SelectedValuePath = "Id", Margin = new Thickness(0, 0, 0, 15) };
            cboDonViCoBan.ItemsSource = UnitData.GetUnits();
            stackPanel.Children.Add(cboDonViCoBan);

            stackPanel.Children.Add(new TextBlock { Text = "Các cấp đơn vị (từ lớn đến nhỏ)", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 10) });

            var addLevelButton = new Button { Content = "➕ Thêm cấp", Height = 35, Width = 150, HorizontalAlignment = HorizontalAlignment.Left, Background = System.Windows.Media.Brushes.LightBlue, Margin = new Thickness(0, 0, 0, 10) };
            addLevelButton.Click += BtnAddLevel_Click;
            stackPanel.Children.Add(addLevelButton);

            dgLevels = new DataGrid
            {
                Height = 200,
                AutoGenerateColumns = false,
                CanUserAddRows = false,
                Margin = new Thickness(0, 0, 0, 15)
            };
            dgLevels.Columns.Add(new DataGridTextColumn { Header = "Cấp", Binding = new System.Windows.Data.Binding("CapBac"), Width = 60 });
            dgLevels.Columns.Add(new DataGridTextColumn { Header = "Đơn vị", Binding = new System.Windows.Data.Binding("TenDonVi"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            dgLevels.Columns.Add(new DataGridTextColumn { Header = "Quy đổi", Binding = new System.Windows.Data.Binding("QuyDoiVeDonViCoBan"), Width = 100 });

            var deleteColumn = new DataGridTemplateColumn { Header = "Xóa", Width = 80 };
            var deleteTemplate = new DataTemplate();
            var deleteButton = new FrameworkElementFactory(typeof(Button));
            deleteButton.SetValue(Button.ContentProperty, "🗑️");
            deleteButton.SetValue(Button.BackgroundProperty, System.Windows.Media.Brushes.Red);
            deleteButton.SetValue(Button.ForegroundProperty, System.Windows.Media.Brushes.White);
            deleteButton.AddHandler(Button.ClickEvent, new RoutedEventHandler(BtnDeleteLevel_Click));
            deleteTemplate.VisualTree = deleteButton;
            deleteColumn.CellTemplate = deleteTemplate;
            dgLevels.Columns.Add(deleteColumn);

            dgLevels.ItemsSource = _levels;
            stackPanel.Children.Add(dgLevels);

            stackPanel.Children.Add(new TextBlock { Text = "Mô tả đầy đủ", Margin = new Thickness(0, 0, 0, 5) });
            txtMoTa = new TextBox { Height = 60, Padding = new Thickness(10), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtMoTa);

            scrollViewer.Content = stackPanel;
            Grid.SetRow(scrollViewer, 1);
            mainGrid.Children.Add(scrollViewer);

            var buttonGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            buttonGrid.ColumnDefinitions.Add(new ColumnDefinition());

            var btnSave = new Button { Content = "💾 Lưu", Height = 40, Background = System.Windows.Media.Brushes.Green, Foreground = System.Windows.Media.Brushes.White };
            btnSave.Click += BtnSave_Click;
            Grid.SetColumn(btnSave, 0);
            buttonGrid.Children.Add(btnSave);

            var btnCancel = new Button { Content = "❌ Hủy", Height = 40, Background = System.Windows.Media.Brushes.Gray, Foreground = System.Windows.Media.Brushes.White };
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
            Grid.SetColumn(btnCancel, 2);
            buttonGrid.Children.Add(btnCancel);

            Grid.SetRow(buttonGrid, 2);
            mainGrid.Children.Add(buttonGrid);

            Content = mainGrid;
        }

        private TextBox txtTenBo, txtMoTa;
        private ComboBox cboDonViCoBan;
        private DataGrid dgLevels;

        private void LoadData()
        {
            txtTenBo.Text = _currentSet.TenBoQuyDoi;
            cboDonViCoBan.SelectedValue = _currentSet.DonViCoBanId;
            txtMoTa.Text = _currentSet.MoTaDayDu;
            dgLevels.ItemsSource = _levels;
        }

        private void BtnAddLevel_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddLevelWindow();
            if (window.ShowDialog() == true)
            {
                _levels.Add(window.NewLevel);
            }
        }

        private void BtnDeleteLevel_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var level = button?.DataContext as UnitLevel;
            if (level != null)
            {
                _levels.Remove(level);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenBo.Text) || cboDonViCoBan.SelectedValue == null || _levels.Count == 0)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var donViCoBan = UnitData.GetUnits().FirstOrDefault(u => u.Id == (int)cboDonViCoBan.SelectedValue);

            if (_isEditMode)
            {
                _currentSet.TenBoQuyDoi = txtTenBo.Text.Trim();
                _currentSet.DonViCoBanId = (int)cboDonViCoBan.SelectedValue;
                _currentSet.TenDonViCoBan = donViCoBan?.TenDonVi;
                _currentSet.MoTaDayDu = txtMoTa.Text.Trim();
                _currentSet.CacCapDonVi = _levels;
                UnitData.UpdateProductUnitSet(_currentSet);
            }
            else
            {
                var newSet = new ProductUnitSet
                {
                    TenBoQuyDoi = txtTenBo.Text.Trim(),
                    DonViCoBanId = (int)cboDonViCoBan.SelectedValue,
                    TenDonViCoBan = donViCoBan?.TenDonVi,
                    MoTaDayDu = txtMoTa.Text.Trim(),
                    CacCapDonVi = _levels
                };
                UnitData.AddProductUnitSet(newSet);
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
    }

    // Window nhỏ để thêm cấp đơn vị
    public class AddLevelWindow : Window
    {
        public UnitLevel NewLevel { get; private set; }
        private TextBox txtCapBac, txtQuyDoi;
        private ComboBox cboDonVi;

        public AddLevelWindow()
        {
            Width = 400;
            Height = 300;
            Title = "Thêm cấp đơn vị";
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var stackPanel = new StackPanel();
            stackPanel.Children.Add(new TextBlock { Text = "Cấp bậc *", Margin = new Thickness(0, 0, 0, 5) });
            txtCapBac = new TextBox { Height = 35, Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtCapBac);

            stackPanel.Children.Add(new TextBlock { Text = "Đơn vị *", Margin = new Thickness(0, 0, 0, 5) });
            cboDonVi = new ComboBox { Height = 35, DisplayMemberPath = "TenDonVi", SelectedValuePath = "Id", Margin = new Thickness(0, 0, 0, 15) };
            cboDonVi.ItemsSource = UnitData.GetUnits();
            stackPanel.Children.Add(cboDonVi);

            stackPanel.Children.Add(new TextBlock { Text = "Quy đổi về đơn vị cơ bản *", Margin = new Thickness(0, 0, 0, 5) });
            txtQuyDoi = new TextBox { Height = 35, Margin = new Thickness(0, 0, 0, 15) };
            stackPanel.Children.Add(txtQuyDoi);

            Grid.SetRow(stackPanel, 0);
            grid.Children.Add(stackPanel);

            var btnAdd = new Button { Content = "Thêm", Height = 40, Background = System.Windows.Media.Brushes.Green, Foreground = System.Windows.Media.Brushes.White };
            btnAdd.Click += (s, e) =>
            {
                if (int.TryParse(txtCapBac.Text, out int capBac) && decimal.TryParse(txtQuyDoi.Text, out decimal quyDoi) && cboDonVi.SelectedValue != null)
                {
                    var donVi = UnitData.GetUnits().FirstOrDefault(u => u.Id == (int)cboDonVi.SelectedValue);
                    NewLevel = new UnitLevel { CapBac = capBac, DonViId = (int)cboDonVi.SelectedValue, TenDonVi = donVi?.TenDonVi, QuyDoiVeDonViCoBan = quyDoi };
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            };
            Grid.SetRow(btnAdd, 1);
            grid.Children.Add(btnAdd);

            Content = grid;
        }
    }
}