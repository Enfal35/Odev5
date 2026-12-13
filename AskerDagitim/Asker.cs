using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskerDagitim
{
    class Asker
    {
        public string Ad;
        public string Bolge;
        public override string ToString()
        {
            return this.Ad + "-" + this.Bolge;
        }
    }
}
