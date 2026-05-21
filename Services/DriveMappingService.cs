using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using NetworkDriveMapper.Models;

namespace NetworkDriveMapper.Services
{
    public class DriveMappingService
    {
        private readonly ConfigService _configService;
        private List<DriveMapping> _mappings;  // 历史配置（保存在文件中）
        private List<DriveMapping> _activeMappings;  // 当前活跃的映射

        public DriveMappingService(ConfigService configService)
        {
            _configService = configService;
            _mappings = _configService.LoadMappings();
            _activeMappings = new List<DriveMapping>(_mappings);
        }

        public List<DriveMapping> GetAllMappings()
        {
            return _activeMappings;
        }

        public List<DriveMapping> GetHistoryMappings()
        {
            return _mappings;
        }

        public bool AddMapping(DriveMapping mapping, string? password)
        {
            // 检查是否已存在相同盘符的映射
            if (_mappings.Any(m => m.Drive.Equals(mapping.Drive, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"盘符 {mapping.Drive} 已存在，请选择其他盘符");
            }

            // 检查是否已存在相同路径的映射
            if (_mappings.Any(m => m.Path.Equals(mapping.Path, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"路径 {mapping.Path} 已存在，请选择其他路径");
            }

            return AddMappingInternal(mapping, password, saveToHistory: true);
        }

        public bool CreateMappingFromHistory(DriveMapping mapping, string? password)
        {
            return AddMappingInternal(mapping, password, saveToHistory: false);
        }

        private bool AddMappingInternal(DriveMapping mapping, string? password, bool saveToHistory)
        {
            // 检查是否已在活跃映射中
            if (_activeMappings.Any(m => m.Drive.Equals(mapping.Drive, StringComparison.OrdinalIgnoreCase)))
                return false;

            // 构建 net use 命令
            string command = $"net use {mapping.Drive} \"{mapping.Path}\" /persistent:yes";
            
            if (!string.IsNullOrWhiteSpace(mapping.Username))
            {
                command += $" /user:{mapping.Username}";
                if (!string.IsNullOrWhiteSpace(password))
                {
                    command += $" {password}";
                }
            }

            // 调用系统命令执行映射
            bool success = ExecuteNetCommand(command);
            
            if (success)
            {
                // 只有成功才添加到活跃映射
                _activeMappings.Add(mapping);
                
                // 如果是新建映射，保存到历史配置
                if (saveToHistory)
                {
                    // 检查是否已存在相同盘符的映射
                    var existingMapping = _mappings.FirstOrDefault(m => m.Drive.Equals(mapping.Drive, StringComparison.OrdinalIgnoreCase));
                    if (existingMapping != null)
                    {
                        // 更新现有映射的信息
                        existingMapping.Name = mapping.Name;
                        existingMapping.Path = mapping.Path;
                        existingMapping.Username = mapping.Username;
                    }
                    else
                    {
                        // 添加新映射
                        _mappings.Add(mapping);
                    }
                    
                    _configService.SaveMappings(_mappings);
                }
            }
            
            return success;
        }

        private bool ExecuteNetCommand(string command)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {command}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                
                using (var process = Process.Start(psi))
                {
                    process?.WaitForExit();
                    return process?.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool RemoveMapping(DriveMapping mapping)
        {
            string command = $"net use {mapping.Drive} /delete /yes";
            bool success = ExecuteNetCommand(command);
            
            // 只从活跃映射中移除，不从历史配置中移除
            _activeMappings.Remove(mapping);
            
            return success;
        }

        public void RemoveConfig(DriveMapping mapping)
        {
            // 从历史配置中删除
            _mappings.Remove(mapping);
            _configService.SaveMappings(_mappings);
            
            // 如果在活跃映射中也存在，则删除系统映射
            var activeMapping = _activeMappings.FirstOrDefault(m => m.Drive.Equals(mapping.Drive, StringComparison.OrdinalIgnoreCase));
            if (activeMapping != null)
            {
                RemoveMapping(activeMapping);
            }
        }

        public async Task<DriveStatus> CheckStatusAsync(DriveMapping mapping)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (Directory.Exists(mapping.Drive + "\\"))
                    {
                        return DriveStatus.Online;
                    }
                    return DriveStatus.Offline;
                }
                catch
                {
                    return DriveStatus.Offline;
                }
            });
        }

        public async Task RefreshAllStatusAsync()
        {
            var tasks = _activeMappings.Select(async mapping =>
            {
                mapping.Status = await CheckStatusAsync(mapping);
                mapping.LastChecked = DateTime.Now;
            });

            await Task.WhenAll(tasks);
        }
    }
}
