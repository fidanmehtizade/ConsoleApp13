using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Net.Http.Headers;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student("Fidan Mehtizade", 18, "SE201");
            s.Introduce();

            BankAccount account = new BankAccount("John Doe", 1000.00m);

            account.ShowBalance();
            account.Deposit(500.00m);
            account.Withdraw(200.00m);
            account.ShowBalance();


            Car car1 = new Car("Toyota", "Camry", 2020, "White");
            Car car2 = new Car("Honda", " Civic", 2019, "Black");
            Car car3 = new Car(" Ford", " Mustang", 2021, "Red");


            car1.ShowInfo();
            car2.Start();
            car3.Stop();

            car2.ShowInfo();
            car2.Start();
            car3.Stop();

            car3.ShowInfo();
            car3.Start();
            car3.Stop();

            Person person = new Person("Fidan Mhetizade", 18);
            person.Name = "John";
            person.Age = -5;
            person.Age = 25;
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");

            Dog dog = new Dog("Rex", 3);
            dog.Eat();
            dog.Bark();

            Cat cat = new Cat("Tom", 2);
            cat.Eat();
            cat.Meow();

            Bird bird = new Bird("Tweety", 1);
            bird.Eat();
            bird.Fly();


            Developer developer = new Developer("Ali Mammadov", 2500m, "C#");
            Designer designer = new Designer("Zeynab Huseynova", 2000m, "C#");
            Manager manager = new Manager("Eli Mammadov", 3000m, "C#");

            developer.ShowDetails();
            designer.ShowDetails();
            manager.ShowDetails();





        }


        class Student
        {
            public string FullName { get; set; }
            public int Age { get; set; }
            public string Group { get; set; }
            public Student(string name, int age, string group)
            {
                FullName = name;
                Age = age;
                Group = group;
            }
            public void Introduce()
            {
                Console.WriteLine($"Hello, my name is {FullName}, I am  {Age} years old and I am in group  {Group} ");

            }
        }

        class Car
        {
            public string Brand { get; set; }
            public string Model { get; set; }
            public int Year { get; set; }

            public string Color { get; set; }

            public Car(string brand, string model, int year, string color)
            {
                Brand = brand;
                Model = model;
                Year = year;
                Color = color;


            }
            public void Start()
            {
                Console.WriteLine($"{Brand} {Model} is starting...");

            }
            public void Stop()
            {
                Console.WriteLine($"{Brand} {Model} is stopping...");
            }
            public void ShowInfo()
            {
                Console.WriteLine($"Brand: {Brand}, Model: {Model}, Year: {Year}, Color: {Color}");
            }
        }

        class BankAccount
        {
            public string AccountHolder { get; set; }
            public decimal Balance { get; set; }

            public BankAccount(string accountHolder, decimal balance)
            {
                AccountHolder = accountHolder;
                Balance = balance;

            }
            public void Deposit(decimal amount)
            {
                Balance += amount;
                Console.WriteLine($"Deposited: {amount}. New Balance: {Balance}");

            }
            public void Withdraw(decimal amount)
            {
                if (amount > Balance)
                {
                    Console.WriteLine("Not enough money");

                }
                else
                {
                    Balance -= amount;
                    Console.WriteLine($"{amount:C} withdrawn");
                }

            }
            public void ShowBalance()
            {
                Console.WriteLine($"Current Balance: {Balance}");

            }
        }

        class Person
        {
            private int age;
            public string Name { get; set; }

            public int Age
            {
                get { return age; }
                set
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Age cannot be negative.");
                    }
                    else
                    {
                        age = value;
                    }
                }
            }
            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }

        }

        class Animal
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public Animal(string name, int age)
            {
                Name = name;
                Age = age;

            }
            public void Eat()
            {
                Console.WriteLine($"{Name} is eating.");
            }

        }
        class Dog : Animal
        {
            public Dog(string name, int age) : base(name, age)
            {
            }
            public void Bark()
            {
                Console.WriteLine($"{Name} is barking.");
            }

        }
        class Cat : Animal
        {
            public Cat(string name, int age) : base(name, age)
            {
            }
            public void Meow()
            {
                Console.WriteLine($"{Name} is meowing.");
            }
        }
        class Bird : Animal
        {
            public Bird(string name, int age) : base(name, age)
            {
            }
            public void Fly()
            {
                Console.WriteLine($"{Name} is flying.");
            }
        }

        class Employee
        {
            public string FullName { get; set; }
            public decimal Salary { get; set; }

            public Employee(string fullName, decimal salary)
            {
                FullName = fullName;
                Salary = salary;

            }
            public void ShowInfo()
            {
                Console.WriteLine($"Full Name: {FullName}, Salary: {Salary}");
            }
        }

        class Developer : Employee
        {
            public string ProgrammingLanguage { get; set; }
            public Developer(string fullName, decimal salary, string programmingLanguage) : base(fullName, salary)
            {
                ProgrammingLanguage = programmingLanguage;
            }
            public void ShowDetails()
            {
                ShowInfo();
                Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
            }
        }
        class Designer : Employee
        {
            public string DesignTool { get; set; }
            public Designer(string fullName, decimal salary, string designTool) : base(fullName, salary)
            {
                DesignTool = designTool;
            }
            public void ShowDetails()
            {
                ShowInfo();
                Console.WriteLine($"Design Tool: {DesignTool}");
            }
        }
        class Manager : Employee
        {
            public string DesignTool { get; set; }

            public Manager(string fullName, decimal salary, string designTool) : base(fullName, salary)
            {
                DesignTool = designTool;
            }

            public void ShowDetails()
            {
                ShowInfo();
                Console.WriteLine($"Design Tool: {DesignTool}");
            }

        }
    }
}








