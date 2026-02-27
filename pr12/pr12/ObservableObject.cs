using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr12
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void update([CallerMemberName] string sth = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(sth));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyname = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            update(propertyname);
            return true;
        }
    }
}
