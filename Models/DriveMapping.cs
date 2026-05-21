using System;

namespace NetworkDriveMapper.Models
{
    public class DriveMapping
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Drive { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public bool Persistent { get; set; } = true;
        public DriveStatus Status { get; set; } = DriveStatus.Unknown;
        public DateTime LastChecked { get; set; }
    }

    public enum DriveStatus
    {
        Unknown,
        Online,
        Offline
    }
}
