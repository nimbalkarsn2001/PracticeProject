namespace PracticeProject
{
    internal class Program
    {

        public void add(int a, int b)
        {
            Console.WriteLine(a+b); 
        }

        public void add(float a,int b)
        {
            Console.WriteLine(a+b);
        }

      public  static void Main(string[] args)
        {
           Program obj = new Program();
        
        obj.add(1,2);
        obj.add(5.5f,3);   


           
        }
    }
}
