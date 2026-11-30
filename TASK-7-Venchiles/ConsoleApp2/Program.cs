using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public interface IDrive
    {
        void Drive();
    }
    public abstract class Venchile
    {
        protected string brand;
        protected string model;
        protected int year;
        protected bool engine;

        public Venchile(string brand , string model , int year)
        {
            if(year <= 1920)
            {
                throw new ArgumentException("Invalid year for venchile");
            }
            else
            {
                this.brand = brand;
                this.model = model;
                this.year = year;
            }

        }

        public abstract void StartEngine();
        public abstract string GetInfo();

        public string Brand
        {
            get { return this.brand; }
        }
        public string Model
        {
            get { return this.model; }
        }
        public int Year
        {
            get { return this.year; }
        }
    }

    public class Car : Venchile , IDrive
    {
        protected int numberOfDoors;
        public Car(string brand, string model, int year,int numberOfDoors) : base(brand, model, year)
        {
            if(numberOfDoors <= 0)
            {
                throw new ArgumentException("Invalid amount of doors for car");
            }
            this.numberOfDoors = numberOfDoors;
        }

        public void Drive()
        {
            Console.WriteLine(@"
                      _____
                     /|_|_\`.__
                    (  o    o _\
                    =`-(_)--(_)-'   ~ ~ ~
            ");
        }

        public override void StartEngine()
        {
            if (this.engine)
            {
                Console.WriteLine("The engine was stoped");
            }
            else
            {
                Console.WriteLine("The engine was started");
            }

            this.engine = !this.engine;
        }
        public override string GetInfo()
        {
            return $"Brand: {this.brand} \n Model: {this.model} \n Year: {this.year} \n Number of doors: {this.numberOfDoors}";
        }

        public int NumberOfDoors
        {
            get { return this.numberOfDoors; }
        }
    }
    public class Motorcycle : Venchile , IDrive
    {

        protected bool hasSidecar;
        public override void StartEngine()
        {
            if (this.engine)
            {
                Console.WriteLine("The engine was stoped");
            }
            else
            {
                Console.WriteLine("The engine was started");
            }
            
            this.engine = !this.engine;
        }
        public override string GetInfo()
        {
            return $"Brand: {this.brand} \n Model: {this.model} \n Year: {this.year} \n Number of doors: {this.hasSidecar}";
        }
        public Motorcycle(string brand, string model, int year, bool hasSidecar) : base(brand, model, year)
        {
            this.hasSidecar = hasSidecar;
        }

        public void Drive()
        {
            Console.WriteLine(@"
                      __o
                    _`\<,_
                   (*)/ (*)   ~ ~ ~
            ");
        }
        public bool HasSidecar
        {
            get
            {
                return this.hasSidecar;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TASK3();
        }

        public static void TASK3()
        {
            Car car1 = new Car("Daihatsu","Copen",2002,2);
            Car car2 = new Car("MINI", "Cooper 4 Door", 2027, 4);

            Motorcycle mot1 = new Motorcycle("Honda", "Super club", 1956, false);
            Motorcycle mot2 = new Motorcycle("Suzuki", "V-Storm", 2004, true);

            car1.StartEngine();
            car2.StartEngine();
            mot1.StartEngine();
            mot2.StartEngine();

            Console.WriteLine("\n");
            
            Console.WriteLine(car1.GetInfo());
            Console.WriteLine(car2.GetInfo());
            Console.WriteLine(mot1.GetInfo());
            Console.WriteLine(mot2.GetInfo());

            Console.WriteLine("\nHow does get works in my code");
            Console.WriteLine("You can get any data by get but cant not use set");
            Console.WriteLine($"Car1 model: {car1.Model}");
            Console.WriteLine($"Car2 brand: {car1.Brand}");
            Console.WriteLine($"Mot1 year: {mot1.Year}");
            Console.WriteLine($"Mot2 has a side car: {mot2.HasSidecar}");
            Console.WriteLine($"Car2 humber of doors: {car2.NumberOfDoors}");
            Console.WriteLine("\nThis is how IDrive works for both of my classes");
            car1.Drive();
            mot1.Drive();
         }

    }
}
