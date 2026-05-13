using CourseWorkWPF;
using CourseWorkWPF.Entities;
using System;
using System.Windows;
using System.Windows.Media;

namespace CourseWorkWPF
{
    public partial class RegisterWindow : Window
    {
        private bool isPasswordVisible = false;

        private enum AppTheme
        {
            Dark,
            Light
        }

        public RegisterWindow()
        {
            InitializeComponent();

            cbRole.ItemsSource = Enum.GetValues(typeof(UserRole));

            ApplyTheme(AppTheme.Dark);
        }

        private void ApplyTheme(AppTheme theme)
        {
            if (theme == AppTheme.Light)
            {
                RootWindow.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0"));
                MainBorder.Background = Brushes.White;

                TitleText.Foreground = Brushes.Black;

                SetInputs(Brushes.White, Brushes.Black, Brushes.Gray);

                cbRole.Background = Brushes.White;
                cbRole.Foreground = Brushes.Black;
                cbRole.BorderBrush = Brushes.Gray;
            }
            else
            {
                RootWindow.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A"));
                MainBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#111827"));

                TitleText.Foreground = Brushes.White;

                SetInputs(
                    new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0B1220")),
                    Brushes.White,
                    new SolidColorBrush((Color)ColorConverter.ConvertFromString("#334155"))
                );

                cbRole.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0B1220"));
                cbRole.Foreground = Brushes.White;
                cbRole.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#334155"));
            }
        }

        private void SetInputs(Brush bg, Brush fg, Brush border)
        {
            tbName.Background = bg;
            tbName.Foreground = fg;
            tbName.BorderBrush = border;

            tbUsername.Background = bg;
            tbUsername.Foreground = fg;
            tbUsername.BorderBrush = border;

            tbEmail.Background = bg;
            tbEmail.Foreground = fg;
            tbEmail.BorderBrush = border;

            tbPhone.Background = bg;
            tbPhone.Foreground = fg;
            tbPhone.BorderBrush = border;

            pbPassword.Background = bg;
            pbPassword.Foreground = fg;
            pbPassword.BorderBrush = border;

            tbPasswordVisible.Background = bg;
            tbPasswordVisible.Foreground = fg;
            tbPasswordVisible.BorderBrush = border;
        }

        // 🔥 THEME FIX
        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            ApplyTheme(AppTheme.Light);
        }

        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            ApplyTheme(AppTheme.Dark);
        }

        // 👁 PASSWORD TOGGLE
        private void btnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (!isPasswordVisible)
            {
                tbPasswordVisible.Text = pbPassword.Password;
                pbPassword.Visibility = Visibility.Collapsed;
                tbPasswordVisible.Visibility = Visibility.Visible;
                isPasswordVisible = true;
            }
            else
            {
                pbPassword.Password = tbPasswordVisible.Text;
                tbPasswordVisible.Visibility = Visibility.Collapsed;
                pbPassword.Visibility = Visibility.Visible;
                isPasswordVisible = false;
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AutoCatalogDbContext())
            {
                var user = new User
                {
                    Name = tbName.Text,
                    Username = tbUsername.Text,
                    Email = tbEmail.Text,
                    Phone = long.TryParse(tbPhone.Text, out var phone) ? phone : 0,
                    Password = pbPassword.Password,
                    Role = (UserRole)cbRole.SelectedItem
                };

                db.Users.Add(user);
                db.SaveChanges();
            }

            MessageBox.Show("User registered successfully!");
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}