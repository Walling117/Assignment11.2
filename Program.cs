namespace Assignment11._2
{
    internal class Program
    {
        public static int GetBestStockChoice(int[] arr)
        {
            if(arr.Length <= 1)
                return 0;

            int currentLowestValue = arr[0];
            int highestGain = 0;
            
            for(int i =1; i < arr.Length; i++)
            {
                int tempGain = arr[i] - currentLowestValue;
                if(tempGain > highestGain)
                    highestGain = tempGain;
                if (arr[i] < currentLowestValue)
                    currentLowestValue = arr[i];
            }

            return highestGain;
        }
        

  public class ListNode
        {
     public int val;
      public ListNode next;
      public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
                     }
  }

        public ListNode ReverseList(ListNode head)
        {
            ListNode current = new ListNode();
            ListNode temp = new ListNode();
            current = head;
            ListNode previous = null;
            while (current != null)
            {
                temp = current.next;
                current.next = previous;
                previous = current;
                current = temp;
            }
            return previous;

        }

        static void Main(string[] args)
        {
            // Test Case 1: Standard case from problem description (Profit in the middle)
            RunTestCase(new int[] { 7, 1, 5, 3, 6, 4 }, 5, "Test Case 1 (Standard)");

            // Test Case 2: Prices only drop, no profit can be made
            RunTestCase(new int[] { 7, 6, 4, 3, 1 }, 0, "Test Case 2 (No Profit)");

            // Test Case 3: Prices only go up
            RunTestCase(new int[] { 1, 2, 3, 4, 5 }, 4, "Test Case 3 (Continuous Profit)");

            // Test Case 4: Peak profit happens before the lowest overall dip
            RunTestCase(new int[] { 2, 4, 1, 2 }, 2, "Test Case 4 (Late Dip)");

            // Test Case 5: Extremely short arrays (minimum boundary)
            RunTestCase(new int[] { 5 }, 0, "Test Case 5 (Single Element)");
            RunTestCase(new int[0], 0, "Test Case 6 (Empty Array)");
            RunReverseListTest();

        }

        // Helper method to display test case results
        static void RunTestCase(int[] input, int expectedOutput, string testName)
        {
            int result = GetBestStockChoice(input);
            bool passed = result == expectedOutput;

            Console.WriteLine($"--- {testName} ---");
            Console.WriteLine($"Prices:   [{string.Join(", ", input)}]");
            Console.WriteLine($"Expected: {expectedOutput}");
            Console.WriteLine($"Actual:   {result}");
            Console.WriteLine($"Result:   {(passed ? "PASS" : "FAIL")}\n");


        }
        static void RunReverseListTest()
        {
            Console.WriteLine("--- Test Case: Reverse List ---");

            // Create list: 1 -> 2 -> 3
            ListNode head = new ListNode(1, new ListNode(2, new ListNode(3)));

            // Reverse it
            Program p = new Program();
            ListNode reversed = p.ReverseList(head);

            // Print the result
            Console.Write("Actual Output:   ");
            while (reversed != null)
            {
                Console.Write(reversed.val + (reversed.next != null ? " -> " : ""));
                reversed = reversed.next;
            }
            Console.WriteLine("\nExpected Output: 3 -> 2 -> 1\n");
        }
    }
}
