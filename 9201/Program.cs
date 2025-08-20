using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9201
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }

        //1.
        //Sum Stack WITHOUT preserving the original stack
        // param : Stack<int>
        // return : int
        // example: param: TOP <== 1,2,3], return 6
        // check from Main the stack is empty after this method is called

        static int SumStack(Stack<int> stack)
        {
            return 0;
        }

        //2.
        //Reverse Stack WITHOUT preserving the original stack         
        // param : Stack<int>
        // return : Stack<int>
        // example: TOP <== 3,2,1], return new Stack: TOP <== 1,2,3]
        //check from Main + reverse twice to get back original stack

        static Stack<int> ReverseStackInt(Stack<int> stack)
        {
            return null;
        }

        //כל התרגילים הבאים שומרים על הסטאק המקורי

        //3.
        //Sum Stack WITH preserving the original stack
        // param : Stack<int>
        // return : int
        // example: param: TOP <== 1,2,3], return 6

        static int SumStackPreserving(Stack<int> stack)
        {
            return 0;
        }

        //4.
        //Clone Stack
        // param : Stack<int>
        // return : Stack<int>
        // example: param: TOP <== 1,2,3], return new Stack: TOP <== 1,2,3]
        // check from Main - original and cloned stack are equal

        static Stack<int> CloneStack(Stack<int> stack)
        {
            return null;
        }


        //5.
        //Array to Stack
        // param : int[]
        // return : Stack<int>
        // example: param: [1,2,3], return new Stack: TOP <== 1,2,3]
        //tip: use ReverseStack
        //test in Main: Stack<int>  s1 = ArrayToStack(new int[] {1,2,3});

        static Stack<int> ArrayToStackInt(int[] arr)
        {
            return null;
        }

        //6.
        //ReverseStack<T> and ArrayToStack<T>
        //update ReverseStack and ArrayToStack to work with generic type T
        //just write T instead of int, and use T in the method signature

        static Stack<T> ReverseStack<T>(Stack<T> stack)
        {
            return null;
        }

        static Stack<T> ArrayToStack<T>(T[] arr)
        {
            return null;
        }

        //7.
        //RemoveFromIndex
        // param : Stack<int>, int index
        // return : Stack<int>
        // example: param: TOP <== 1,2,3,4,5], index = 2, return new Stack: TOP <== 1,2,4,5]

        static Stack<int> RemoveFromIndex(Stack<int> stack, int index)
        {
            return null;
        }

        //8.
        //InsertValueToSortedStack
        // param : Stack<int>, int value
        // return : Stack<int>
        // example: param: TOP <== 1,3,5], value = 4, return new Stack: TOP <== 1,3,4,5]

        static void InsertValueToSortedStack(Stack<int> s, int val)
        {

        }


    }
}
