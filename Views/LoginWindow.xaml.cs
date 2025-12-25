using System.Windows;

namespace LibraryApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (Username.Text == "admin" && Password.Password == "password")
            {
                DialogResult = true;  
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }
    }
}
