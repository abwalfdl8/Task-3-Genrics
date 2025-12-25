namespace _01_Genric_Methods_For_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nArr = [1, 2, 3, 4, 5, 6];
            string[] sArr = ["Ahmed", "Mohamed", "Ali", "Hussein"];
            char[] cArr = ['A', 'B', 'C', 'D'];
            double[] dArr = [5.5, 2.3, 4.6, 4.9];


            Console.WriteLine("-------------Reverse Array Of Int-------------");

            // arrayUtils.ReverseArray<int>(nArr);
            ArrayUtils.ReverseArray(nArr);
            foreach (int n in nArr)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("-------------Reverse Array Of String-------------");
           
            //arrayUtils.ReverseArray<string>(sArr);
            ArrayUtils.ReverseArray(sArr);
            foreach (string s in sArr)
            {
                Console.WriteLine(s);
            }

            Console.WriteLine("-------------Reverse Array Of Double-------------");
            ArrayUtils.ReverseArray(dArr);
            foreach (double d in dArr)
            {
                Console.WriteLine(d);
            }

            Console.WriteLine("------------Find Max In Array Of Int------------");

            int Max=ArrayUtils.FindMax<int>(nArr);
            Console.WriteLine($"Max : {Max}");

            Console.WriteLine("------------Find Max In Array Of String------------");
            string Max2 = ArrayUtils.FindMax<string>(sArr);
            Console.WriteLine($"Max : {Max2}");

            Console.WriteLine("------------Find Max In Array Of Char------------");
            char Max3=ArrayUtils.FindMax<char>(cArr);
            Console.WriteLine($"Max : {Max3}");

            Console.WriteLine("------------Find Max In Array Of Double------------");
            double Max4 = ArrayUtils.FindMax(dArr);
            Console.WriteLine($"Max : {Max4}");

             
        }
    }
}
