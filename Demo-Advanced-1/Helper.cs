using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Advanced_1
{
    public static class Helper <T> where T : IComparable<T>   // Constrain
    {


        public static void BubbleSort(T[] array)
        {
            if (array is not null)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    for(int j = 0; j < array.Length -1 -i ; j++)
                    {
                        if (array[j].CompareTo(array[j + 1]) > 0)
                            Swap(ref array[j], ref array[j + 1]);
                    }
                }
            }
        }




        /// <summary>
        /// EqualityIdComparer انا عامل ليها كلاس مخصوص بيقارن حاجه واحد بس اهو <- IEqualityComparer<T>
        /// الكام index بيرجع هو في ال id = id لو ال id بتقارن بين ال  method ال 
        /// </summary>
        public static int LinearSearch(T[] numbers, T value ,  IEqualityComparer<T> equalityComparer)
        {
            if (numbers.Length > 0)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (equalityComparer.Equals(numbers[i] , value))     
                        return i;
                }
                return -1;

            }
            return -1;
        }




        /// <summary>
        /// و ترجعو index بتشوف هو  index  بتبحث في ارري عن رقم ال 
        /// </summary>
        public static int LinearSearch(T[] numbers , T value)
        {
            if (numbers.Length > 0)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i].Equals(value))     //   ==  هنستخدمها هنا مكان ال == عشان مش كل الناس عندها ال.Equals
                        return i;
                }
                return -1;

            }
            return -1;
        }


        /// <summary>
        /// وبيتعمل بالطريقه دس Generics هو دا ال 
        /// </summary>
        public static void Swap(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }


        /// <summary>
        /// وكدا يعني Y مكان ال  X بتبدل ال
        /// </summary>
        //public static void Swap(ref int X , ref int Y) 
        //{
        //    int temp = X;
        //    X = Y;
        //    Y = temp;
        //}

        //public static void Swap(ref double X, ref double Y)
        //{
        //    double temp = X;
        //    X = Y;
        //    Y = temp;
        //}

        //public static void Swap(ref Point X, ref Point Y)
        //{
        //    Point temp = X;
        //    X = Y;
        //    Y = temp;
        //}

    }
}
