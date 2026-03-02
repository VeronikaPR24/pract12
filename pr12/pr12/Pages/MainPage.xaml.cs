using pr12.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        public User? user { get; set; }

        public MainPage()
        {
            InitializeComponent();
        }

        private void RoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoleFilterComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string tag = selectedItem.Tag.ToString();
                if (tag == "0")
                {
                    service.GetAll();
                }
                else
                {
                    string roleName = selectedItem.Content.ToString();
                    var allUsers = service.GetAllWithFilter();
                    service.Users.Clear();

                    foreach (var user in allUsers)
                    {
                        if (user.Role?.Title == roleName)
                        {
                            service.Users.Add(user);
                        }
                    }
                }
            }
        }

        private void ClearFilter(object sender, RoutedEventArgs e)
        {
            RoleFilterComboBox.SelectedIndex = 0;
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RedactPage());
        }

        private void Remake(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            NavigationService.Navigate(new RedactPage(user));
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            if (MessageBox.Show($"Удалить {user.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);

                if (RoleFilterComboBox.SelectedIndex > 0)
                {
                    RoleFilter_SelectionChanged(null, null);
                }
            }
        }
    }
}