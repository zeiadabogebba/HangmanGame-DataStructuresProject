using System;

namespace HangmanWinForms
{
    public class HangmanGame
    {
        private string[] countries = {
            "france", "germany", "italy", "spain", "canada", 
            "brazil", "india", "china", "japan", "egypt",
            "mexico", "russia", "turkey", "poland", "greece",
            "sweden", "norway", "palestine", "thailand", "vietnam",
            "saudi arabia", "united states", "united kingdom", "south africa", "new zealand",
            "costa rica", "dominican republic", "el salvador", "sri lanka", "papua new guinea"
        };
        
        private string[] animals = {
            "elephant", "giraffe", "dolphin", "penguin", "kangaroo",
            "tiger", "lion", "zebra", "monkey", "panda",
            "octopus", "leopard", "cheetah", "gorilla", "rhinoceros",
            "crocodile", "flamingo", "hedgehog", "squirrel", "butterfly",
            "polar bear", "bald eagle", "blue whale", "grizzly bear", "killer whale",
            "sea turtle", "mountain lion", "red panda", "snow leopard", "african elephant"
        };
        
        private string[] dataStructures = {
            "array", "stack", "queue", "linkedlist", "hashtable",
            "tree", "graph", "heap", "matrix", "vector",
            "set", "map", "list", "tuple", "string",
            "buffer", "cache", "stack", "queue", "deque",
            "binary tree", "hash table", "linked list", "skip list", "red black tree",
            "avl tree", "b tree", "trie tree", "circular buffer", "priority queue"
        };
        
        private string[] sports = {
            "soccer", "tennis", "cricket", "hockey", "boxing",
            "golf", "rugby", "bowling", "cycling", "surfing",
            "skiing", "judo", "karate", "rowing", "sailing",
            "diving", "racing", "pool", "curling", "fencing",
            "table tennis", "beach volleyball", "water polo", "figure skating", "ice hockey",
            "field hockey", "motor racing", "weight lifting", "high jump", "long jump"
        };
        
        private string[] general = {
            "france", "giraffe", "array", "soccer", "germany",
            "elephant", "stack", "tennis", "italy", "dolphin",
            "queue", "cricket", "spain", "penguin", "linkedlist",
            "hockey", "canada", "kangaroo", "hashtable", "boxing",
            "united states", "polar bear", "binary tree", "table tennis", "south africa",
            "bald eagle", "hash table", "beach volleyball", "new zealand", "blue whale"
        };
        
        private string[] currentWordList;
        public int CurrentCategory { get; private set; }
        public int CurrentDifficulty { get; private set; }
        
        // New Data Structures
        private DifficultyList difficultyList;
        public static WordHistoryList WordHistory { get; private set; } = new WordHistoryList(); // Static to persist across games

        private CharLinkedList secretWord;
        private CharLinkedList guessedLetters;
        private CharLinkedList correctLetters;
        private CharLinkedList revealedLetters;
        
        public int RemainingAttempts { get; private set; }
        public int MaxAttempts { get; private set; }
        public int HintsRemaining { get; private set; }
        public bool GameWon { get; private set; }
        public bool GameOver { get; private set; }
        
        public int TimeLimitSeconds { get; private set; }

        public HangmanGame()
        {
            secretWord = new CharLinkedList();
            guessedLetters = new CharLinkedList();
            correctLetters = new CharLinkedList();
            revealedLetters = new CharLinkedList();
            
            difficultyList = new DifficultyList(); 
            // WordHistory is static, so shared.

            MaxAttempts = 6;
            RemainingAttempts = MaxAttempts;
        }

        public void SetDifficulty(int level)
        {
            CurrentDifficulty = level;
            MaxAttempts = 6;
            RemainingAttempts = MaxAttempts;
            
            int hints, timeSec;
            if (difficultyList.GetDifficultySettings(level, out hints, out timeSec))
            {
                HintsRemaining = hints;
                TimeLimitSeconds = timeSec;
            }
            else
            {
                // Fallback
                HintsRemaining = 0;
                TimeLimitSeconds = 180;
            }
        }
        
        public void SetCategory(int category)
        {
            CurrentCategory = category;
            switch(category)
            {
                case 1: currentWordList = countries; break;
                case 2: currentWordList = animals; break;
                case 3: currentWordList = dataStructures; break;
                case 4: currentWordList = sports; break;
                case 5: currentWordList = general; break;
                default: currentWordList = general; break;
            }
        }

        public string GetSecretWordString()
        {
            return secretWord.GetAllAsString();
        }

        public void StartGame()
        {
            guessedLetters.Clear();
            correctLetters.Clear();
            revealedLetters.Clear();
            RemainingAttempts = MaxAttempts;
            GameWon = false;
            GameOver = false;

            SelectRandomWord();
        }

        private void SelectRandomWord()
        {
            Random rand = new Random();
            string selectedWord = "";
            bool wordFound = false;
            int maxTries = 100;
            int tryCount = 0;

            while (!wordFound && tryCount < maxTries)
            {
                if (CurrentDifficulty == 3)
                {
                     int randomIndex = 20 + rand.Next(10);
                     if (randomIndex >= currentWordList.Length) randomIndex = currentWordList.Length - 1;
                     selectedWord = currentWordList[randomIndex];
                }
                else
                {
                    int randomIndex = rand.Next(20);
                    if (randomIndex >= currentWordList.Length) randomIndex = currentWordList.Length - 1;
                    selectedWord = currentWordList[randomIndex];
                }

                // Check History
                if (!WordHistory.IsWordUsed(selectedWord, CurrentCategory, CurrentDifficulty))
                {
                    wordFound = true;
                }
                tryCount++;
            }
            
            // If we failed to find a unique word, we just use the last selected one to avoid crash.

            secretWord.Clear();
            foreach (char c in selectedWord)
            {
                secretWord.Add(c);
            }
            
            // Add to history immediately (as per C++ logic at end of game, 
            // BUT usually safer to add at end. The C++ code adds at END of startGame loop.
            // But here, StartGame() only Initialises. 
            // In C++ startGame() runs the whole game loop.
            // So we should add to history ONLY when the game ENDS? 
            // The C++ code: wordHistory.addWord(...) AFTER the game loop finishes.
            // So I should add a method 'FinishGame' or add it when CheckGameOver returns true.
        }

        // Helper to register word to history when game ends
        public void RegisterGameFinished()
        {
             string word = GetSecretWordString();
             // Avoid adding duplicates if multiple calls happen
             if (!WordHistory.IsWordUsed(word, CurrentCategory, CurrentDifficulty))
             {
                 WordHistory.AddWord(word, CurrentCategory, CurrentDifficulty);
             }
        }

        public bool IsLetterGuessed(char letter)
        {
            return guessedLetters.Contains(char.ToLower(letter));
        }

        public string ProcessGuess(char letter)
        {
            if (GameOver) return "Game Over";

            letter = char.ToLower(letter);
            
            if (IsLetterGuessed(letter))
            {
                return "Already Guessed";
            }

            guessedLetters.Add(letter);
            bool inWord = false;

            // Check if letter is in secret word
            for(int i=0; i < secretWord.Size(); i++)
            {
                if (secretWord.Get(i) == letter)
                {
                    inWord = true;
                    break;
                }
            }

            if (inWord)
            {
                correctLetters.Add(letter);
                if (CheckWinCondition())
                {
                    GameWon = true;
                    GameOver = true;
                    return "Win";
                }
                return "Correct";
            }
            else
            {
                RemainingAttempts--;
                if (RemainingAttempts <= 0)
                {
                    GameOver = true;
                    return "Loss";
                }
                return "Incorrect";
            }
        }

        // Returns true if a hint was successfully used
        public char UseHint()
        {
            if (HintsRemaining <= 0) return '\0';
            
            for (int i = 0; i < secretWord.Size(); i++)
            {
                char currentChar = secretWord.Get(i);
                if (currentChar != ' ' && 
                    !correctLetters.Contains(currentChar) && 
                    !revealedLetters.Contains(currentChar))
                {
                    revealedLetters.Add(currentChar);
                    HintsRemaining--;
                    
                    if (CheckWinCondition())
                    {
                        GameWon = true;
                        GameOver = true;
                    }
                    return currentChar;
                }
            }
            return '\0';
        }

        private bool CheckWinCondition()
        {
            for (int i = 0; i < secretWord.Size(); i++)
            {
                char currentChar = secretWord.Get(i);
                if (currentChar != ' ' && 
                    !correctLetters.Contains(currentChar) && 
                    !revealedLetters.Contains(currentChar))
                {
                    return false;
                }
            }
            return true;
        }

        public enum LetterStatus
        {
            Hidden,
            Guessed,
            Revealed, // By hint
            Space
        }

        public LetterStatus GetLetterStatus(int index)
        {
            char c = secretWord.Get(index);
            if (c == ' ') return LetterStatus.Space;
            if (revealedLetters.Contains(c)) return LetterStatus.Revealed;
            if (correctLetters.Contains(c)) return LetterStatus.Guessed;
            return LetterStatus.Hidden;
        }

        public char GetLetterAt(int index)
        {
            return secretWord.Get(index);
        }

        public int GetWordLength()
        {
            return secretWord.Size();
        }

        public string GetCurrentDisplayWord()
        {
            // Kept for backward compatibility or simple debugging
            string display = "";
            for (int i = 0; i < secretWord.Size(); i++)
            {
                char currentChar = secretWord.Get(i);
                if (correctLetters.Contains(currentChar) || revealedLetters.Contains(currentChar))
                {
                    display += currentChar + " ";
                }
                else if (currentChar == ' ')
                {
                    display += "  ";
                }
                else
                {
                    display += "_ ";
                }
            }
            return display;
        }
    }
}
