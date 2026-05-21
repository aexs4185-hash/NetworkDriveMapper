using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NetworkDriveMapper.Models;
using NetworkDriveMapper.Services;

namespace NetworkDriveMapper
{
    public partial class MainWindow : Window
    {
        private readonly DriveMappingService _mappingService;
        private readonly DispatcherTimer _refreshTimer;

        public MainWindow()
        {
            InitializeComponent();
            
            // 设置窗口图标
            try
            {
                this.Icon = new BitmapImage(new Uri("pack://application:,,,/ico.ico"));
            }
            catch { }
            
            var configService = new ConfigService();
            _mappingService = new DriveMappingService(configService);

            _refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            _refreshTimer.Tick += async (s, e) => await RefreshStatusAsync();
            _refreshTimer.Start();

            Loaded += async (s, e) => await InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            await RefreshStatusAsync();
            RefreshUI();
        }

        private void RefreshUI()
        {
            MappingList.ItemsSource = null;
            MappingList.ItemsSource = _mappingService.GetAllMappings();
        }

        private async Task RefreshStatusAsync()
        {
            await _mappingService.RefreshAllStatusAsync();
            RefreshUI();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddMappingWindow(_mappingService);
            if (addWindow.ShowDialog() == true)
            {
                RefreshUI();
            }
        }

        private async void BtnReconnectAll_Click(object sender, RoutedEventArgs e)
        {
            var mappings = _mappingService.GetAllMappings();
            if (mappings.Count == 0)
            {
                MessageBox.Show("没有可重新连接的映射", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"确定要批量重新连接 {mappings.Count} 个映射吗？", 
                "确认批量重连", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result != MessageBoxResult.Yes)
                return;

            await BtnReconnectAll_ClickAsync();
        }

        private async void BtnConfig_Click(object sender, RoutedEventArgs e)
        {
            var configWindow = new ConfigManagerWindow(_mappingService);
            configWindow.ShowDialog();
            
            // 配置窗口关闭后刷新主界面
            RefreshUI();
            
            // 自动执行一次批量重连
            await BtnReconnectAll_ClickAsync();
        }

        private async Task BtnReconnectAll_ClickAsync()
        {
            var mappings = _mappingService.GetAllMappings();
            if (mappings.Count == 0)
                return;

            int successCount = 0;
            int failCount = 0;

            foreach (var mapping in mappings.ToList())
            {
                try
                {
                    // 先删除映射
                    _mappingService.RemoveMapping(mapping);
                    
                    // 再创建新映射
                    bool success = _mappingService.CreateMappingFromHistory(mapping, null);
                    if (success)
                        successCount++;
                    else
                        failCount++;
                }
                catch
                {
                    failCount++;
                }
            }

            await RefreshStatusAsync();
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is DriveMapping mapping)
            {
                try
                {
                    Process.Start("explorer.exe", mapping.Drive);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开驱动器: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnReconnect_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is DriveMapping mapping)
            {
                try
                {
                    string? password = null;
                    
                    // 如果映射需要用户名，提示输入密码
                    if (!string.IsNullOrWhiteSpace(mapping.Username))
                    {
                        var passwordWindow = new PasswordWindow();
                        if (passwordWindow.ShowDialog() == true)
                        {
                            password = passwordWindow.Password;
                        }
                        else
                        {
                            return; // 用户取消
                        }
                    }
                    
                    // 先删除映射
                    _mappingService.RemoveMapping(mapping);
                    
                    // 再创建新映射（使用 CreateMappingFromHistory 避免重复检查）
                    bool success = _mappingService.CreateMappingFromHistory(mapping, password);
                    if (!success)
                    {
                        MessageBox.Show("重新连接失败，请检查密码和网络", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    
                    await RefreshStatusAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"重新连接出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is DriveMapping mapping)
            {
                _mappingService.RemoveMapping(mapping);
                await RefreshStatusAsync();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is DriveMapping mapping)
            {
                var result = MessageBox.Show($"确定要删除映射 '{mapping.Name}' 吗？", "确认删除", 
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _mappingService.RemoveMapping(mapping);
                    RefreshUI();
                }
            }
        }

        private async void BtnCreateAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var mappings = _mappingService.GetHistoryMappings();
                if (mappings.Count == 0)
                {
                    MessageBox.Show("没有可创建的映射", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int successCount = 0;
                int skipCount = 0;
                int failCount = 0;

                var activeMappings = _mappingService.GetAllMappings();

                foreach (var mapping in mappings.ToList())
                {
                    try
                    {
                        // 检查映射是否已在当前界面存在
                        if (activeMappings.Any(m => m.Drive.Equals(mapping.Drive, StringComparison.OrdinalIgnoreCase)))
                        {
                            skipCount++;
                            continue;
                        }

                        string? password = null;
                        
                        // 如果映射需要用户名，提示输入密码
                        if (!string.IsNullOrWhiteSpace(mapping.Username))
                        {
                            var passwordWindow = new PasswordWindow();
                            if (passwordWindow.ShowDialog() == true)
                            {
                                password = passwordWindow.Password;
                            }
                            else
                            {
                                failCount++;
                                continue;
                            }
                        }
                        
                        bool success = _mappingService.CreateMappingFromHistory(mapping, password);
                        if (success)
                            successCount++;
                        else
                            failCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                    }
                }

                if (failCount > 0)
                {
                    MessageBox.Show($"批量创建完成\n\n成功: {successCount}\n跳过: {skipCount}\n失败: {failCount}", 
                        "完成", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                
                await RefreshStatusAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量创建出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDeleteAll_Click(object sender, RoutedEventArgs e)
        {
            var mappings = _mappingService.GetAllMappings();
            if (mappings.Count == 0)
            {
                MessageBox.Show("没有可删除的映射", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            foreach (var mapping in mappings.ToList())
            {
                _mappingService.RemoveMapping(mapping);
            }

            RefreshUI();
        }
    }
}
