using System;

namespace TestDataGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            GeneratorFactory factory = new NameFactory();

            IDataGenerator generator = factory.CreateGenerator();

            Console.WriteLine("Сгенерированное имя:");
            Console.WriteLine(generator.Generate());

            ClientPrototype client = new ClientPrototype
            {
                Name = "Никита",
                Phone = "+7-999-111-22-33"
            };

            ClientPrototype clone = (ClientPrototype)client.Clone();

            Console.WriteLine();
            Console.WriteLine("Клонированный объект:");
            Console.WriteLine(clone.Name);
            Console.WriteLine(clone.Phone);

            Console.ReadLine();
        }
    }
}