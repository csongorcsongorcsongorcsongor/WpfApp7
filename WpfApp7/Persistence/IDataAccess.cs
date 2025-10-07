using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp7.Model;

namespace WpfApp7.Persistence
{
    public interface IDataAccess
    {
        Task<ColorEventArgs> Load(string path);

        Task Save(string path, ColorEventArgs colors);
    }
}
