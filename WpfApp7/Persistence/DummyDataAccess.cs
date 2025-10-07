using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp7.Model;

namespace WpfApp7.Persistence
{
    public class DummyDataAccess : IDataAccess
    {
        public Task<ColorEventArgs> Load(string path)
        {
            throw new NotImplementedException();
        }
        public Task Save(string path, ColorEventArgs colors)
        {
            throw new NotImplementedException();
        }
    }
}
