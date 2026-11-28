namespace DemoOOP
{
    public abstract class Shape
    {
        public int Height {  get; set; }
        public int Width { get; set; } 
        public virtual void Draw()
        {
            Console.WriteLine("Performance  base class Drawing task");
        }
        public void Print()
        {
            Console.WriteLine("Performance  base class Printing task");
        }
        public abstract void Display();
    }
    public class Circle : Shape
    {
        public override void Display()
        {
            Console.WriteLine("Display from Circle");
        }

        public override void Draw()
        {
            Console.WriteLine("Draw from Circle");
        }
    }
    public class Rectangle : Shape
    {
        public override void Display()
        {
            Console.WriteLine("Display from Rectangle");
        }

        public override void Draw()
        {
            Console.WriteLine("Draw from Rectangle");
        }
        public new void Print()
        {
            Console.WriteLine("This is Print from Rectangle");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Shape p = new Circle();
            p.Draw();
            p.Display();
            p.Print();
            Rectangle r=new Rectangle ();
            r.Draw();
            r.Display();
            r.Print();
        }
    }
}
