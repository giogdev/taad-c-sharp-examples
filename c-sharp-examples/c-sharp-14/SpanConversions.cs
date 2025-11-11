using net_core_10_examples.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{
    internal class SpanConversions : IExample
    {
        /*
         *  ***************************************************************************************************************************************************************
         *  If you don't know what Span<T> and ReadOnlySpan<T> are, please read this post on my blog: https://www.thinkasadev.com/en/discovering-spant/ 
         *  ***************************************************************************************************************************************************************
         */

        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - Span conversions");
            Console.WriteLine("***************************************");

            int[] myArray = { 1, 2, 3, 4, 5 };
            Console.WriteLine("myArray: " + string.Join(", ", myArray));

            //Implicit conversion from int[] to Span<int>
            Console.WriteLine("\nCalling ProcessSpan with an array (implicit conversion to Span<int>):");
            ProcessSpan(myArray); // --> Implicit conversion here

            //Implicit conversion from int[] to ReadOnlySpan<int>.
            Console.WriteLine("\nCalling ProcessReadOnlySpan with an array (implicit conversion to ReadOnlySpan<int>):");
            ProcessReadOnlySpan(myArray); // --> Implicit conversion here

            // Implicit conversion from Span<int> to ReadOnlySpan<int>.
            Span<int> myArraySpan = myArray;
            Console.WriteLine("\nCalling ProcessReadOnlySpan with a Span<int> (implicit conversion to ReadOnlySpan<int>):");
            ProcessReadOnlySpan(myArraySpan); // --> Implicit conversion here
        }


        // Method that accepts Span<T>
        private void ProcessSpan(Span<int> data)
        {
            Console.Write("  Data received in ProcessSpan: ");
            for (int i = 0; i < data.Length; i++)
            {
                Console.Write(data[i] + " ");
                data[i] *= 2; // --> It's possible to modify the data beause is "Span<T>" and not ReadOnlySpan<T>
            }
            Console.WriteLine("\n  Data modified in ProcessSpan: " + string.Join(", ", data.ToArray()));
        }

        // Method that accepts ReadOnlySpan<T>
        private void ProcessReadOnlySpan(ReadOnlySpan<int> data)
        {
            Console.Write("  Data received in ProcessReadOnlySpan: ");
            foreach (var item in data)
            {
                Console.Write(item + " ");
                // item *= 2; --> This would cause a compilation error because the span is read-only.
            }
            Console.WriteLine();
        }
    }
}
