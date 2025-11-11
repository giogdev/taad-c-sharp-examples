using net_core_10_examples.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{
    public class LambdaParameters : IExample
    {

        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - Lambda parameters without type");
            Console.WriteLine("***************************************");


            int parsedValue1 = 0;
            parse1("1", out parsedValue1);
            Console.WriteLine($"Parse of text old style \"1\": {parsedValue1}");

            int parsedValue2 = 0;
            parse2("2", out parsedValue2);
            Console.WriteLine($"Parse of text new style \"2\": {parsedValue2}");

            /*
             * Compiler is smart enought to infer types even if is not specified! In this case, passing integer 2, software doesn't compile
             * 
            parse2(2, out parsedValue3);
            Console.WriteLine($"Parse of text new style \"2\": {parsedValue3}");
            */
        }

        
        delegate bool TryParse<T>(string text, out T result);

        //Before C# 14, when you define a lambda expression, you must always specify the type of each parameter or let the compiler infer it.
        TryParse<int> parse2 = (string text, out int result) => Int32.TryParse(text, out result);

        //With C#14 , you can omit the type of the parameters in lambda expressions, and the compiler will infer them automatically.
        TryParse<int> parse1 = (       text, out result) => Int32.TryParse(text, out result);


        

    }
}
