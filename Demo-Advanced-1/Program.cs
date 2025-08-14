using Demo_Advanced_1.EmployeeEqualityComparer;
using System.Collections;

namespace Demo_Advanced_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Swap Example


            // ******************** by int ***************************

            //int x = 10, y = 20;

            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");
            //Helper.Swap<int>(ref x, ref y);           // <Point> دي تتشال عادي Helper.Swap<Point> يبقي مش لازم اعمل كدا function طول ما احنا بنتعامل مع
            //Console.WriteLine(" ----------- After Swapping --------");
            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");


            // ******************** by double ***************************

            //double x = 10.5, y = 20.7;

            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");
            //Helper.Swap<double>(ref x, ref y);         // <Point> دي تتشال عادي Helper.Swap<Point> يبقي مش لازم اعمل كدا function طول ما احنا بنتعامل مع
            //Console.WriteLine(" ----------- After Swapping --------");
            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");

            // ******************** by Point ***************************

            //Point x = new Point(10,20) , y = new Point(30,40) ;

            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");
            //Helper.Swap<Point>(ref x, ref y);           // <Point> دي تتشال عادي Helper.Swap<Point> يبقي مش لازم اعمل كدا function طول ما احنا بنتعامل مع
            //Console.WriteLine(" ----------- After Swapping --------");
            //Console.WriteLine($"X => {x}");
            //Console.WriteLine($"Y => {y}");

            #endregion

            #region Linear Search Example

            //int[] numbers = [9, 3, 2, 8, 7, 9, 5, 1];
            //int index = Helper<int>.LinearSearch(numbers, 7);
            //Console.WriteLine(index);   // index 4


            // ------------------------------ IEquatable ----------------------------

            //Employee[] employees =
            //[
            //    new Employee(1,"Ali",5000),
            //    new Employee(2,"Abdo",2000),
            //    new Employee(3,"Sayed",7000),
            //];
            ////// public override bool Equals ل override يشتغل لازم اعمل Employee عشتن الكود بتاع ال 

            //int index = Helper<Employee>.LinearSearch(employees, new Employee(3, "Sayed", 7000));
            //Console.WriteLine(index);


            // ------------------------- IEquality Comparer -----------------------

            //Employee[] employees =
            //[
            //    new Employee(1,"Ali",5000),
            //    new Employee(2,"Abdo",2000),
            //    new Employee(3,"Sayed",7000),
            //];

            ////// public override bool Equals ل override يشتغل لازم اعمل Employee عشتن الكود بتاع ال 

            //int index = Helper<Employee>.LinearSearch(employees, new Employee(3, "Ali", 7000), new EqualityIdComparer());
            //Console.WriteLine(index);

            #endregion

            #region Bubble Sort Example 

            //int[] numbers = [9, 6, 8, 7, 5, 10, 1, 2, 3, 4];

            //Helper<int>.BubbleSort(numbers);

            //foreach (var item in numbers)
            //{
            //    Console.Write(item + " ");
            //}


            //  ---------------------- Employee ----------------------------

            //Employee[] employees =
            //[
            //    new Employee(1,"Ali",5000),
            //    new Employee(2,"Abdo",2000),
            //    new Employee(3,"Sayed",7000),
            //];
            //Helper<Employee>.BubbleSort(employees);

            //foreach (var item in employees)
            //{
            //    Console.Write(item + " ");
            //}
            #endregion

        }
    }
}