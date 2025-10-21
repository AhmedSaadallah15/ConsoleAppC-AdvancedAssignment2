using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;

namespace ConsoleAppC_AdvancedAssignment2;

public static class Utilites
{

    public static List<int> GetNumbers(List<int> list, int number)
    {
        List<int> numbers = new List<int>();


        if (list is null || list.Count == 0 || number < 0)
        {
            return numbers;
        }



        for (int i = 0; i < list.Count; i++)
        {


            if (list[i] > number)
            {
                numbers.Add(list[i]);
            }
        }

        return numbers;
    }

    public static bool IsEqual(List<int> list)
    {

        for (int i = 0; i < list.Count / 2; i++)
        {
            if (list[i] != list[list.Count - i - 1])
            {

                return false;
            }
        }

        return true;

    }



    public static void ReverseToStack(Queue<int> queue)
    {

        Stack<int> stack = new Stack<int>();

        while (queue.Count > 0)
        {
            stack.Push(queue.Dequeue());// out from queue and push in stack 
        }

        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());//out from stack and add to queue (frist in last out to reverse)
        }


    }
    //chatGPT
    public static bool IsBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in stack)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            } else if (c == ')' || c == '}' || c == ']')
            {
                if (stack.Count == 0)
                {
                    return false;
                }

                char top = stack.Pop();
                if ((c == ')' && top != '(') || (c == '}' && top != '{') || (c == ']' && top != '[')){
                    return false;
                }



            }


        }

        return stack.Count == 0;
    }


    public static List<int> RemoveDuplicate(List<int> list )
    {

        List<int> newList = new List<int>();

        for (int i = 0; i < list.Count; i++)
        {
            bool found = false;

            for (int j = 0; j < newList.Count; j++ )
            {
                if (list[i] == newList[j])
                {
                    found = true;
                    break;
                }
                
            }

            if (!found)
            {
                newList.Add(list[i]);
            }


        }

        return newList;
    }


    public static List<int> RemoveOddNumbers(List<int> list)
    {

       

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i]%2 != 0)
            {
                list.RemoveAt(i);
            }
        }

        return list;
    }

    
    public static List<int> GetIntersection(List<int> list1 , List<int> list2)
    {
        List<int> intersection = new List<int>();

        for (int i = 0; i < list1.Count; i++)
        {
            for (int j = 0; j < list2.Count; j++)
            {
                if (list1[i] == list2[j])
                {
                    intersection.Add(list1[i]);
                    list2.RemoveAt(j);
                    break;
                }
            }
        }

        return intersection;
    }

    public static ArrayList FindSubListWithSum(ArrayList numbers, int target)
    {
        ArrayList subList = new ArrayList();
        int sum = 0;


        for (int i = 0; i < numbers.Count; i++)
        {
            for (int j = 1; j < numbers.Count; j++)
            {
                sum += (int)numbers[j];
                subList.Add(numbers[j]);

                if (sum == target )
                {
                    return subList;
                }
                else if (sum > target )
                {
                    break;
                }

            }

         
        }

        return subList;
    }

    //chatGPT
    public static void ReverseFirstKElements(Queue<int> queue, int k)
    {
        if (queue == null || k <= 0 || k > queue.Count)
            return;

        Stack<int> stack = new Stack<int>();

        for (int i = 0; i < k; i++)
        {
            stack.Push(queue.Dequeue());
        }

        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());
        }

        int remaining = queue.Count - k;
        for (int i = 0; i < remaining; i++)
        {
            queue.Enqueue(queue.Dequeue());
        }
    }

} 

