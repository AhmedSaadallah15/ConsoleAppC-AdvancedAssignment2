using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace ConsoleAppC_AdvancedAssignment2;

public class Program
{
    static void Main(string[] args)
    {

        #region Num1

        static void GetListOfNumbers()
        {
            List<int> list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };


            var res = Utilites.GetNumbers(list, 5);

            foreach (int i in res)
            {
                // all numbers bigger than 5
                Console.WriteLine(i);
            }
        }

        // GetListOfNumbers();
        #endregion


        #region Num2

        static void GetListEquals()
        {
            List<int> list = new List<int> { 1, 3, 2, 3, 4 };
            List<int> list2 = new List<int> { 1, 3, 2, 3, 1 };

            var res = Utilites.IsEqual(list);
            var res2 = Utilites.IsEqual(list2);


            Console.WriteLine(res); // false
            Console.WriteLine(res2); // true

        }
        //   GetListEquals();
        #endregion


        #region Num3

        static void Reverse()
        {

            Queue<int> q = new Queue<int>();
            q.Enqueue(1);
            q.Enqueue(2);
            q.Enqueue(3);
            q.Enqueue(4);

            Utilites.ReverseToStack(q);

            foreach (int i in q)
            {
                Console.WriteLine(i);
            }




        }

        // Reverse();
        #endregion


        #region Num4


        static void CheckStack()
        {
            string input = "[()]{}";

            bool result = Utilites.IsBalanced(input);

            Console.WriteLine(result);
        }

        //CheckStack()
        #endregion


        #region Num5

        static void duplicate()
        {
            List<int> list = new List<int> { 1, 2, 3, 4, 5, 5, 6, 6 };


          var res =  Utilites.RemoveDuplicate(list);

            foreach (var i in res)
            {
                Console.WriteLine(i);
            }

        }

        // duplicate();
        #endregion


        #region Num6

        static void RemoveOdd()
        {

            List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };

          var newList =  Utilites.RemoveOddNumbers(list);


            foreach(var i in newList)
            {
                Console.WriteLine(i);
            }

        }

        // RemoveOdd();

        #endregion

        #region Num7
        static void Queue()
        {
            Queue<object> queue = new Queue<object>();

            queue.Enqueue(1);
            queue.Enqueue("Ahmed");
            queue.Enqueue(5.28);

            foreach (var i in queue)
            {
                Console.WriteLine(i);
            }

        }
        //Queue();
        #endregion


        #region Num8

        static void SearchForTheTarget()
        {
            Stack<int> stack = new Stack<int>();

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Push(50);

            int target = 30;
            int count = 0;
            bool found = false;

            foreach (var item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine(count);
                    found = true;
                    break;
                }


            }

            if (!found)
            {
                Console.WriteLine("invalid number");
            }
        }
        // SearchForTheTarget();
        #endregion


        #region Num9

        static void Intersection()
        {
            List<int> list1 = new List<int> { 1, 2, 3, 4, 4 };
            List<int> list2 = new List<int> { 10, 4, 4 };

          var res=  Utilites.GetIntersection(list1,list2);

            foreach (var i in res)
            {
                Console.WriteLine(i);
            }

        }
        // Intersection();
        #endregion

        #region Num10

        static void FindSubListWithSum()
        {
            ArrayList arr = new ArrayList { 1, 2, 3, 4, 5, 6, 7 };


           var res = Utilites.FindSubListWithSum(arr , 12);

            foreach (var i in res)
            {
                Console.WriteLine(i);
            }
        }
        // FindSubListWithSum();
        #endregion

        #region Num11
       
        static void ReverseQueue()
        {
            Queue<int> queue = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            int k = 3;

            Console.WriteLine("Original Queue: [" + string.Join(", ", queue) + "]");

            Utilites.ReverseFirstKElements(queue, k);
        }


       // ReverseQueue();

        #endregion

    }
}
