using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inhearatince_Learning_MasonSeale
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person steve = new Person();
            steve._name = "Steve";
            Console.WriteLine(steve._name);
            Student student = new Student();
            student._name = "Bill";
            Console.WriteLine(student._name);
            Console.ReadKey(true);

            Cat animal = new Cat();
            animal._animalName = "Cat";
            animal._favoirteFood = "fish";
            animal.Identify();
            animal.Temperment();

            animal.eat("fish");
            Dog dog = new Dog();
            dog._animalName = "Dog";
            dog.woof();
        }
    }
    class Person
    {
        public string _name;
    }

    class Student : Person
    {
        public float _grade;

    }
    class Animal
    {
        protected string _tester;
        public string _animalName;
        public string _favoirteFood;

        public virtual void eat(string food)
        {
            Console.WriteLine($"{_animalName} eats {food}");

            if(_favoirteFood != food)
            {
                return;
            }
            else
            {
                Console.WriteLine($"{_animalName} enjoyed it.");
            }
        }

    
    }
    class Dog : Animal
    {
        public void woof()
        {
            Console.WriteLine("the dog");
        }
    }
    class Cat : Animal
    {
        public void WriteCatName()
        {

        }
        public void Identify()
        {
            Console.WriteLine("the creature");
        }
        public void Temperment()
        {
            Console.WriteLine("Evil and insane");
        }
        public override void eat(string food)
        {
            Console.WriteLine($"the Creature Consumed the {food}");
        }
    }
    class A
    {
        protected int _int;
    }
    class B : A
    {
        public void writeit()
        {
            Console.WriteLine(_int);
        }
    }
    class enemy
    {
        protected int _hp = 100;
        public virtual void Takedamage(int amount)
        {
            _hp -= amount;
            if(_hp <= 0)
            {
                die();
            }
        }
        void die()
        {
            Console.WriteLine("died");
        }
    }
    class armoredEnemy : enemy
    {
        int armor = 3;
        public override void Takedamage(int amount)
        {
            amount -= armor;
            base.Takedamage(amount);
           
        }
    }
}
