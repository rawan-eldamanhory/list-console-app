using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Program
    {
        static void Main(string[] args)
        {
            //create list
            List<string> cities = new List<string>();

            // adding elements in list
            cities.Add("New York");
            cities.Add("London");
            cities.Add("Mumbai");
            cities.Add("Chicago");

            //display content
            Console.WriteLine("Content of List : ");
            foreach (var city in cities)
                Console.WriteLine(city);

            //adding an array in a list
            string[] othercities = new string[3] { "Mumbai.", "London.", "New York." };
            cities.AddRange(othercities);

            Console.WriteLine("Content of List : ");
            foreach (var city in cities)    // New York London Mumbai Chicago
                Console.WriteLine(city);    // Mumbai.London. New York.

            //insert elements in list
            cities.Insert(1, "Chicago.");   //insert "Chicago." at index 1

            Console.WriteLine("Content of List : ");
            foreach (var city in cities)    // New York Chicago. London Mumbai Chicago
                Console.WriteLine(city);    // Mumbai.London. New York. 

            //remove elements from list
            cities.Remove("London");     // remove element London
            cities.RemoveAt(3);       // remove element at index 3

            Console.WriteLine("Content of List : ");
            foreach (var city in cities)    // New York Chicago. Mumbai 
                Console.WriteLine(city);    // Mumbai.London. New York.

            //check elements in list
            Console.WriteLine("The element (New York) is present in Sortedlist ? : " + 
                cities.Contains("New York"));    // True
            Console.WriteLine("The element (London) is present in Sortedlist ? : " +
                cities.Contains("London"));    // False

            Console.ReadKey();
        }
    }
}
