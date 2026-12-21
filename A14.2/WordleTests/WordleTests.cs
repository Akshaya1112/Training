// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// Tests the Wordle game: keys, colors and win / loss handling
// ------------------------------------------------------------------------------------------------
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace WordleTests;

#region TestClass WordleTest ----------------------------------------------------------------------
/// <summary>Tests the keys, the colors and the win / loss handling of Wordle</summary>
[TestClass]
public class WordleTest {
   #region Methods --------------------------------------------------
   /// <summary>Empty board; delete on empty, non-letters, sixth letter and a short Enter change nothing</summary>
   [TestMethod]
   public void Empty () => Check ("ABOUT", "\b<1 {ABOUTX\b\b\b\b\bab\r\b\b", "Empty.txt");

   /// <summary>Lowercase is stored as uppercase; Backspace and Left arrow each erase one letter</summary>
   [TestMethod]
   public void BackspaceAndLeftArrow () => Check ("ABOUT", "abcd\b<", "AB.txt");

   /// <summary>A valid word is accepted (with colors); an unknown word shows the message</summary>
   [TestMethod]
   public void Enter () => Check ("ABOUT", "ALERT\rXXXXX\r", "Enter.txt");

   /// <summary>Correct guess on the second try</summary>
   [TestMethod]
   public void Won () => Check ("ABOUT", "ALERT\rABOUT\r", "Won.txt");

   /// <summary>Six wrong guesses</summary>
   [TestMethod]
   public void Lost () => Check ("ABOUT", "ALERT\rCRANE\rSLATE\rPLANT\rBRAIN\rTRACE\r", "Lost.txt");
   #endregion

   #region Implementation -------------------------------------------
   // Creates the key press for a character
   static ConsoleKeyInfo Key (char c) {
      var key = c switch {
         '\r' => ConsoleKey.Enter,
         '\b' => ConsoleKey.Backspace,
         '<' => ConsoleKey.LeftArrow,
         _ => (ConsoleKey)char.ToUpper (c)
      };
      return new (c, key, false, false, false);
   }

   // Forces the secret word, then sends the keys
   static Wordle Play (string secret, string keys) {
      var game = new Wordle (secret);
      game.SelectWord ();
      foreach (char c in keys) game.UpdateGameState (Key (c));
      return game;
   }

   // Saves the board to Actual_<file> and compares it with Ref\<file> in the project folder.
   // If they differ, WinMerge opens (see CheckTextFilesEqual) and the test fails.
   static void Check (string secret, string keys, string file, [CallerFilePath] string source = "") {
      string reference = Path.Combine (Path.GetDirectoryName (source)!, "Ref", file);
      string actual = Path.Combine (AppContext.BaseDirectory, "Actual_" + file);
      using (var writer = new StreamWriter (actual))
         Play (secret, keys).SaveBoard (writer);
      if (!File.Exists (reference)) File.WriteAllText (reference, "");   // so WinMerge can show the difference
      Assert.IsTrue (CheckTextFilesEqual (reference, actual), $"Boards differ:\n  {reference}\n  {actual}");
   }

   // Compares two text files (ignoring line-ending style). If they differ,
   // starts WinMerge to show a visual diff and waits until it is closed.
   static bool CheckTextFilesEqual (string f1, string f2) {
      if (File.ReadAllText (f1).ReplaceLineEndings () == File.ReadAllText (f2).ReplaceLineEndings ()) return true;
      var p = Process.Start (WINMERGE, $"\"{f1}\" \"{f2}\"");
      p?.WaitForExit ();
      return false;
   }
   #endregion

   #region Constants ------------------------------------------------
   const string WINMERGE = @"C:\Program Files\WinMerge\WinMergeU.exe";
   #endregion
}
#endregion