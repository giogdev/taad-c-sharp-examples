using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{
    /// <summary>
    /// In this example you can see how to define extension members for IEnumerable<T>.
    /// </summary>
    internal class ExtensionsMembers : interfaces.IExample
    {
        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - Extension members (functions and properties)");
            Console.WriteLine("***************************************");

            IEnumerable<int> myList = new List<int> { 1, 2, 3 };
            IEnumerable<int> mySecondList = new List<int> { 4, 5, 6 };

            Console.WriteLine($"My list contains {myList.Count()} elements ({(myList.PrintAllElements())})");
            Console.WriteLine($"My second list contains {myList.Count()} elements ({(mySecondList.PrintAllElements())})");
            Console.WriteLine($"(My list) Enumerable IsEmpty property: {(myList.ThereAreNoElements ? "true" : "false")}");

            Console.WriteLine($"My list contains {myList.MyCustomWhere(x=> x % 2 == 0).Count()} even elements ({(myList.MyCustomWhere(x => x % 2 == 0).PrintAllElements())})");
            Console.WriteLine($"My list first and last elements: {myList.GetFirstAndLastElement().First()}, {myList.GetFirstAndLastElement().Last()}");

            //Combine 2 list with CombineCustom() static method
            IEnumerable<int> combinedLists = IEnumerable<int>.CombineCustom(myList, mySecondList);
            Console.WriteLine($"First list and second list combined, new list contains {combinedLists.Count()} elements ({(combinedLists.PrintAllElements())})");

            //Combine 2 list with + operator
            IEnumerable<int> combinedLists2 = myList + mySecondList;
            Console.WriteLine($"First list and second list combined with + operator, {combinedLists2.Count()} elements ({(combinedLists2.PrintAllElements())})");

            //Remove from myList (1,2,3) all elements present in the new list {1,7,2}. Should remain only number 3
            IEnumerable<int> combinedLists3 = myList - new List<int> { 1, 7, 2 };
            Console.WriteLine($"Difference between list combined with + operator, {combinedLists3.Count()} elements ({(combinedLists3.PrintAllElements())})");
        }
    }

    public static class Enumerable
    {
        // Extension of IEnumerable<T> 
        extension<TSource>(IEnumerable<TSource> source)
        {
            // [Extension property] Example of custom property
            public bool ThereAreNoElements => !source.Any();

            // [Extension method] Example of custom Where implementation
            public IEnumerable<TSource> MyCustomWhere(Func<TSource, bool> predicate) 
            { 
                //source is a parameter of extension
                foreach(var item in source)
                {
                    //predicate is the function passed (es you do with LINQ)
                    if(predicate(item))

                        yield return item;
                }
            }

            // [Extension method] Example of custom function
            public IEnumerable<TSource> GetFirstAndLastElement()
            {
                if (source.Count() == 0)
                    yield break;
                else if (source.Count() == 1)
                    yield return source.First();
                else
                {
                    yield return source.First();
                    yield return source.Last();
                }
            }

            // [Extension method] Example of custom function
            public string PrintAllElements()
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("[");
                foreach (var item in source)
                {
                    sb.Append(item?.ToString() ?? "");
                    sb.Append(", ");
                }
                return sb.ToString().TrimEnd(' ', ',') + "]";

            }
        }

        // extension block, with a receiver type only
        extension<TSource>(IEnumerable<TSource>) // static extension members for IEnumerable<Source>
        {
            //[Static extension method] Example of static custom function
            public static IEnumerable<TSource> CombineCustom(IEnumerable<TSource> first, IEnumerable<TSource> second) 
            {
                foreach (var item in first)
                   yield return item;

                foreach (var item in second)
                    yield return item;
            }

            // Redefined + operator for IEnumerable<T>
            public static IEnumerable<TSource> operator +(IEnumerable<TSource> first, IEnumerable<TSource> second) => first.Concat(second);

            // Redefined - operator for IEnumerable<T>
            public static IEnumerable<TSource> operator -(IEnumerable<TSource> first, IEnumerable<TSource> second)
            {
                foreach(var item in first)
                {
                    if (!second.Contains(item))
                        yield return item;
                }
            }
        }
    }
}
