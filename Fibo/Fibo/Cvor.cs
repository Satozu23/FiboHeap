using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fibo
{
    public class Cvor
    {
        public int Kljuc { get; set; }
        public bool FindFlag { get; set; }
        public Cvor? Roditelj { get; set; }
        public Cvor? Dete { get; set; }
        public Cvor? Levo { get; set; }
        public Cvor? Desno { get; set; }
        public int Stepen { get; set; }
        public bool Oznacen { get; set; }
        public Cvor(int key)
        {
            Kljuc = key;
            Stepen = 0;
            Oznacen = false;
            Roditelj = null;
            Dete = null;
            Levo = null;
            Desno = null;
        }
    }
}
