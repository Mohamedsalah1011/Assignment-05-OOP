namespace InterFace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ICircle c = new Circle(3);
            IRectangle r = new Rectangle(4, 5);

            c.DisplayShapeInfo();
            r.DisplayShapeInfo();

           
            IShape[] shapes = { c, r };
            Console.WriteLine("Looping through shapes array:");
            foreach (var s in shapes)
            {
                s.DisplayShapeInfo();
            }
        }
    }
}
