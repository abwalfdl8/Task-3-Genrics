using System.Net.Http.Headers;

namespace _02_Genric_Class_Cashe
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Cache<int, string> cache = new Cache<int, string>(3);

            cache.Add(1, "A");
            cache.Add(2, "B");
            cache.Add(3, "C");

            cache.Get(1);

            cache.Add(4, "D");

            try
            {
                cache.Get(2);
            }
            catch (Exception ex)
            {
                {
                    Console.WriteLine(ex.Message);
                }

            }

        


          
        }
    }
}
