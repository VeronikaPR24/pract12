using pr12.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12.Services
{
    public class RolesService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Role> Roles { get; set; } = new();

        public RolesService()
        {
            GetAll();
        }

        public void GetAll()
        {
            var roles = _db.Roles.ToList();
            Roles.Clear();
            foreach (var role in roles)
            {
                Roles.Add(role);
            }
        }

        public void Add(Role role)
        {
            var _role = new Role
            {
                Title = role.Title
            };
            _db.Roles.Add(_role);
            _db.SaveChanges();
            Roles.Add(_role);
        }

        public int Commit() => _db.SaveChanges();

        public void Remove(Role role)
        {
            _db.Roles.Remove(role);
            if (Commit() > 0 && Roles.Contains(role))
                Roles.Remove(role);
        }
    }
}