using System.ComponentModel;

namespace List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //list declare
            List<int> numbers= new List<int>();

            //Add() – একটিমাত্র item যোগ করা
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(40);


            //AddRange() – একাধিক item একসাথে যোগ
            numbers.AddRange(new List<int> {10,20,30,40,50,60,70,80,90});


            //Insert() – নির্দিষ্ট index এ যোগ
            numbers.Insert(1,5);


            //InsertRange() – নির্দিষ্ট index এ multiple data
            numbers.InsertRange(2,new List<int> {25,26 });

            Console.WriteLine("Capacity: " + numbers.Capacity);
            Console.WriteLine("Count: " + numbers.Count);

            // data access
            Console.WriteLine("one data access:");
            Console.WriteLine(numbers[0]);

            //All data access using for loop
            Console.WriteLine("\"All List using for loop =");
            for (int i = 0; i < numbers.Count; i++) { 
            
                Console.WriteLine(numbers[i]);
            
            }

            // Printing the initial list
            Console.WriteLine("Initial List: " + string.Join(", ", numbers));

            /*
             
            //Remove() – value দিয়ে remove
            numbers.Remove(10);

            //RemoveAt() – index দিয়ে remove
            numbers.RemoveAt(2);

            //RemoveAll() – condition দিয়ে remove
            numbers.RemoveAll(x=>x>60);  //60 এর বেশি সব delete হবে

            //Clear() – সব item মুছে ফেলা
            numbers.Clear();

            */

            //Contains() – আছে কিনা check
            bool exists = numbers.Contains(26);
            Console.WriteLine(exists);

            //IndexOf() – item এর index
            int index = numbers.IndexOf(26);
            Console.WriteLine(index);
            //LastIndexOf()
            int indexes = numbers.LastIndexOf(40);
            Console.WriteLine(indexes);

            // Printing the updated list
            Console.WriteLine("Updated List: " + string.Join(", ", numbers));


        }
    }
}
