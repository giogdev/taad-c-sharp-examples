using net_core_10_examples.interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace net_core_10_examples.c_sharp_14
{

    #region Example classes

    public class Lightsaber
    {
        public Guid Id { get; set; }

        public int NumberOfFights { get; set; } = 0;

        //Main kyber, always present
        public KyberCristal mainCristal { get; set; }

        //Optional second kyber for double-bladed lightsabers
        public KyberCristal? secondCristal { get; set; }
    }

    public class KyberCristal(int id, string color)
    {
        public int Id { get; } = id;
        public string Color { get; set; } = color;
    }

    #endregion


    public class NullAssignments : IExample
    {
        public void RunExample()
        {
            Console.WriteLine("\n***************************************");
            Console.WriteLine("C# 14 - Null assignments");
            Console.WriteLine("***************************************");

            //My object with only one kyber cristal
            Lightsaber myLightsaber = new Lightsaber()
            {
                Id = Guid.NewGuid(),
                mainCristal = new KyberCristal(1, "Blue")
            };


            //Before C# 14, if we want to assign something to a nullable property, we should always check if object is not null
            if(myLightsaber.secondCristal != null)
            {
                myLightsaber.secondCristal?.Color = "green";
            }


            //With C#14 this is managed by the compiler. If secondCristal is empty no exception was raised
            myLightsaber.secondCristal?.Color = "green";


            // ********************************************
            // Other example
            // ********************************************

            Lightsaber? myNewLightSaber = null;

            if (myNewLightSaber is not null)
            {
                myNewLightSaber.mainCristal = new KyberCristal(123213, "Green");
            }

            myNewLightSaber?.mainCristal = new KyberCristal(123213, "Green");

            Console.WriteLine($"Lightsaber is instantiated: {(myNewLightSaber is not null)}");

            //I can also use += and -= operators without raise exception, but NOT ++ and --
            myNewLightSaber?.NumberOfFights += 1;
            //myNewLightSaber?.NumberOfFights++; // This will raise a compile error

            Console.WriteLine($"Number of fights: {(myNewLightSaber?.NumberOfFights.ToString() ?? "uninstantiated object (without exception!)")}");
        }
    }
}
