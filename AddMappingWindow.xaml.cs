using System;
using System.Windows;
using NetworkDriveMapper.Models;
using NetworkDriveMapper.Services;

namespace NetworkDriveMapper
{
    public partial class AddMappingWindow : Window
    {
        private readonly DriveMappingService _mappingService;
        private readonly DriveScannerService _scannerService;

        public AddMappingWindow(DriveMappingService mappingService)
        {
            InitializeComponent();
            _mappingService = mappingService;
            _scannerService = new DriveScannerService();

            LoadAvailableDrives();
            
            // 监听路径变化，自动更新名称
            TxtPath.TextChanged += (s, e) => UpdateNameFromPath();
        }

        private void LoadAvailableDrives()
        {
            var drives = _scannerService.GetAvailableDriveLetters();
            CmbDrive.ItemsSource = drives;
            if (drives.Count > 0)
                CmbDrive.SelectedIndex = 0;
        }

        private void UpdateNameFromPath()
        {
            string path = TxtPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(path) || path == "\\")
                return;

            // 提取最后一个文件夹名
            string[] parts = path.Split(new[] { '\\' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0)
            {
                string folderName = parts[parts.Length - 1];
                // 只有在名称为空时才自动填充
                if (string.IsNullOrWhiteSpace(TxtName.Text))
                {
                    TxtName.Text = folderName;
                }
            }
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("请输入显示名称", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPath.Text) || TxtPath.Text == "\\")
            {
                MessageBox.Show("请输入有效的 UNC 路径\n\n示例: \\\\192.168.1.10\\share", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbDrive.SelectedItem == null)
            {
                MessageBox.Show("请选择盘符", "验证错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var mapping = new DriveMapping
            {
                Name = TxtName.Text.Trim(),
                Path = TxtPath.Text.Trim(),
                Drive = CmbDrive.SelectedItem.ToString() ?? "Z:",
                Username = TxtUsername.Text.Trim(),
                Persistent = true
            };

            try
            {
                string? password = string.IsNullOrWhiteSpace(TxtPassword.Password) ? null : TxtPassword.Password;
                
                bool success = _mappingService.AddMapping(mapping, password);
                if (success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        $"映射创建失败\n\n请检查:\n" +
                        $"1. 网络路径是否正确: {mapping.Path}\n" +
                        $"2. 网络是否可达\n" +
                        $"3. 盘符 {mapping.Drive} 是否已被占用\n" +
                        $"4. 用户名和密码是否正确",
                        "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "配置重复", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"创建映射时出错:\n\n{ex.Message}",
                    "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
