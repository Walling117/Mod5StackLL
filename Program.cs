namespace Mod5StackLL
{
    internal class Program
    {
        public static void MultiplyExceptIndex(int[] array)
        {
            int[] left = new int[array.Length];
            int[] right = new int[array.Length];
            left[0] = 1;
            right[array.Length - 1] = 1;

            for (int i = 1; i < array.Length; i++) // Get all multiplications for each index to the left of that index
            {
                left[i] = left[i - 1] * array[i - 1];
            }
            for (int i = array.Length - 2; i >= 0; i--)// Get all multiplications for each index to the right of that index
            {
                right[i] = right[i + 1] * array[i + 1];
            }
            for (int i = 0; i < array.Length; i++) // multiply left array to right
            {
                array[i] = left[i] * right[i];
            }
        }

        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
           StackLL myStack = new StackLL();
            Console.WriteLine("Pushing: 20,40,320,209,10");
            myStack.Push(20);
            myStack.Push(40);
            myStack.Push(320);
            myStack.Push(209);
            myStack.Push(10);
            Console.WriteLine("Displaying...");
            myStack.Display();
            
            Console.WriteLine($"Peak: {myStack.Peek()}");
            Console.WriteLine($"Pop: {myStack.Pop()}");
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine("Multiply every number except current index\nInput: 1, 2, 3, 4");
            int[] array = new int[] { 1, 2, 3, 4 };
            MultiplyExceptIndex(array);
            Console.Write("Output: ");
            foreach (var i in array)
            {
                Console.Write(i + " ");
            }

        }
    }
}
