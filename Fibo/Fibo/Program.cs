using Fibo;
using System;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace Fibo
{
    public class Program
    {
        public static Cvor FibHeapInsert(FiboHeap H, int kljuc)
        {
            Cvor cvor = new Cvor(kljuc);
            cvor.Levo = cvor;
            cvor.Desno = cvor;
            MergeWithRootList(H, cvor);
            if (H.Min == null || cvor.Kljuc < H.Min.Kljuc)
                H.Min = cvor;
            H.N++;
            return cvor;
        }
        public static Cvor ExtractMin(FiboHeap H)
        {
            Cvor z = H.Min;
            if (z != null)
            {
                if (z.Dete != null)
                {
                    List<Cvor> dete = (from x in Iterate(z.Dete)
                                           select x).ToList();
                    foreach (Cvor i in dete)
                    {
                        MergeWithRootList(H, i);
                        i.Roditelj = null;
                    }
                }
                RemoveFromRootList(H, z);
                if (z == z.Desno)
                {
                    H.Min = null;
                    H.RootList = null;
                }
                else
                {
                    H.Min = z.Desno;
                    Consolidate(H);
                }
                H.N--;
            }
            return z;
        }
        public static void Consolidate(FiboHeap H)
        {
            int D = Convert.ToInt32(Math.Log(H.N) * 2);
            List<Cvor> A = new List<Cvor>();
            for (int i = 0; i < D; i++)
                A.Add(null);
            var cvorovi = (from w in Iterate(H.RootList)
                         select w).ToList();
            foreach (Cvor w in cvorovi)
            {
                var x = w;
                int d = x.Stepen;
                while (A[d] != null)
                {
                    var y = A[d];
                    if (x.Kljuc > y.Kljuc)
                    {
                        var tmp = x;
                        x = y;
                        y = tmp;
                    }
                    FibHeapLink(H, y, x);
                    A[d] = null;
                    d++;
                }
                A[d] = x;
            }
            for (int i = 0; i < A.Count; i++)
            {
                if (A[i] != null)
                    if (A[i].Kljuc < H.Min.Kljuc)
                        H.Min = A[i];
            }
        }

        public static void FibHeapLink(FiboHeap H, Cvor y, Cvor x)
        {
            RemoveFromRootList(H, y);
            y.Levo = y;
            y.Desno = y;
            MergeWithChildList(x, y);
            x.Stepen++;
            y.Roditelj = x;
            y.Oznacen = false;
        }

        public static void MergeWithRootList(FiboHeap H, Cvor cvor)
        {
            if (H.RootList == null)
                H.RootList = cvor;
            else
            {
                cvor.Desno = H.RootList;
                cvor.Levo = H.RootList.Levo;
                H.RootList.Levo.Desno = cvor;
                H.RootList.Levo = cvor;
            }
        }
        public static void RemoveFromRootList(FiboHeap H, Cvor cvor)
        {
            if (cvor == H.RootList)
                H.RootList = cvor.Desno;
            cvor.Levo.Desno = cvor.Desno;
            cvor.Desno.Levo = cvor.Levo;
        }
        public static void MergeWithChildList(Cvor roditelj, Cvor cvor)
        {
            if (roditelj.Dete == null)
            {
                roditelj.Dete = cvor;
            }
            else
            {
                cvor.Desno = roditelj.Dete.Desno;
                cvor.Levo = roditelj.Dete;
                roditelj.Dete.Levo.Desno = cvor;
                roditelj.Dete.Desno = cvor;
            }
        }
        public static IEnumerable<Cvor> Iterate(Cvor head)
        {
            Cvor cvor = head;
            Cvor stop = head;
            var flag = false;

            while (true)
            {
                if (cvor == stop && flag == true)
                    break;
                else if (cvor == stop)
                {
                    flag = true;
                }
                yield return cvor;
                cvor = cvor.Desno;
            }
        }
        public static void TransformToMaxHeap(FiboHeap heap)
        {
            foreach (var cvor in Iterate(heap.RootList))
            {
                cvor.Kljuc = -cvor.Kljuc;
            }

            List<Cvor> nodes = (from n in Iterate(heap.RootList) select n).ToList();
            heap.Min = nodes.FirstOrDefault();
            Consolidate(heap);

            foreach (var node in Iterate(heap.RootList))
            {
                node.Kljuc = -node.Kljuc;
            }
        }

        public static void Main(String[] args)
        {
            int a = 1;
            int b = 1000;
            int[] niz = { 1000, 10000 , 100000 , 1000000, 10000000 };
            int x1 = 10;
            int x2 = 100;
            

            FiboHeap heap = new FiboHeap();
            Random random = new Random();

            foreach (int N in niz)
            {
                Stopwatch stopwatch = new Stopwatch();
                heap = new FiboHeap();

                int k = random.Next(x1, x2 + 1);
                Console.WriteLine($"Izbacivanje najmanjeg element nakon svakih {k} dodatih brojeva");

                Console.WriteLine($"Generisem {N} nasumicnih brojeva i ubacujem ih u heap");
                for (int i = 0; i < N; i++)
                {
                    int broj = random.Next(a, b + 1);
                    FibHeapInsert(heap, broj);
                    if ((i + 1) % k == 0)
                    {
                        stopwatch.Start();
                        Cvor min = ExtractMin(heap);
                        stopwatch.Stop();
                        Console.WriteLine($"Uklonjen minimum: {min.Kljuc}");
                    }
                }
                Console.WriteLine($"Vreme potrebno nad {N} elemenata za ExtractMin funckiju je {stopwatch.ElapsedMilliseconds}ms\n");
            }

            Console.WriteLine($"Trenutni broj elemenata u heap-u: {heap.N}");

            Console.WriteLine("Pretvaram Min heap u Max heap");
            TransformToMaxHeap(heap);

        }
    }
}

