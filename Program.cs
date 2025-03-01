namespace Diar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Zaznam zaznam = new Zaznam(DateTime.Now, "vstavej");
            //Console.WriteLine(zaznam);

            Diar diar = new Diar();

            diar.Create();
            diar.Read();
        }
    }
}
