using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Meterial_design
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
                InitializeComponent();
            DataContext = new SignInViewModel();
        }

        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignInViewModel vm)
            {
                // Get password from PasswordBox
                vm.Password = PasswordBox.Password;

                // Validate
                if (string.IsNullOrEmpty(vm["Email"]) && string.IsNullOrEmpty(vm["Password"]))
                {
                    // vm.HideFields(); // Removed because SignInViewModel does not have this method
                    MessageBox.Show("Sign In successful!");
                }
                else
                {
                    MessageBox.Show("Please fix validation errors.");
                }
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignInViewModel vm && sender is PasswordBox pb)
            {
                vm.Password = pb.Password;
            }
        }
    }
}