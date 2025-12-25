using System;
using System.Collections.Generic;
using System.Text;

namespace _01_Genric_Methods_For_Array
{
    internal class ArrayUtils
    {
       public void Swap<T>(ref T item1 ,ref T item2)
       {
            T temp = item1;
            item1 = item2;
            item2 = temp;
       }

       //public void ReverseArray<T>(T[] arr)
       //{ 
       //     for(int i=0;i<arr.Length/2;i++)
       //     {
       //         Swap(ref arr[i],ref arr[arr.Length - i - 1]);
       //     }

       //}

       //Another Method
        public static void ReverseArray<T>(T[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;

            while(left<right)
            {
                T temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }

        }




        public static T FindMax<T>(T[] arr)where T:IComparable
        {
            T Max =arr[0];

            for (int i=0;i< arr.Length;i++)
            {
                Max = arr[0];
                if (arr[i].CompareTo(Max) > 0)
                {
                    Max = arr[i];
                }
            }
            return Max;
        }






    }
}
