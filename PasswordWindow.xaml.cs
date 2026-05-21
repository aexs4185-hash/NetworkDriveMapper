using System.Windows;

namespace NetworkDriveMapper
{
    public partial class PasswordWindow : Window
    {
        public string Password { get; private set; } = string.Empty;

        public PasswordWindow()
        {
            InitializeComponent();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            Password = TxtPassword.Password;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
