using System.Drawing;

namespace Assignment_12._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 12.1.1

            string ransomNote = "aa";
            string magazine = "aab";

            Console.WriteLine(CanBeConstructed(ransomNote, magazine));
            Console.WriteLine(HasEnoughLetters(ransomNote, magazine));

            //12.2.2

            Node head = new Node(1);
            head.next = new Node(2);
            head.next.next = new Node(3);
            head.next.next.next = new Node(1);

            Console.WriteLine(IsPalin(head));
        }
        //12.1.1

        static bool CanBeConstructed(string ransomNote, string magazine)
        {
            Dictionary<char, int> ransomLetters = new Dictionary<char, int>();
            Dictionary<char, int> magazineLetters = new Dictionary<char, int>();
            if (string.IsNullOrWhiteSpace(magazine) || string.IsNullOrWhiteSpace(ransomNote))
                return false;
            foreach (char c in ransomNote)
            {
                if (!ransomLetters.ContainsKey(c))
                    ransomLetters[c] = 1; // same a ransomLetters.Add(c, 1);
                else
                    ransomLetters[c]++;
            }
            foreach (char c in magazine)
            {
                if (!magazineLetters.ContainsKey(c))
                    magazineLetters[c] = 1;
                else
                    magazineLetters[c]++;
            }
            foreach (var item in ransomLetters)
            {
                if (!magazineLetters.ContainsKey(item.Key))
                    return false;
                if (magazineLetters[item.Key] < ransomLetters[item.Key])
                    return false;
            }
            return true;
        }
        static bool HasEnoughLetters(string ransomNote, string magazine)
        {
            Dictionary<char, int> magazineLetters = new Dictionary<char, int>();
            if (string.IsNullOrWhiteSpace(ransomNote))
                return true;
            foreach (char c in magazine)
            {
                if (!magazineLetters.ContainsKey(c))
                    magazineLetters.Add(c, 1);
                else
                    magazineLetters[c]++;
            }
            foreach (char letter in ransomNote)
            {
                if (!magazineLetters.ContainsKey(letter))
                    return false;
                magazineLetters[letter]--;
                if (magazineLetters[letter] < 0)
                    return false;
            }
            return true;
        }

        // 12.2.2

        static bool IsPalin(Node head)
        {
            if (head == null) return true;
            List<int> nodes = new List<int>();
            while (head != null)
            {
                nodes.Add(head.Value);
                head = head.next;
            }
            int left = 0;
            int right = nodes.Count - 1;
            while (left < right)
            {
                if (nodes[left] != nodes[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }
    }
}
