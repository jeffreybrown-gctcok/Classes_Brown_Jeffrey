namespace Classes_Brown_Jeffrey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //instantiate object
            Greetings g = new Greetings();
            //call function from other class
            g.Welcome();
            //call hello
            g.Hello("Jeff");
        }
    }
}
