#include <iostream>
#include <cstring>
#include <string>
#include <cctype>
#include <ctime>
#include <cstdlib>
#include <conio.h>
#include <chrono>
using namespace std;
using namespace std::chrono;

class HangmanStagesList {
private:
    const char* stages[7];
    int size;
    
public:
    HangmanStagesList() : size(7) {
        stages[0] = "  _\n |    |\n |     \n |     \n |     \n|_\n";
        stages[1] = "  _\n |    |\n |    O\n |     \n |     \n|_\n";
        stages[2] = "  _\n |    |\n |    O\n |    |\n |     \n|_\n";
        stages[3] = "  _\n |    |\n |    O\n |   /|\n |     \n|_\n";
        stages[4] = "  _\n |    |\n |    O\n |   /|\\\n |     \n|_\n";
        stages[5] = "  _\n |    |\n |    O\n |   /|\\\n |   / \n|_\n";
        stages[6] = "  _\n |    |\n |    O\n |   /|\\\n |   / \\\n|_\n";
    }
    
    const char* get(int index) const {
        if (index >= 0 && index < size) {
            return stages[index];
        }
        return "";
    }
    
    int getSize() const { return size; }
};

class Category2DList {
private:
    const char* categories[5][30];
    
public:
    Category2DList() {
        const char* countries[30] = {
            "france", "germany", "italy", "spain", "canada",
            "brazil", "india", "china", "japan", "egypt",
            "mexico", "russia", "turkey", "poland", "greece",
            "sweden", "norway", "palestine", "thailand", "vietnam",
            "saudi arabia", "united states", "united kingdom", "south africa", "new zealand",
            "costa rica", "dominican republic", "el salvador", "sri lanka", "papua new guinea"
        };
        for(int i = 0; i < 30; i++) categories[0][i] = countries[i];
        
        const char* animals[30] = {
            "elephant", "giraffe", "dolphin", "penguin", "kangaroo",
            "tiger", "lion", "zebra", "monkey", "panda",
            "octopus", "leopard", "cheetah", "gorilla", "rhinoceros",
            "crocodile", "flamingo", "hedgehog", "squirrel", "butterfly",
            "polar bear", "bald eagle", "blue whale", "grizzly bear", "killer whale",
            "sea turtle", "mountain lion", "red panda", "snow leopard", "african elephant"
        };
        for(int i = 0; i < 30; i++) categories[1][i] = animals[i];
        
        const char* dataStructures[30] = {
            "array", "stack", "queue", "linkedlist", "hashtable",
            "tree", "graph", "heap", "matrix", "vector",
            "set", "map", "list", "tuple", "string",
            "buffer", "cache", "stack", "queue", "deque",
            "binary tree", "hash table", "linked list", "skip list", "red black tree",
            "avl tree", "b tree", "trie tree", "circular buffer", "priority queue"
        };
        for(int i = 0; i < 30; i++) categories[2][i] = dataStructures[i];
        
        const char* sports[30] = {
            "soccer", "tennis", "cricket", "hockey", "boxing",
            "golf", "rugby", "bowling", "cycling", "surfing",
            "skiing", "judo", "karate", "rowing", "sailing",
            "diving", "racing", "pool", "curling", "fencing",
            "table tennis", "beach volleyball", "water polo", "figure skating", "ice hockey",
            "field hockey", "motor racing", "weight lifting", "high jump", "long jump"
        };
        for(int i = 0; i < 30; i++) categories[3][i] = sports[i];
        
        const char* general[30] = {
            "france", "giraffe", "array", "soccer", "germany",
            "elephant", "stack", "tennis", "italy", "dolphin",
            "queue", "cricket", "spain", "penguin", "linkedlist",
            "hockey", "canada", "kangaroo", "hashtable", "boxing",
            "united states", "polar bear", "binary tree", "table tennis", "south africa",
            "bald eagle", "hash table", "beach volleyball", "new zealand", "blue whale"
        };
        for(int i = 0; i < 30; i++) categories[4][i] = general[i];
    }
    
    const char** getCategoryArray(int category) const {
        if(category >= 0 && category < 5) {
            return (const char**)categories[category];
        }
        return nullptr;
    }
};

class DifficultyList {
private:
    struct DifficultyNode {
        int level;
        string name;
        int hints;
        int timeSeconds;
        DifficultyNode* next;
        DifficultyNode(int l, string n, int h, int t) : 
            level(l), name(n), hints(h), timeSeconds(t), next(nullptr) {}
    };
    
    DifficultyNode* head;
    
public:
    DifficultyList() : head(nullptr) {
        DifficultyNode* easy = new DifficultyNode(1, "Easy", 3, 180);
        DifficultyNode* intermediate = new DifficultyNode(2, "Intermediate", 2, 120);
        DifficultyNode* extreme = new DifficultyNode(3, "Extreme", 1, 60);
        
        head = easy;
        easy->next = intermediate;
        intermediate->next = extreme;
    }
    
    ~DifficultyList() {
        DifficultyNode* current = head;
        while(current) {
            DifficultyNode* temp = current;
            current = current->next;
            delete temp;
        }
    }
    
    bool getDifficultySettings(int level, int& hints, int& time) {
        DifficultyNode* current = head;
        while(current) {
            if(current->level == level) {
                hints = current->hints;
                time = current->timeSeconds;
                return true;
            }
            current = current->next;
        }
        return false;
    }
    
    string getDifficultyName(int level) {
        DifficultyNode* current = head;
        while(current) {
            if(current->level == level) {
                return current->name;
            }
            current = current->next;
        }
        return "Unknown";
    }
};

class WordHistoryList {
private:
    struct WordHistoryNode {
        string word;
        int category;
        int difficulty;
        WordHistoryNode* next;
        WordHistoryNode(const string& w, int c, int d) : 
            word(w), category(c), difficulty(d), next(nullptr) {}
    };
    
    WordHistoryNode* head;
    int historySize;
    
public:
    WordHistoryList() : head(nullptr), historySize(0) {}
    
    ~WordHistoryList() {
        clear();
    }
    
    void addWord(const string& word, int category, int difficulty) {
        WordHistoryNode* newNode = new WordHistoryNode(word, category, difficulty);
        
        if (!head) {
            head = newNode;
        } else {
            WordHistoryNode* current = head;
            while (current->next) {
                current = current->next;
            }
            current->next = newNode;
        }
        historySize++;
    }
    
    bool isWordUsed(const string& word, int category, int difficulty) {
        WordHistoryNode* current = head;
        while (current) {
            if (current->word == word && 
                current->category == category && 
                current->difficulty == difficulty) {
                return true;
            }
            current = current->next;
        }
        return false;
    }
    
    void displayHistory() {
        if (historySize == 0) {
            cout << "\n=== WORD HISTORY ===\n";
            cout << "No words have been used yet.\n";
            return;
        }
        
        cout << "\n=== WORD HISTORY (Last 10 games) ===\n";
        cout << "Total games played: " << historySize << "\n";
        cout << "---------------------------\n";
        cout << "Word | Category | Difficulty\n";
        cout << "---------------------------\n";
        
        WordHistoryNode* current = head;
        int count = 0;
        
        int total = 0;
        WordHistoryNode* temp = head;
        while (temp) {
            total++;
            temp = temp->next;
        }
        
        if (total > 10) {
            int skip = total - 10;
            for (int i = 0; i < skip; i++) {
                if (current) current = current->next;
            }
        }
        
        while (current && count < 10) {
            cout << current->word << " | ";
            
            switch(current->category) {
                case 1: cout << "Countries"; break;
                case 2: cout << "Animals"; break;
                case 3: cout << "Data Structures"; break;
                case 4: cout << "Sports"; break;
                case 5: cout << "General"; break;
                default: cout << "Unknown";
            }
            
            cout << " | ";
            
            switch(current->difficulty) {
                case 1: cout << "Easy"; break;
                case 2: cout << "Intermediate"; break;
                case 3: cout << "Extreme"; break;
                default: cout << "Unknown";
            }
            
            cout << "\n";
            current = current->next;
            count++;
        }
        cout << "---------------------------\n";
    }
    
    void clear() {
        WordHistoryNode* current = head;
        while (current) {
            WordHistoryNode* temp = current;
            current = current->next;
            delete temp;
        }
        head = nullptr;
        historySize = 0;
        cout << "Word history has been cleared!\n";
    }
    
    int size() const {
        return historySize;
    }
};

class CharNode {
private:
    char data;
    CharNode* next;
    
public:
    CharNode(char val) : data(val), next(nullptr) {}
    
    char getData() const { return data; }
    CharNode* getNext() const { return next; }
    void setNext(CharNode* node) { next = node; }
    
    friend class CharLinkedList;
};

class CharLinkedList {
private:
    CharNode* head;
    int listSize;

public:
    CharLinkedList() : head(nullptr), listSize(0) {}

    ~CharLinkedList() {
        clear();
    }

    void add(char value) {
        CharNode* newNode = new CharNode(value);
        if (!head) {
            head = newNode;
        }
        else {
            CharNode* current = head;
            while (current->next) {
                current = current->next;
            }
            current->next = newNode;
        }
        listSize++;
    }

    bool contains(char value) const {
        CharNode* current = head;
        while (current) {
            if (current->data == value) {
                return true;
            }
            current = current->next;
        }
        return false;
    }

    void clear() {
        CharNode* current = head;
        while (current) {
            CharNode* temp = current;
            current = current->next;
            delete temp;
        }
        head = nullptr;
        listSize = 0;
    }

    int size() const {
        return listSize;
    }

    char get(int index) const {
        if (index < 0 || index >= listSize) {
            throw "Index out of bounds";
        }
        CharNode* current = head;
        for (int i = 0; i < index; i++) {
            current = current->next;
        }
        return current->data;
    }

    void display() const {
        CharNode* current = head;
        while (current) {
            cout << current->data << " ";
            current = current->next;
        }
    }

    void displayAsWord() const {
        CharNode* current = head;
        while (current) {
            cout << current->data;
            current = current->next;
        }
    }
    
    string toString() const {
        string result = "";
        CharNode* current = head;
        while (current) {
            result += current->data;
            current = current->next;
        }
        return result;
    }
};

class HangmanGame {
private:
    HangmanStagesList hangmanStagesList;
    Category2DList category2DList;
    DifficultyList difficultyList;
    
    const char** currentWordList;
    int currentCategory;
    int currentDifficulty;

    CharLinkedList secretWord;
    CharLinkedList guessedLetters;
    CharLinkedList correctLetters;
    CharLinkedList revealedLetters;

    int remainingAttempts;
    int maxAttempts;
    int hintsRemaining;
    bool gameWon;
    bool gameOver;

    steady_clock::time_point startTime;
    int timeLimitSeconds;
    bool timerExpired;

public:
    HangmanGame() :
        remainingAttempts(6),
        maxAttempts(6),
        hintsRemaining(0),
        gameWon(false),
        gameOver(false),
        timeLimitSeconds(0),
        timerExpired(false) {
    }

    void setDifficulty(int level) {
        currentDifficulty = level;
        maxAttempts = 6;
        remainingAttempts = maxAttempts;

        int hints, timeSec;
        if (difficultyList.getDifficultySettings(level, hints, timeSec)) {
            hintsRemaining = hints;
            timeLimitSeconds = timeSec;
        }
        else {
            hintsRemaining = 0;
            timeLimitSeconds = 180;
        }
    }

    void setCategory(int category) {
        currentCategory = category;
        
        currentWordList = category2DList.getCategoryArray(category - 1);
        if (!currentWordList) {
            currentWordList = category2DList.getCategoryArray(4);
        }
    }

    void startTimer() {
        startTime = steady_clock::now();
        timerExpired = false;
    }

    bool isTimeUp() {
        if (timerExpired) return true;

        auto currentTime = steady_clock::now();
        auto elapsedSeconds = duration_cast<seconds>(currentTime - startTime).count();

        if (elapsedSeconds >= timeLimitSeconds) {
            timerExpired = true;
            gameOver = true;
            return true;
        }
        return false;
    }

    int getRemainingTime() {
        if (timerExpired) return 0;

        auto currentTime = steady_clock::now();
        auto elapsedSeconds = duration_cast<seconds>(currentTime - startTime).count();
        int remaining = timeLimitSeconds - elapsedSeconds;
        return (remaining > 0) ? remaining : 0;
    }

    string formatTime(int seconds) {
        int minutes = seconds / 60;
        int secs = seconds % 60;
        return (minutes < 10 ? "0" : "") + to_string(minutes) + ":" +
            (secs < 10 ? "0" : "") + to_string(secs);
    }

private:
    void selectRandomWord(WordHistoryList& wordHistory) {
        srand(time(0));
        
        bool wordFound = false;
        const char* selectedWord = nullptr;
        int maxTries = 100;
        int tryCount = 0;
        
        while (!wordFound && tryCount < maxTries) {
            if (currentDifficulty == 3) {
                int randomIndex = 20 + (rand() % 10);
                selectedWord = currentWordList[randomIndex];
            }
            else {
                int randomIndex = rand() % 20;
                selectedWord = currentWordList[randomIndex];
            }
            
            string wordStr = selectedWord;
            if (!wordHistory.isWordUsed(wordStr, currentCategory, currentDifficulty)) {
                wordFound = true;
            }
            tryCount++;
        }
        
        secretWord.clear();
        for (int i = 0; selectedWord[i] != '\0'; i++) {
            secretWord.add(selectedWord[i]);
        }
    }

    bool isLetterGuessed(char letter) {
        return guessedLetters.contains(tolower(letter));
    }

    bool isLetterInWord(char letter) {
        for (int i = 0; i < secretWord.size(); i++) {
            if (secretWord.get(i) == tolower(letter)) {
                return true;
            }
        }
        return false;
    }

    void giveHint() {
        if (hintsRemaining <= 0) {
            cout << "No hints remaining!\n";
            return;
        }

        for (int i = 0; i < secretWord.size(); i++) {
            char currentChar = secretWord.get(i);
            if (currentChar != ' ' &&
                !correctLetters.contains(currentChar) &&
                !revealedLetters.contains(currentChar)) {

                revealedLetters.add(currentChar);
                hintsRemaining--;
                cout << "Hint revealed: '" << currentChar << "'\n";
                cout << "Hints remaining: " << hintsRemaining << "\n";

                if (checkWinCondition()) {
                    gameWon = true;
                    gameOver = true;
                }
                return;
            }
        }

        cout << "No more letters to reveal!\n";
    }

    void processGuess(char letter) {
        letter = tolower(letter);

        if (isLetterGuessed(letter)) {
            cout << "You already guessed '" << letter << "'!\n";
            return;
        }

        guessedLetters.add(letter);

        if (isLetterInWord(letter)) {
            correctLetters.add(letter);
            cout << "Good guess! '" << letter << "' is in the word.\n";

            if (checkWinCondition()) {
                gameWon = true;
                gameOver = true;
            }
        }
        else {
            remainingAttempts--;
            cout << "Sorry, '" << letter << "' is not in the word. ";
            cout << "Remaining attempts: " << remainingAttempts << "\n";

            if (remainingAttempts <= 0) {
                gameOver = true;
            }
        }
    }

    bool checkWinCondition() {
        for (int i = 0; i < secretWord.size(); i++) {
            char currentChar = secretWord.get(i);
            if (currentChar != ' ' &&
                !correctLetters.contains(currentChar) &&
                !revealedLetters.contains(currentChar)) {
                return false;
            }
        }
        return true;
    }

    void displayGameState() {
        cout << "\n=== HANGMAN GAME ===\n";

        cout << "Word: ";
        for (int i = 0; i < secretWord.size(); i++) {
            char currentChar = secretWord.get(i);
            if (correctLetters.contains(currentChar) || revealedLetters.contains(currentChar)) {
                cout << currentChar << " ";
            }
            else if (currentChar == ' ') {
                cout << "  ";
            }
            else {
                cout << "? ";
            }
        }
        cout << "\n";

        displayHangman();

        cout << "Guessed letters: ";
        guessedLetters.display();
        cout << "\n";

        cout << "Remaining attempts: " << remainingAttempts << "\n";
        cout << "Hints remaining: " << hintsRemaining << "\n";
        cout << "Time remaining: " << formatTime(getRemainingTime()) << "\n";
        cout << "Word length: " << secretWord.size() << " letters\n";

        cout << "Category: ";
        switch (currentCategory) {
        case 1: cout << "Countries"; break;
        case 2: cout << "Animals"; break;
        case 3: cout << "Data Structures"; break;
        case 4: cout << "Sports"; break;
        case 5: cout << "General"; break;
        default: cout << "Unknown";
        }
        
        cout << " | Difficulty: " << difficultyList.getDifficultyName(currentDifficulty);
        cout << "\n";
    }

    void displayHangman() {
        int stage = maxAttempts - remainingAttempts;
        if (stage >= 0 && stage < hangmanStagesList.getSize()) {
            cout << hangmanStagesList.get(stage) << "\n";
        }
    }

    void displayGameResult() {
        if (timerExpired) {
            cout << "\n TIME'S UP! You ran out of time!\n";
            cout << "The word was: ";
            secretWord.displayAsWord();
            cout << "\n";
        }
        else if (gameWon) {
            cout << "\nCongratulations! You WON!\n";
            cout << "Time remaining: " << formatTime(getRemainingTime()) << "\n";
            cout << "The word was: ";
            secretWord.displayAsWord();
            cout << "\n";
        }
        else {
            cout << "\nGame Over! You LOST!\n";
            cout << "The word was: ";
            secretWord.displayAsWord();
            cout << "\n";
        }
    }

public:
    void startGame(WordHistoryList& wordHistory) {
        guessedLetters.clear();
        correctLetters.clear();
        revealedLetters.clear();
        remainingAttempts = maxAttempts;
        gameWon = false;
        gameOver = false;
        timerExpired = false;

        selectRandomWord(wordHistory);

        cout << "Welcome to Hangman!\n";
        cout << "Try to guess the word. You have " << maxAttempts << " attempts.\n";
        cout << "Hints available: " << hintsRemaining << " (type 'hint' for help)\n";
        cout << "Time limit: " << formatTime(timeLimitSeconds) << "\n";
        if (currentDifficulty == 3) {
            cout << "EXTREME MODE: Two-word phrases only!\n";
        }
        cout << "Game starting...\n";

        startTimer();

        while (!gameOver) {
            if (isTimeUp()) {
                break;
            }

            displayGameState();

            string input;
            cout << "Enter your guess (a single letter) or 'hint' for help: ";
            cin >> input;

            cin.ignore(100, '\n');

            if (input == "hint" || input == "HINT") {
                giveHint();
                continue;
            }

            if (input.length() != 1) {
                cout << "Please enter a single letter or 'hint'!\n";
                continue;
            }

            char guess = input[0];

            if (!isalpha(guess)) {
                cout << "Please enter a valid letter!\n";
                continue;
            }

            processGuess(guess);
        }

        displayGameState();
        displayGameResult();
        
        string wordStr = secretWord.toString();
        wordHistory.addWord(wordStr, currentCategory, currentDifficulty);
    }
    
    int getCurrentCategory() const {
        return currentCategory;
    }
    
    int getCurrentDifficulty() const {
        return currentDifficulty;
    }
};

int showCategoryMenu() {
    int choice;
    cout << "\n=== SELECT CATEGORY ===\n";
    cout << "1. Countries\n";
    cout << "2. Animals\n";
    cout << "3. Data Structure Terms\n";
    cout << "4. Sports\n";
    cout << "5. General (Mixed)\n";
    cout << "Enter your choice (1-5): ";
    cin >> choice;
    cin.ignore(100, '\n');

    while (choice < 1 || choice > 5) {
        cout << "Invalid choice! Please enter 1-5: ";
        cin >> choice;
        cin.ignore(100, '\n');
    }

    return choice;
}

int showDifficultyMenu() {
    int choice;
    cout << "\n=== SELECT DIFFICULTY ===\n";
    cout << "1. Easy (3 hints, 3 minutes, Single words)\n";
    cout << "2. Intermediate (2 hints, 2 minutes, Single words)\n";
    cout << "3. Extreme (1 hint, 1 minute, Two-word phrases only!)\n";
    cout << "Enter your choice (1-3): ";
    cin >> choice;
    cin.ignore(100, '\n');

    while (choice < 1 || choice > 3) {
        cout << "Invalid choice! Please enter 1, 2, or 3: ";
        cin >> choice;
        cin.ignore(100, '\n');
    }

    return choice;
}

int showMainMenu(WordHistoryList& wordHistory) {
    int choice;
    cout << "\n=== MAIN MENU ===\n";
    cout << "1. Play New Game\n";
    cout << "2. View Word History\n";
    cout << "3. Reset Word History\n";
    cout << "4. Exit Game\n";
    cout << "Enter your choice (1-4): ";
    cin >> choice;
    cin.ignore(100, '\n');

    while (choice < 1 || choice > 4) {
        cout << "Invalid choice! Please enter 1-4: ";
        cin >> choice;
        cin.ignore(100, '\n');
    }
    
    if (choice == 2) {
        wordHistory.displayHistory();
        cout << "\nPress any key to continue...";
        getchar();
        return showMainMenu(wordHistory);
    }
    else if (choice == 3) {
        char confirm;
        cout << "Are you sure you want to reset the word history? (y/n): ";
        cin >> confirm;
        cin.ignore(100, '\n');
        
        if (confirm == 'y' || confirm == 'Y') {
            wordHistory.clear();
            cout << "Press any key to continue...";
            getchar();
        }
        return showMainMenu(wordHistory);
    }

    return choice;
}

int main() {
    cout << "=== HANGMAN GAME ===\n";
    cout << "Press any key to start...";
    getchar();
    
    WordHistoryList wordHistory;

    HangmanGame game;
    bool exitGame = false;

    while (!exitGame) {
        int menuChoice = showMainMenu(wordHistory);
        
        if (menuChoice == 4) {
            exitGame = true;
            continue;
        }
        else if (menuChoice == 1) {
            int category = showCategoryMenu();
            game.setCategory(category);

            int difficulty = showDifficultyMenu();
            game.setDifficulty(difficulty);

            game.startGame(wordHistory);
            
            cout << "\nPress any key to continue...";
            getchar();
        }
    }

    cout << "\nThanks for playing our Hangman game <3\n";
    cout << "Total games played: " << wordHistory.size() << "\n";
    return 0;
}