//using System;
//using System.Threading;

//class DeadlockDemo
//{
//    static void Main()
//    {
//        object locker1 = new object();
//        object locker2 = new object();

//        Thread t1 = new Thread(() =>
//        {
//            lock (locker1)
//            {
//                Console.WriteLine("T1 -> Resurs1 alındı");
//                Thread.Sleep(300);
//                lock (locker2)
//                {
//                    Console.WriteLine("T1 -> Resurs2 alındı");
//                    Console.WriteLine("T1 əməliyyatı icra edir...");
//                }
//            }
//        });

//        Thread t2 = new Thread(() =>
//        {
//            lock (locker2)
//            {
//                Console.WriteLine("T2 -> Resurs2 alındı");
//                Thread.Sleep(300);
//                lock (locker1)
//                {
//                    Console.WriteLine("T2 -> Resurs1 alındı");
//                    Console.WriteLine("T2 əməliyyatı icra edir...");
//                }
//            }
//        });

//        t1.Start();
//        t2.Start();

//        t1.Join();
//        t2.Join();
//    }
//}


//class MonitorDemo
//{
//    static readonly object gate = new object();
//    static int counter = 0;

//    static void Increase()
//    {
//        for (int i = 0; i < 5; i++)
//        {
//            Monitor.Enter(gate);
//            try
//            {
//                counter++;
//                Console.WriteLine($"{Thread.CurrentThread.Name} artırdı -> Counter = {counter}");
//            }
//            finally
//            {
//                Monitor.Exit(gate);
//            }
//            Thread.Sleep(150);
//        }
//    }

//    static void Main()
//    {
//        Thread x = new Thread(Increase) { Name = "Worker-1" };
//        Thread y = new Thread(Increase) { Name = "Worker-2" };

//        x.Start();
//        y.Start();

//        x.Join();
//        y.Join();

//        Console.WriteLine($"Son nəticə: {counter}");
//    }
//}
