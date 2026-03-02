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
    /// Логика взаимодействия для RedactPage.xaml
    /// </summary>
    public partial class RedactPage : Page
    {
        private UsersService _service = new();
        public RolesService _roleService { get; set; } = new();
        public User _user { get; set; }
        private bool isEdit = false;

        public RedactPage(User? editUser = null)
        {
            InitializeComponent();
            if (editUser != null)
            {
                _user = editUser;
                isEdit = true;
            }
            else
            {
                _user = new User();
                isEdit = false;
            }

            if (_user.Profile == null)
                _user.Profile = new UserProfile();

            DataContext = this;
            LoadUserData();
        }

        private void LoadUserData()
        {
            LoginBox.Text = _user.Login;
            NameBox.Text = _user.Name;
            EmailBox.Text = _user.Email;
            DatePicker.SelectedDate = _user.CreatedAt;

            if (_user.Profile != null)
            {
                AvatarUrlBox.Text = _user.Profile.AvatarUrl ?? "";
                PhoneBox.Text = _user.Profile.Phone ?? "";
                BioBox.Text = _user.Profile.Bio ?? "";

                if (_user.Profile.Birthday != null && _user.Profile.Birthday != DateTime.MinValue)
                    BirthdayPicker.SelectedDate = _user.Profile.Birthday;
            }

            if (_user.Role != null && RoleCombo.ItemsSource != null)
            {
                foreach (var item in RoleCombo.Items)
                {
                    if (item is Role role && role.Id == _user.Role.Id)
                    {
                        RoleCombo.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void save(object sender, RoutedEventArgs e)
        {
            ClearAllErrors();
            _user.Login = LoginBox.Text;
            _user.Name = NameBox.Text;
            _user.Email = EmailBox.Text;
            _user.CreatedAt = DatePicker.SelectedDate ?? DateTime.Now;

            if (_user.Profile == null)
                _user.Profile = new UserProfile();

            _user.Profile.AvatarUrl = AvatarUrlBox.Text;
            _user.Profile.Phone = PhoneBox.Text;
            _user.Profile.Bio = BioBox.Text;

            if (BirthdayPicker.SelectedDate.HasValue)
                _user.Profile.Birthday = BirthdayPicker.SelectedDate.Value;

            if (RoleCombo.SelectedItem is Role selectedRole)
            {
                _user.Role = selectedRole;
                _user.RoleId = selectedRole.Id;
            }

            if (!isEdit)
            {
                _user.Password = PasswordBox.Password;
            }

            bool isValid = true;
            if (string.IsNullOrWhiteSpace(_user.Login))
            {
                ShowError(LoginBox, LoginError, "Логин обязателен");
                isValid = false;
            }
            else if (_user.Login.Length < 5)
            {
                ShowError(LoginBox, LoginError, "Логин должен быть минимум 5 символов");
                isValid = false;
            }
            else
            {
                bool loginExists = false;
                foreach (var user in _service.Users)
                {
                    if (user.Login.ToLower() == _user.Login.ToLower())
                    {
                        if (!isEdit || (isEdit && user.Id != _user.Id))
                        {
                            loginExists = true;
                            break;
                        }
                    }
                }

                if (loginExists)
                {
                    ShowError(LoginBox, LoginError, "Логин уже существует");
                    isValid = false;
                }
            }

            if (string.IsNullOrWhiteSpace(_user.Name))
            {
                ShowError(NameBox, NameError, "Имя обязательно");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(_user.Email))
            {
                ShowError(EmailBox, EmailError, "Email обязателен");
                isValid = false;
            }
            else if (!_user.Email.Contains("@"))
            {
                ShowError(EmailBox, EmailError, "Email должен содержать @");
                isValid = false;
            }
            else
            {
                bool emailExists = false;
                foreach (var user in _service.Users)
                {
                    if (user.Email.ToLower() == _user.Email.ToLower())
                    {
                        if (!isEdit || (isEdit && user.Id != _user.Id))
                        {
                            emailExists = true;
                            break;
                        }
                    }
                }

                if (emailExists)
                {
                    ShowError(EmailBox, EmailError, "Email уже существует");
                    isValid = false;
                }
            }

            if (!isEdit)
            {
                if (string.IsNullOrWhiteSpace(_user.Password))
                {
                    ShowError(PasswordBox, PasswordError, "Пароль обязателен");
                    isValid = false;
                }
                else if (_user.Password.Length < 8)
                {
                    ShowError(PasswordBox, PasswordError, "Пароль должен быть минимум 8 символов");
                    isValid = false;
                }
                else
                {
                    bool hasDigit = false;
                    bool hasUpper = false;
                    bool hasLower = false;

                    foreach (char c in _user.Password)
                    {
                        if (char.IsDigit(c))
                            hasDigit = true;
                        else if (char.IsUpper(c))
                            hasUpper = true;
                        else if (char.IsLower(c))
                            hasLower = true;
                    }

                    if (!hasDigit || !hasUpper || !hasLower)
                    {
                        ShowError(PasswordBox, PasswordError, "Пароль должен содержать цифры, заглавные и строчные буквы");
                        isValid = false;
                    }
                }
            }

            if (_user.CreatedAt.Date < DateTime.Now.Date)
            {
                ShowError(DatePicker, DateError, "Дата не может быть раньше сегодняшнего дня");
                isValid = false;
            }

            if (!isValid)
                return;

            try
            {
                if (isEdit)
                {
                    _service.Commit();
                    MessageBox.Show("Данные обновлены", "Успех");
                }
                else
                {
                    _service.Add(_user);
                    MessageBox.Show("Пользователь добавлен", "Успех");
                }

                NavigationService.GoBack();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка при сохранении", "Ошибка");
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!isEdit && sender is PasswordBox passwordBox)
            {
                _user.Password = passwordBox.Password;
            }
        }

        private void ClearAllErrors()
        {
            LoginError.Visibility = Visibility.Collapsed;
            NameError.Visibility = Visibility.Collapsed;
            EmailError.Visibility = Visibility.Collapsed;
            PasswordError.Visibility = Visibility.Collapsed;
            DateError.Visibility = Visibility.Collapsed;
        }

        private void ShowError(Control control, TextBlock errorBlock, string message)
        {
            if (control != null)
                control.BorderBrush = System.Windows.Media.Brushes.Red;

            if (errorBlock != null)
            {
                errorBlock.Text = message;
                errorBlock.Visibility = Visibility.Visible;
            }
        }
    }
}