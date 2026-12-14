using System;

namespace HangmanWinForms
{
    public class CharNode
    {
        public char Data { get; private set; }
        public CharNode Next { get; set; }

        public CharNode(char val)
        {
            Data = val;
            Next = null;
        }
    }

    public class CharLinkedList
    {
        private CharNode head;
        private int listSize;

        public CharLinkedList()
        {
            head = null;
            listSize = 0;
        }

        public void Add(char value)
        {
            CharNode newNode = new CharNode(value);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                CharNode current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            listSize++;
        }

        public bool Contains(char value)
        {
            CharNode current = head;
            while (current != null)
            {
                if (current.Data == value)
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public void Clear()
        {
            head = null;
            listSize = 0;
        }

        public int Size()
        {
            return listSize;
        }

        public char Get(int index)
        {
            if (index < 0 || index >= listSize)
            {
                throw new IndexOutOfRangeException("Index out of bounds");
            }
            CharNode current = head;
            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }
            return current.Data;
        }

        public string GetAllAsString()
        {
            string result = "";
            CharNode current = head;
            while (current != null)
            {
                result += current.Data;
                current = current.Next;
            }
            return result;
        }
    }
    // --- New Data Structures based on updated C++ code ---

    public class DifficultyNode
    {
        public int Level { get; set; }
        public string Name { get; set; }
        public int Hints { get; set; }
        public int TimeSeconds { get; set; }
        public DifficultyNode Next { get; set; }

        public DifficultyNode(int l, string n, int h, int t)
        {
            Level = l;
            Name = n;
            Hints = h;
            TimeSeconds = t;
            Next = null;
        }
    }

    public class DifficultyList
    {
        private DifficultyNode head;

        public DifficultyList()
        {
            DifficultyNode easy = new DifficultyNode(1, "Easy", 3, 180);
            DifficultyNode intermediate = new DifficultyNode(2, "Intermediate", 2, 120);
            DifficultyNode extreme = new DifficultyNode(3, "Extreme", 1, 60);

            head = easy;
            easy.Next = intermediate;
            intermediate.Next = extreme;
        }

        public bool GetDifficultySettings(int level, out int hints, out int time)
        {
            DifficultyNode current = head;
            while (current != null)
            {
                if (current.Level == level)
                {
                    hints = current.Hints;
                    time = current.TimeSeconds;
                    return true;
                }
                current = current.Next;
            }
            hints = 0;
            time = 0;
            return false;
        }

        public string GetDifficultyName(int level)
        {
            DifficultyNode current = head;
            while (current != null)
            {
                if (current.Level == level)
                {
                    return current.Name;
                }
                current = current.Next;
            }
            return "Unknown";
        }
    }

    public class WordHistoryNode
    {
        public string Word { get; set; }
        public int Category { get; set; }
        public int Difficulty { get; set; }
        public WordHistoryNode Next { get; set; }

        public WordHistoryNode(string w, int c, int d)
        {
            Word = w;
            Category = c;
            Difficulty = d;
            Next = null;
        }
    }

    public class WordHistoryList
    {
        private WordHistoryNode head;
        private int historySize;

        public WordHistoryList()
        {
            head = null;
            historySize = 0;
        }

        public void AddWord(string word, int category, int difficulty)
        {
            WordHistoryNode newNode = new WordHistoryNode(word, category, difficulty);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                WordHistoryNode current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            historySize++;
        }

        public bool IsWordUsed(string word, int category, int difficulty)
        {
            WordHistoryNode current = head;
            while (current != null)
            {
                if (current.Word == word && current.Category == category && current.Difficulty == difficulty)
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public void Clear()
        {
            head = null;
            historySize = 0;
        }

        public int Size()
        {
            return historySize;
        }

        // Helper to get all history as a list of strings for UI display
        public System.Collections.Generic.List<string> GetHistoryDisplayList()
        {
            var list = new System.Collections.Generic.List<string>();
            WordHistoryNode current = head;
            
            // Limit to last 10 as per C++ logic style (optional, but matching code)
            int total = 0;
            WordHistoryNode temp = head;
            while (temp != null) { total++; temp = temp.Next; }

            current = head;
            if (total > 10)
            {
                 for(int i=0; i < total - 10; i++) current = current.Next;
            }

            while (current != null)
            {
                string catName = "";
                switch(current.Category) {
                    case 1: catName = "Countries"; break;
                    case 2: catName = "Animals"; break;
                    case 3: catName = "Data Structures"; break;
                    case 4: catName = "Sports"; break;
                    case 5: catName = "General"; break;
                    default: catName = "Unknown"; break;
                }
                string diffName = "";
                switch(current.Difficulty) {
                    case 1: diffName = "Easy"; break;
                    case 2: diffName = "Intermediate"; break;
                    case 3: diffName = "Extreme"; break;
                    default: diffName = "Unknown"; break;
                }
                list.Add($"{current.Word} | {catName} | {diffName}");
                current = current.Next;
            }
            return list;
        }
    }
}
