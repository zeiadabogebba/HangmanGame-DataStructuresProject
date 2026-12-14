# Hangman

A desktop word game built on hand-written data structures, first in C++ and then in C# WinForms.

## Overview

A Hangman game for the Data Structures & Algorithms course at MIU, built by a team of five (Zeiad Ahmed, Ali Ashraf, Farah Ahmed ElSayed, Farah Ahmed Abdelsamea and Farah Ahmed Ismail).

None of the game state lives in STL or .NET collections. The secret word, the guessed letters, the difficulty settings and the word history are all custom linked lists. The game was first written as an 860-line C++ console program, then rebuilt as a C# WinForms app on ports of the same data structures.

You pick one of five categories (countries, animals, data structures, sports, general) and one of three difficulty levels, then guess against a countdown with a limited number of hints. Every finished word goes into a history you can review or clear.

## Technical deep dive

**Linked lists for everything.** `CharLinkedList` is a singly linked list of characters, and each game runs four of them: the secret word, every guessed letter, the correct letters and the letters revealed by hints. `DifficultyList` is a three-node list (Easy, Intermediate, Extreme), each node carrying its hint count and time limit. `WordHistoryList` is append-only and records the word, category and difficulty of every round. The C++ version adds a `Category2DList` word bank and a `HangmanStagesList` holding the ASCII gallows frames.

**Extreme mode is a slice of the same data.** Each category holds 30 entries, and the last 10 are two-word phrases. Easy and Intermediate pick from entries 0 to 19, while Extreme picks only from 20 to 29.

**A bug fixed while porting.** The C++ version writes a round to history at the end of the game loop whatever happened. In the C# port the write moved into `GameForm.CheckGameOver()`, which runs once, only on a real win or loss. The history list is a single static field shared by every `GameForm`, so it carries across rounds without a file or a database.

**Timers and drawing.** The C++ countdown uses `std::chrono::steady_clock`. The C# version uses a WinForms `Timer` that ticks every second and ends the round at zero. The gallows is drawn with GDI+ (`Graphics.DrawLine` and `DrawEllipse`) and redraws itself from the number of wrong guesses.

## Features

- Five word categories and three difficulty levels
- Countdown per difficulty: 3 minutes, 2 minutes or 1 minute
- Hints per difficulty: 3, 2 or 1
- Word history with a reset option, shared across rounds
- On-screen QWERTY keyboard and a pause menu (Continue, Retry, Give Up)
- 11 documented test cases with screenshots

## Tech

C# · .NET WinForms · C++ · Custom linked lists · GDI+

## At a glance

- 5 custom data structures
- 3 difficulty levels, 5 categories
- 11 test cases

## How to run

**C# version:** open `DS Final.sln` in Visual Studio, or run `dotnet run --project HangmanWinForms` (Windows, .NET 10 SDK).

**C++ version:** compile `HangmanGameFinalBackend.cpp` with any Windows C++ compiler. It uses `conio.h`, so it is Windows-only.

## Repo contents

- `HangmanWinForms/`: the C# WinForms app (`DataStructures.cs`, `HangmanGame.cs` and the forms)
- `HangmanGameFinalBackend.cpp`: the original C++ console version
- `Test Cases/`: screenshots of the 11 test cases
- `Hangman Game docummentation.pdf`: the project documentation

---

Part of [Zeiad Abogebba's portfolio](https://github.com/zeiadabogebba). The full write-up and gallery are on the portfolio site.
