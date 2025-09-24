using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JsonTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person originalPerson = new Person
            {
                Name = "Titus Phan",
                Age = 23
            };

            string jsonString = JsonSerializer.Serialize(originalPerson);
            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(jsonString);

            Console.WriteLine();

            Person deserializedPerson = JsonSerializer.Deserialize<Person>(jsonString);
            Console.WriteLine("Deserialized Object:");
            Console.WriteLine($"Name: {deserializedPerson.Name}, Age: {deserializedPerson.Age}");
        }
    }
}
