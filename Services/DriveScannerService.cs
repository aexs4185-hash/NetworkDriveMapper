using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NetworkDriveMapper.Services
{
    public class DriveScannerService
    {
        public List<string> GetAvailableDriveLetters()
        {
            var usedDrives = DriveInfo.GetDrives()
                .Select(d => d.Name.Substring(0, 2).ToUpper())
                .ToHashSet();

            var allDrives = new List<string>();
            for (char c = 'D'; c <= 'Z'; c++)
            {
                string drive = $"{c}:";
                if (!usedDrives.Contains(drive))
                    allDrives.Add(drive);
            }

            return allDrives;
        }

        public bool IsDriveAvailable(string drive)
        {
            var usedDrives = DriveInfo.GetDrives()
                .Select(d => d.Name.Substring(0, 2).ToUpper())
                .ToHashSet();

            return !usedDrives.Contains(drive.ToUpper());
        }
    }
}
