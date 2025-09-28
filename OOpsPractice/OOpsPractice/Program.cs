using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOpsPractice
{
    class Employee
    {
        public String name;
        public int age;
        public int id;
        public Employee(String name, int age, int id)
        {
            this.name = name;
            this.age = age;
            this.id = id;
        }
        public void displayInfo(String name, int age, int id)
        {
            Console.WriteLine($"Name: {name} Age: {age} Id: {id}");
        }
    }

    //Inheritance
    class Animal
    {
        public void eat()
        {
            Console.WriteLine("Animal eats");
        }
    }

    class Dog : Animal
    {
        public void barks()
        {
            Console.WriteLine("Dog barks");
        }
    }

    //Abstraction
    abstract class Phone
    {
        public abstract void camera();
        public void fmRadio()
        {
            Console.WriteLine("Normal method in anstract class");
        }
    }

    class SmartPhone : Phone
    {
        public override void camera()
        {
            Console.WriteLine("This is camera in a smart phone");
        }
    }

    //Interface

    interface AnimalInterface
    {
        void eats();
        void sleeps();
    }

    class Cat : AnimalInterface
    {
        public void eats()
        {
            Console.WriteLine("Cat eats");
        }
        public void sleeps()
        {
            Console.WriteLine("Cat sleeps");
        }
    }

    //Encapsulation
    class CarModel
    {
        private string modelName;
        private int modelPrice;
        private bool isDoublemachine;

        public string getAndSetName
        {
            get{ return modelName; }
            set{ modelName = value; }
        }

        public int getAndSetPrice
        {
            get { return modelPrice; }
            set { modelPrice = value; }
        }

        public bool isDouble
        {
            get { return isDoublemachine; }
            set { isDoublemachine = value; }
        }
    }

    //Polymorphism
    class MethodOverriding
    {
        public virtual void greet()
        {
            Console.WriteLine("Greeting good day");
        }
    }

    class Human1 : MethodOverriding
    {
        public override void greet()
        {
            Console.WriteLine("Huma1 greets");
        }
    }

    class Human2 : MethodOverriding
    {
        public override void greet()
        {
            Console.WriteLine("Huma2 greets");
        }
    }

    class MethodOverloading
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }
    }


    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.ReadLine();
            Console.WriteLine("Classes and Objects");
            Employee emp = new Employee("Some name", 34, 6675);
            emp.displayInfo(emp.name, emp.age, emp.id);

            Dog dog = new Dog();
            dog.eat();
            dog.barks();

            SmartPhone sm = new SmartPhone();
            sm.camera();
            sm.fmRadio();

            Cat cat = new Cat();
            cat.eats();
            cat.sleeps();

            CarModel cm = new CarModel();
            cm.getAndSetName = "BMW";
            cm.getAndSetPrice = 20000;
            cm.isDouble = true;
            Console.WriteLine(cm.getAndSetName);
            Console.WriteLine(cm.getAndSetPrice);
            Console.WriteLine(cm.isDouble);

            MethodOverriding md = new MethodOverriding();
            md.greet();
            MethodOverriding md1 = new Human1();
            md1.greet();
            MethodOverriding md2 = new Human2();
            md2.greet();

            MethodOverloading ml = new MethodOverloading();
            Console.WriteLine(ml.Add(1,4));
            Console.WriteLine(ml.Add(1, 4, 8));

            Console.ReadLine();
        }
    }
}
