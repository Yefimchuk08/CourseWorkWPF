using CourseWorkWPF;
using CourseWorkWPF.Entities;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace CourseWorkWPF
{
    public partial class LoginWindow : Window
    {
        private bool isPasswordVisible = false;

        private enum AppTheme
        {
            Dark,
            Light
        }

        public LoginWindow()
        {
            InitializeComponent();
            ApplyTheme(AppTheme.Dark);
        }

        private void ApplyTheme(AppTheme theme)
        {
            if (theme == AppTheme.Light)
            {
                RootWindow.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0"));
                MainBorder.Background = Brushes.White;

                TitleText.Foreground = Brushes.Black;
                UsernameText.Foreground = Brushes.Black;
                PasswordText.Foreground = Brushes.Black;

                SetInputs(Brushes.White, Brushes.Black, Brushes.Gray);
            }
            else
            {
                RootWindow.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F172A"));
                MainBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#111827"));

                TitleText.Foreground = Brushes.White;
                UsernameText.Foreground = Brushes.LightGray;
                PasswordText.Foreground = Brushes.LightGray;

                SetInputs(
                    new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0B1220")),
                    Brushes.White,
                    new SolidColorBrush((Color)ColorConverter.ConvertFromString("#334155"))
                );
            }
        }

        private void SetInputs(Brush bg, Brush fg, Brush border)
        {
            tbUsername.Background = bg;
            tbUsername.Foreground = fg;
            tbUsername.BorderBrush = border;

            pbPassword.Background = bg;
            pbPassword.Foreground = fg;
            pbPassword.BorderBrush = border;

            tbPasswordVisible.Background = bg;
            tbPasswordVisible.Foreground = fg;
            tbPasswordVisible.BorderBrush = border;
        }

        // 🔥 ДОДАНО (FIX BUILD ERROR)
        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            ApplyTheme(AppTheme.Light);
        }

        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            ApplyTheme(AppTheme.Dark);
        }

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

        private void btnOpenRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();

            this.Close();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AutoCatalogDbContext())
            {
                string password = isPasswordVisible ? tbPasswordVisible.Text : pbPassword.Password;

                var user = db.Users.FirstOrDefault(x =>
                    x.Username == tbUsername.Text &&
                    x.Password == password);

                if (user != null)
                {
                    MessageBox.Show($"Welcome {user.Name}");

                    MainWindow main = new MainWindow();
                    main.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid login or password");
                }
            }
        }
    }
}