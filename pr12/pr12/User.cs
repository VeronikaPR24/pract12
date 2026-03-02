using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr12
{
    public class User : ObservableObject
    {
        private int _id;
        private string _login;
        private string _name;
        private string _email;
        private string _password;
        private DateTime _createdAt;
        private int? _roleId;
        private Role _role;
        private UserProfile _profile;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value);
        }

        public int? RoleId
        {
            get => _roleId;
            set => SetProperty(ref _roleId, value);
        }

        public Role Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        public UserProfile Profile
        {
            get => _profile;
            set => SetProperty(ref _profile, value);
        }
    }
}