// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// The Wordle game: guess the secret five letter word in six tries
// ------------------------------------------------------------------------------------------------
using System.Reflection;
using static System.Console;
using static System.ConsoleColor;

#region Class Wordle ------------------------------------------------------------------------------
/// <summary>The Wordle game where the user guesses a five letter word in six tries</summary>
public class Wordle {
   #region Constructors ---------------------------------------------
   /// <summary>Creates a game. For testing, a fixed secret word can be given</summary>
   public Wordle (string? secret = null) => mSecret = secret;
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Message shown when the typed word is not in the dictionary (or null)</summary>
   public string? ErrorMessage => mBadWord == null ? null : $"{mBadWord} is not a word";

   /// <summary>Message shown at the end of the game</summary>
   public string ResultMessage => mSucceeded ? $"You found the word in {mY} tries"
                                             : $"Sorry - the word was {mWord}";

   /// <summary>True when the user has found the word or has used all six tries</summary>
   bool GameOver => mSucceeded || mFailed;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Runs the game on the console</summary>
   public void Run () {
      ClearScreen ();
      SelectWord ();
      DisplayBoard ();
      while (!GameOver) {
         ConsoleKeyInfo key = ReadKey (true);
         UpdateGameState (key);
         DisplayBoard ();
      }
      PrintResult ();
   }

   /// <summary>Loads the word lists and selects the secret word (random, unless given)</summary>
   public void SelectWord () {
      mDict = LoadStrings ("dict-5.txt");
      var puzzle = LoadStrings ("puzzle-5.txt");
      mWord = mSecret ?? puzzle[new Random ().Next (puzzle.Length)];
   }

   /// <summary>Updates the game state based on the key the user pressed</summary>
   public void UpdateGameState (ConsoleKeyInfo info) {
      mBadWord = null;
      if (GameOver) return;
      if (info.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace && mX > 0) {
         // First, handle left / backspace to erase the last character
         Set (--mX, mY, ' ');
         return;
      }
      if (info.Key is ConsoleKey.Enter && mX == 5) {
         // Handle the Enter key to submit a new word
         // First, if the current word is not in the dictionary, don't accept it
         if (!mDict.Contains (mGuess[mY])) {
            mBadWord = mGuess[mY];
            return;
         }
         mX = 0;
         if (mGuess[mY++] == mWord) { mSucceeded = true; } else if (mY == 6) mFailed = true;
         return;
      }
      char ch = char.ToUpper (info.KeyChar);
      if (ch is >= 'A' and <= 'Z' && mX < 5) {
         // Handle letter keys to input a new character
         Set (mX++, mY, ch);
         return;
      }

      // Set a particular character of a particular guess string
      void Set (int x, int y, char ch) {
         var array = mGuess[y].ToCharArray ();
         array[x] = ch;
         mGuess[y] = new string (array);
      }
   }

   /// <summary>Saves the board as text, with the colors as annotations</summary>
   /// {x} green, [x] blue, (x) gray, and a plain letter otherwise.
   /// The error / result message (if any) follows the keyboard.
   public void SaveBoard (StreamWriter writer) {
      for (int y = 0; y < 6; y++) {
         string line = "";
         for (int x = 0; x < 5; x++) line += Annotate (CellChar (x, y), CellColor (x, y));
         writer.WriteLine (line.TrimEnd ());
      }
      writer.WriteLine ();
      string keys = "";
      for (int i = 0; i < 26; i++) {
         keys += Annotate ((char)('A' + i), KeyColor ((char)('A' + i)));
         if (i % 7 == 6 || i == 25) { writer.WriteLine (keys.TrimEnd ()); keys = ""; }
      }
      // Then the messages shown below the board
      if (ErrorMessage != null) writer.WriteLine (ErrorMessage);
      if (GameOver) writer.WriteLine (ResultMessage);
   }
   #endregion

   #region Implementation -------------------------------------------
   // Converts a letter and its color to the text annotation
   static string Annotate (char ch, ConsoleColor color) {
      if (ch == '\u00b7') ch = '.';
      if (ch == '\u25cc') ch = '*';
      return color switch {
         Green => $"{{{ch}}}",
         Blue => $"[{ch}]",
         DarkGray => $"({ch})",
         _ => $" {ch} "
      };
   }
   // Color of a letter in the guess grid
   ConsoleColor CellColor (int x, int y) {
      char ch = mGuess[y][x];
      if (y >= mY) return Gray;
      if (mWord[x] == ch) return Green;
      // Copies of ch not matched exactly, minus those already taken by earlier misplaced letters
      string guess = mGuess[y];
      int free = Enumerable.Range (0, 5).Count (i => mWord[i] == ch && guess[i] != ch);
      int used = Enumerable.Range (0, x).Count (i => guess[i] == ch && mWord[i] != ch);
      return used < free ? Blue : DarkGray;
   }

   // Character shown in the guess grid
   char CellChar (int x, int y) {
      char ch = mGuess[y][x];
      if (ch == ' ') ch = '\u00b7';
      if (x == mX && y == mY) ch = '\u25cc';
      return ch;
   }

   // Set up suitable colors and clear the screen
   void ClearScreen () {
      BackgroundColor = Black;
      Clear ();
      GRIDX = WindowWidth / 2 - 7;
      KBDX = WindowWidth / 2 - 16;
      CursorVisible = false;
      OutputEncoding = System.Text.Encoding.Unicode;
   }

   // Display the current state of the board
   void DisplayBoard () {
      // First, display the game state
      for (int y = 0; y < 6; y++)
         for (int x = 0; x < 5; x++)
            Put (x * 3 + GRIDX, y * 2 + GRIDY, CellColor (x, y), CellChar (x, y));

      // Then, add the 'keyboard hint display' - this shows the keys
      // that we've already used along with some color codes
      Put (KBDX, KBDY - 2, DarkGray, new string ('_', 31));
      for (int i = 0; i < 26; i++)
         Put (i % 7 * 5 + KBDX, i / 7 + KBDY, KeyColor ((char)('A' + i)), (char)('A' + i));

      // If the user has recently typed in a word that is not in the
      // dictionary, display that
      string error = ErrorMessage ?? new string (' ', 20);
      Put (WindowWidth / 2 - 10, RESULTY + 1, Yellow, error);
   }

   // Color of a key in the 'keyboard' at the bottom
   ConsoleColor KeyColor (char ch) {
      ConsoleColor color = White;                                 // Not yet used
      for (int y = 0; y < mY; y++)
         for (int x = 0; x < 5; x++) {
            if (mGuess[y][x] != ch) continue;
            var cell = CellColor (x, y);
            if (cell == Green) return Green;
            if (cell == Blue || color == White) color = cell;
         }
      return color;
   }

   // Helper routine to load strings from a assembly-manifest resource file
   string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ()
                                 .GetManifestResourceStream ($"Wordle.data.{file}")
                         ?? throw new InvalidOperationException ($"Resource not found: {file}");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ()
                   .Split ('\n', StringSplitOptions.TrimEntries
                                 | StringSplitOptions.RemoveEmptyEntries);
   }

   // Print the final result
   void PrintResult () {
      Put (KBDX, RESULTY, DarkGray, new string ('_', 31));
      if (mSucceeded)
         Put (WindowWidth / 2 - 15, RESULTY + 2, Green, ResultMessage);
      else
         Put (WindowWidth / 2 - 13, RESULTY + 2, Yellow, ResultMessage);
      Put (WindowWidth / 2 - 11, RESULTY + 4, White, "Press any key to quit");
      ReadKey ();
      WriteLine ();
   }

   // Writes data in the given color at the given position
   void Put (int x, int y, ConsoleColor color, object data) {
      CursorLeft = x; CursorTop = y; ForegroundColor = color;
      Write (data);
      ResetColor ();
   }
   #endregion

   #region Private data ---------------------------------------------
   readonly string? mSecret;                    // Fixed secret word (testing only)
   string[] mDict = [];                         // The dictionary of all possible words
   string mWord = "";                           // The word the computer has selected
   string[] mGuess = { "     ", "     ", "     ", "     ", "     ", "     " };   // The 6 guesses of the user
   int mY = 0;                                  // The word we're typing into now
   int mX = 0;                                  // The letter within that word we're typing in
   string? mBadWord;                            // Set if the user types in a word not in the dictionary
   bool mSucceeded;                             // User succeeded in guessing the word
   bool mFailed;                                // User failed to guess the word
   int GRIDX = 3, GRIDY = 1;                    // Position of the guess grid
   int KBDX = 3, KBDY = 14;                     // Position of the 'keyboard'
   readonly int RESULTY = 18;                   // Row of the result message
   #endregion
}
#endregion

#region Class Program -----------------------------------------------------------------------------
/// <summary>Starts the game</summary>
class Program {
   static void Main () => new Wordle ().Run ();
}
#endregion