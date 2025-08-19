using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Question 01

            ////            1.Given an array  consists of  numbers with size N and number of
            ////queries, in each query you will be given an integer X, and you should
            ////print how many numbers in array that is greater than  X.
            ////Ex:
            //// Input
            //// 3 3   //Size of array , number of queries
            ////11 5 3  //Array 
            ////1   //Query1
            ////5   //Query2
            ////13  //Query3
            ////Output
            //// 3  //11,5,3
            ////1   //11
            ////0
            ////

            //int sizeOfArray, numberOfQueries;
            //ReadIntAndParse("Eneter size  of array",out sizeOfArray);
            //ReadIntAndParse("Eneter number  of queries",out numberOfQueries);
            //Console.WriteLine("\nEnter elements of Array");
            //int[] array = new int[sizeOfArray];
            //for(int i = 0; i < array.Length; i++)
            //{
            //    ReadIntAndParse($"Enter number({i + 1}):", out array[i]);               
            //}

            //Console.WriteLine("\nEnter Integer In each Query");
            //int x;
            //int[]countOfValuesGreaterThanQuery=new int[numberOfQueries];
            //for(int i = 0;i < numberOfQueries; i++)
            //{
            //    ReadIntAndParse($"Integer for query{i + 1}", out x);
            //    for(int j = 0; j < array.Length; j++)
            //    {
            //        if (array[j]>x)
            //        {
            //            countOfValuesGreaterThanQuery[i]++;
            //        }                    
            //    }

            //}
            //Console.WriteLine("Output:");
            //foreach(int i in countOfValuesGreaterThanQuery)
            //{
            //    Console.WriteLine($"{i} ");
            //}


            #endregion


            #region Question 02
            // 2.Given a number N and an array of N numbers.Determine if it's 
            //palindrome or not.
            // Ex:
            // Input:
            //            5
            // 1 3 2 3 1
            // Output:
            //            YES

            //int N;
            //int[] array;
            //ReadIntAndParse("Enter number of elements of array:", out  N);
            //array = new int[N];
            //Console.WriteLine("Enter elements of array");

            //for (int i = 0; i < array.Length; i++)
            //{
            //    ReadIntAndParse($"Enter element {i+1}",out array[i]);
            //}
            //if (isPalindromArray(array))
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion


            #region Question 03
            //3. Given a Queue, implement a function to reverse the elements of a
            //queue using a stack.

            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue(2);   
            //queue.Enqueue(3);
            //queue.Enqueue("End");
            //reverseQueue(ref queue);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine("Generic");
            //Queue<int> queue2 = new Queue<int>();
            //queue2.Enqueue(1);
            //queue2.Enqueue(2);   
            //queue2.Enqueue(3);

            //reverseQueue(ref queue2);
            //foreach (var item in queue2)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region Question 04

            // 4.Given a Stack, implement a function to check if a string of
            //parentheses is balanced using a stack.
            // Ex:
            //        Input:
            //            [()] { }
            //        Output:
            //            Balanced

            string s = "([])()";
            Stack<char> stack = new Stack<char>();

            //[ 91    ]93   //{123   }125    \\40(    )41

                bool isBalanaced= isBalanced("(){{}");
            if (isBalanaced)
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");


            
            


            #endregion


            #region Question 05
            //            5.Given an array, implement a function to remove duplicate elements
            //from an array.

            //int[] array = [1, 2, 3, 3, 4, 1, 2];
            //foreach (int i in array)
            //{
            //    Console.Write(i + " ");
            //}
            //int []result =RemoveDuplictes(array);
            //Console.WriteLine("\n\n==============After==========\n");
            //foreach (int i in result)
            //{
            //    Console.Write(i+" ");
            //}
            //int []resultV2 = RemoveDuplictesV2(array);
            //Console.WriteLine("\n\n==============After V2==========\n");
            //foreach (int i in resultV2)
            //{
            //    Console.Write(i+" ");
            //}

            #endregion


            #region Question 06
            //6.Given an array list , implement a function to remove all odd numbers
            //from it.


            //ArrayList array = new ArrayList() { 2.2,1,2,3,3,4,"qw"};
            //array.Add(1);
            //RemoveOddValuesFromArrayList(ref array);

            //foreach(object i in array)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion


            #region Question 07
            //7.Implement a queue that can hold different data types. 
            //And insert the following data:
            //            queue.Enqueue(1)
            // queue.Enqueue(“Apple”)
            // queue.Enqueue(5.28)

            //Queue queue = new Queue();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion


            #region Question 08
            //8.Create a function that pushes a series of integers onto a stack.Then, 
            //search for a target integer in the stack.If the target is found, print a
            //message indicating that the target was found how many elements were
            //checked before finding the target(“Target was found successfully and
            //the count = 5”).If the target is not found, print a message indicating that
            //the target was not found(“Target was not found”).
            // Note : take the target as input from the user


            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //stack.Push(5);
            //SearchForTarget(stack);

            #endregion


            #region Question 09
            //9. Given two arrays, find their intersection. Each element in the result 
            //should appear as many times as it shows in both arrays.
            // Ex : 
            //Input :
            // 5 , 3
            // [1,2,3,4,4] , [10,4,4]
            // Output : 
            //[4,4]

            //int array01Length, array02Length;
            //ReadArray("Enter lenght of array01", out array01Length,out int[] array01);
            //Console.WriteLine("================");
            //ReadArray("Enter lenght of array02", out array02Length,out int[] array02);
            //List<int> result;
            //result=FindIntersectionBetweenTwoArrays(array01, array02);

            // foreach(int i in result) Console.Write(i+"  ");
            #endregion


            #region Question 10
            // 10.Given an ArrayList of integers and a target sum, find if there is a
            //contiguous sub list that sums up to the target.
            // Ex:
            //        Input:
            //        [1, 2, 3, 7, 5]
            // 12
            // Output:
            // [2, 3, 7]

            //ArrayList array = new ArrayList() { 1,2,3,7,5 };
            //int target = 12;
            //int sum = 0;
            //bool issubListExist=false;
            //List<int> list = new List<int>();
            //int n;

            //for (int i = 0; i < array.Count; i++)
            //{
            //    for (int j = i; j < array.Count; j++)
            //    {
            //        n = (int)array[j];                  

            //        if (sum +n <=target)
            //        {
            //            list.Add(n);
            //            sum += n;

            //            if (sum == target)
            //            {
            //                issubListExist = true;
            //                break;
            //            }
            //        }
            //    }
            //    Console.WriteLine();
            //    if (issubListExist == true)
            //    {
            //        break;
            //    }
            //    if (list.Count > 0)
            //    {
            //        sum = 0;
            //        list=new List<int>();

            //    }

            //}
            //if (issubListExist == true)
            //{
            //    foreach (int i in list)
            //        Console.Write(i + " ");
            //}
            //else
            //    Console.WriteLine("Not exist");


            #endregion


            #region Question 11
            //11.Given a queue reverse first K elements of a queue, keeping the
            //remaining elements in the same order
            //Ex : 
            //Input:
            //[1, 2, 3, 4, 5]
            // K = 3
            // Output:
            // [3, 2, 1, 4, 5]


            //Queue queue = new Queue();

            //queue.Enqueue("start");
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue("end");
            //int k = 6;
            //foreach(var i in queue)
            //{
            //    Console.WriteLine(i);
            //}
            //Stack stack = new Stack();
            //int remainingLength=queue.Count-k;
            //if (remainingLength < 0)
            //    throw new Exception("not valid k");
            //for (int i = 0; i<k; i++)
            //{

            //       stack.Push(queue.Dequeue());

            //}
            //while(stack.Count > 0)
            //{
            //    queue.Enqueue(stack.Pop());
            //}
            //for (int i = 0; i<remainingLength; i++)
            //{
            //    if (queue.Count !=0)
            //    {
            //        queue.Enqueue(queue.Dequeue());
            //    }

            //}
            //Console.WriteLine("=======After==========");



            //foreach (var i in queue)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion
        }

        public static void ReadArray(string message,out int length,out int[] array) 
        {
            ReadIntAndParse(message, out length);
            array=new int[length];
            for(int i = 0; i < length; i++)
            {
                ReadIntAndParse($"Enter element{i+1}:", out array[i]);
            }
        }
        
      
        public static void ReadIntAndParse(string message,out int input)
        {
            bool isParsed;
            do
            {
                Console.WriteLine(message);
               isParsed= int.TryParse(Console.ReadLine(), out input);
            }
            while (!isParsed);

        }

        public static bool isPalindromArray(int[] array)
        {
            bool isPalindrom= true;
            for(int i = 0; i < array.Length/2; i++)
            {
                if(array[i] != array[array.Length-i-1])
                {
                    return false;
                }
            }
            return isPalindrom;
        }

        public static void reverseQueue<T>(ref Queue<T> queue)
        {
           //queue// 1 2 3
           //1 2 3
           //stack  3 2 1
           if(queue is null) return;
           else if (queue.Count == 0) return;
            Stack<T> stack = new Stack<T>();
            int queueLength= queue.Count;
            for(int i=0;i<queueLength;i++)
            {
                
                stack.Push(queue.Dequeue());
            }


            foreach (var i in stack)
            {
                queue.Enqueue(i);
            }
        }
        public static void reverseQueue(ref Queue queue)
        {
           //queue// 1 2 3
           //1 2 3
           //stack  3 2 1
           if(queue is null) return;
           else if (queue.Count == 0) return;
            Stack stack = new Stack();
            int queueLength= queue.Count;
            for(int i=0;i<queueLength;i++)
            {
                
                stack.Push(queue.Dequeue());
            }


            foreach (var i in stack)
            {
                queue.Enqueue(i);
            }
        }

        #region Question 04
        public static bool isBalanced(string input)
        {
            //lifo
            //([])
            //1221
            if(string.IsNullOrEmpty(input)) return false;
            if(input.Trim().Length %2!= 0) return false;

            //[ 91    ]93   //{123   }125    \\40(    )41
            Stack<char> stack = new Stack<char>();
            char result;
            bool isBalanced = true;
            for (int i = 0; i < input.Length; i++)
            {
    
                if(!(input[i] == ']'||input[i] == '}' || input[i]==')'))
                          stack.Push(input[i]);
                else
                {
                    if(!stack.TryPeek(out result))
                        return false;
                    else
                        if (input[i] - result != 1 && input[i] - result != 2)
                            {
                                Console.WriteLine(input[i] - result);
                                return false;
                            }
                    stack.Pop();
                }

            }
            if(stack.Count == 0)
            return isBalanced;
            else return false;
        }
        #endregion

        
        #region Question 06
        //6.Given an array list , implement a function to remove all odd numbers
        //from it.

        public static void RemoveOddValuesFromArrayList(ref ArrayList input)
        {
            if(input is null) return;
            if(input.Count == 0) return;
            int arrayLength= input.Count;
            dynamic n; 
            for(int i=0;i<input.Count;i++)
            {
               if( input[i].GetType().Name == nameof(Int32) )
                {

                    if ((int)input[i]%2!=0)
                    {
                        input.RemoveAt(i);
                        i--;                        
                    }
                }

            }
        }

        #endregion



        #region Question 05
        //5.Given an array, implement a function to remove duplicate elements
        //from an array.

        public static T[] RemoveDuplictes<T>(T[] array)
        {

            if (array == null) return [];
            List<T> unique = new List<T>();
            foreach (T element in array)
            {
                if (element!=null)
                    if (!unique.Contains(element))
                        unique.Add(element);
            }

           return unique.ToArray();

        }
        public static T[] RemoveDuplictesV2<T>(T[] array)
        {

            if (array == null) return [];
            HashSet<T> unique = new HashSet<T>();
            foreach (T element in array)
            {
                if (element!=null)
                    unique.Add(element);
            }

           return unique.ToArray();

        }

        #endregion


        #region Question 08
        //8.Create a function that pushes a series of integers onto a stack.Then, 
        //search for a target integer in the stack.If the target is found, print a
        //message indicating that the target was found how many elements were
        //checked before finding the target(“Target was found successfully and
        //the count = 5”).If the target is not found, print a message indicating that
        //the target was not found(“Target was not found”).
        // Note : take the target as input from the user

        public static void SearchForTarget(Stack<int> stack)
        {
            int count=0;
            int target;
            
            ReadIntAndParse("Enter the target", out target);

            foreach(int item in stack)
            {
                if (item == target)
                {
                    break;
                }
                count++;
            }
            if (count == stack.Count)
            {
                Console.WriteLine("Target was not found");
            }
            else
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
            }
        }
        #endregion



        #region Question 09

        public static List<T> FindIntersectionBetweenTwoArrays<T>(T[] array01, T[]array02) where T:INumber<T>
        {
            List<T> result = new List<T>();
            Array.Sort(array01);
            Array.Sort(array02);
            int i = 0, j = 0;
            while (i < array01.Length && j < array02.Length)
            {
                if (array01[i].Equals(array02[j]))
                {
                    result.Add(array01[i]);
                    i++;
                    j++;
                }
                else if (array01[i] < array02[j])
                {
                    i++;
                }
                else
                {
                    j++;
                }

            }

            return result;


        }
        #endregion
    }
}
