using System;



namespace MultipleĪnheritance
{
    interface IFlyable
    {
               void Fly();
    }
    interface ISwimmable
    {
               void Swim();
    }


    // this is the derived class that implements both interfaces

    class Bird : IFlyable, ISwimmable
    {
        public void Fly()
        {
           Console.WriteLine("The bird is flying.");
        }

        public void Swim()
        {
            Console.WriteLine("The bird is swimming.");
        }     
    }


    class Program
    {
        static void Main(string[] args)
        {
            Bird myBird = new Bird();
            myBird.Fly();
            myBird.Swim();
        }
    }
}