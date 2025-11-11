using net_core_10_examples.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{
    internal class NameOf : IExample
    {
        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - \"nameof\"");
            Console.WriteLine("***************************************");

            Console.WriteLine($"nameof(List<int>) = {nameof(List<int>)}");
            Console.WriteLine($"nameof(Dictionary<string, int>) = {nameof(Dictionary<string, int>)}");

            Console.WriteLine($"Not working before C# 14:");
            Console.WriteLine($"nameof(List<>) = {nameof(List<>)}");
            Console.WriteLine($"nameof(Dictionary<,>) = {nameof(Dictionary<,>)}");
        }
    }
}
