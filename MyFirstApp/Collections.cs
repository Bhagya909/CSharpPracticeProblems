using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp
{
    internal class Collections
    {
        public static void Main(string[] args)
        {

            // List Example

            Console.WriteLine("this is list examples");
            List<int> nums = new List<int>();

            nums.Add(3);
            nums.Add(78);
            nums.Add(45);
            nums.Add(10);

            Console.WriteLine("array elements");
            foreach (int i in nums)
            {
                Console.WriteLine(i);
            }

            nums.Remove(78);
            Console.WriteLine("array after removing 78");
            
            foreach (var  i in nums)
                { Console.WriteLine(i); }

            nums.Sort();
            Console.WriteLine("sorted list is");
            foreach(int i in nums)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // Hash Set Example

            Console.WriteLine("this is Hash set example");

            HashSet<int> set = new HashSet<int>();

            set.Add(1);
            set.Add(5);
            set.Add(3);
            set.Add(4);
            set.Add(3);

            Console.WriteLine("elements of set are: ");

            foreach(int i in set)
            {
                Console.WriteLine(i);
            }

            if (set.Contains(3))
            {
                Console.WriteLine("set contains element 3");
            }
            else
            {
                Console.WriteLine("set does not contain the elements");
            }
            Console.WriteLine($"there are total {set.Count} elements in the set");



            // dictionary Examples

            Console.WriteLine("examples for the dictionary");

            Dictionary<String, int> wordMap = new Dictionary<string, int>();

            Console.WriteLine("give any sentence for finding frequency of words");
            String str = Console.ReadLine();
            String[] words = str.Split(' ');

            foreach (var word in words)
            {
                if (wordMap.ContainsKey(word))
                {
                    wordMap[word]++;
                }
                else
                {
                    wordMap[word] = 1;
                }
            }

            Console.WriteLine("word frequency----->");

            foreach (var w in wordMap)
            {
                Console.WriteLine(w.Key + " - " + w.Value);
            }

            Console.WriteLine();

            //Example for stack

            Console.WriteLine("example for stack");

            Stack<String> stack = new Stack<string>();

            stack.Push("action A");
            stack.Push("action B");
            stack.Push("action C");
            stack.Push("action D");

            Console.WriteLine("current actions done are");
            foreach(var act in stack)
            {
                Console.WriteLine(act);
            }

            Console.WriteLine("the last action done is "+ stack.Peek());
            Console.WriteLine("undo the last action -> "+stack.Pop());
            Console.WriteLine("Remaining Actions count is " + stack.Count);
            Console.WriteLine("Checking if stack contains 'action A'? " + stack.Contains("action A"));


            Console.WriteLine();

            //Example for Queue

            Console.WriteLine("Queue Example - Customer Service");

            Queue<String> queue = new Queue<string>();

            queue.Enqueue("customer 1");
            queue.Enqueue("customer 2");
            queue.Enqueue("customer 3");
            queue.Enqueue("customer 4");

            Console.WriteLine("Customers in Queue:");
            foreach (var customer in queue)
            {
                Console.WriteLine(customer);
            }

            Console.WriteLine("first customer is "+queue.Peek());
            Console.WriteLine("currently serving the "+ queue.Dequeue() );
            Console.WriteLine("next customer is " + queue.Dequeue());

                








        }
    }
}
