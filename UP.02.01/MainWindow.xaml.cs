using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UP._02._01.Pages;

namespace UP._02._01
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {
            
                //btnOrder.Visibility = UserData.User.RoleId != 1 ? Visibility.Visible : Visibility.Collapsed;
                txtUserName.Visibility = UserData.IsAuth ? Visibility.Visible : Visibility.Collapsed;

                txtUserName.Text = UserData.User?.FIO ?? "";
            
        }

        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.NavigationService.Navigate(new OrderPage());
        }
    }
}
