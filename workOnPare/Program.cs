using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace workOnPare
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            Car car2 = new Car("Mercedes", "Benz");
            Car car3 = new Car("BMW", "M5", 2021, 50000);

            car1.Display();
            car2.Display();
            car3.Display();
        }

        class Car
        {
            public string Brand;
            public string Model;
            public int Year;
            public int Price;

            
            public Car(string brand, string model, int year, int price)
            {
                Brand = brand;
                Model = model;
                Year = year;
                Price = price;
                Console.WriteLine("Создана полная машина");
            }

            public Car(string brand, string model) : this(brand, model, 0, 0)
            {
                Console.WriteLine("Присвоен бренд и модель");
            }

            public Car() : this("Неизвестно", "Неизвестно", 0, 0)
            {
                Console.WriteLine("Создана машина по умолчанию");
            }

            public void Display()
            {
                Console.WriteLine($"Бренд: {Brand}, Модель: {Model}, Год: {Year}, Цена: {Price}");
            }
        }
    }
}