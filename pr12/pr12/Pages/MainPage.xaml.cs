using pr12.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace pr12.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UsersService service { get; set; } = new();

        public User? user { get; set; } = null;
        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Remake(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования!");
                return;
            }
            NavigationService.Navigate(new RedactPage(user));
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RedactPage());
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show($"Вы действительно хотите удалить запись {user.Name}?", "Удалить?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
                user = null;
            }
        }
    }
}