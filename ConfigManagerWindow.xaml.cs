using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NetworkDriveMapper.Models;
using NetworkDriveMapper.Services;

namespace NetworkDriveMapper
{
    public partial class ConfigManagerWindow : Window
    {
        private readonly DriveMappingService _mappingService;

        public ConfigManagerWindow(DriveMappingService mappingService)
        {
            InitializeComponent();
            _mappingService = mappingService;
            LoadConfigs();
        }

        private void LoadConfigs()
        {
            var configs = _mappingService.GetHistoryMappings();
            ConfigGrid.ItemsSource = new List<DriveMapping>(configs);
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = ConfigGrid.SelectedItems;
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("请选择要创建的配置", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int successCount = 0;
            int skipCount = 0;
            int failCount = 0;

            var activeMappings = _mappingService.GetAllMappings();

            foreach (DriveMapping mapping in selectedItems)
            {
                try
                {
                    // 检查映射是否已存在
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
                catch
                {
                    failCount++;
                }
            }

            if (failCount > 0 || skipCount > 0)
            {
                MessageBox.Show($"创建完成\n\n成功: {successCount}\n跳过: {skipCount}\n失败: {failCount}", 
                    "完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // 创建完成后关闭窗口
            Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = ConfigGrid.SelectedItems;
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("请选择要删除的配置", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"确定要删除选中的 {selectedItems.Count} 个配置吗？", "确认删除", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                foreach (DriveMapping mapping in selectedItems.Cast<DriveMapping>().ToList())
                {
                    _mappingService.RemoveConfig(mapping);
                }
                LoadConfigs();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
