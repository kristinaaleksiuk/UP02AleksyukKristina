using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Toy
{
    public static class Core
    {
        private static ToyEntities _context;

        public static ToyEntities Context
        {
            get
            {
                if (_context == null)
                    _context = new ToyEntities();
                return _context;
            }
        }
    }
}