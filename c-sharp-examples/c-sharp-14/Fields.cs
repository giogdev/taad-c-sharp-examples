using net_core_10_examples.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{
    public class Fields : IExample
    {
        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - token \"field \"");
            Console.WriteLine("***************************************");

            BeforeCS14 = "My value";
            WithCS14 = "My second value";


            Console.WriteLine($"Property set before C# 14: {BeforeCS14}");
            Console.WriteLine($"Property set with C# 14: {WithCS14}");
        }

        /// <summary>
        /// Before C#14 I should always set a private variable (in this case "_beforeCS14")
        /// </summary>
        private string _beforeCS14 = "";
        public string BeforeCS14
        {
            get => _beforeCS14;
            set => _beforeCS14 = (value ?? "Value il empty!");
        }

        /// <summary>
        /// With key "field" I can avoid to set a private variable. Field is managed by compiler.
        /// </summary>
        public string WithCS14
        {
            get;
            set => field = value ?? "Value il empty!";
        }

        
    }
}
