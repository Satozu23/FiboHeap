using Fibo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fibo
{
    public class FiboHeap
    {
        public int N { get; set; } //trenutni broj cvorova
        public Cvor? Min { get; set; }
        public Cvor? RootList { get; set; }
        public FiboHeap()
        {
            N = 0;
            Min = null;
            RootList = null;
        }
    }
}
