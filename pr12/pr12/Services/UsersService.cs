using Microsoft.EntityFrameworkCore;
using pr12.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace pr12.Services
{
    public class UsersService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UsersService()
        {
            GetAll();
        }

        public void Add(User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                RoleId = user.Role?.Id ?? null
            };

            _db.Users.Add(_user);
            _db.SaveChanges();

            if (user.Profile != null && (!string.IsNullOrWhiteSpace(user.Profile.AvatarUrl) || !string.IsNullOrWhiteSpace(user.Profile.Phone) || !string.IsNullOrWhiteSpace(user.Profile.Bio) || user.Profile.Birthday != default))
            {
                user.Profile.UserId = _user.Id;
                _db.Profiles.Add(user.Profile);
                _db.SaveChanges();
                _user.Profile = user.Profile;
            }

            Users.Add(_user);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users
                .Include(u => u.Role)
                .Include(u => u.Profile)
                .ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove(User user)
        {
            _db.Users.Remove(user);
            if (Commit() > 0 && Users.Contains(user))
                Users.Remove(user);
        }

        public List<User> GetAllWithFilter()
        {
            return _db.Users
                .Include(u => u.Role)
                .Include(u => u.Profile)
                .ToList();
        }
    }
}