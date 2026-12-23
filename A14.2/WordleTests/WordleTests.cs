// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// Tests the Wordle game: keys, colors and win / loss handling
// ------------------------------------------------------------------------------------------------
using System.Diagnostics;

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

   /// <summary>A rejected word is erased with Backspace and a valid one typed</summary>
   [TestMethod]
   public void InvalidFixed () => Check ("ABOUT", "XXXXX\r\b\b\b\b\bALERT\r", "InvalidFixed.txt");

   /// <summary>Backspace works in a later row</summary>
   [TestMethod]
   public void LaterRow () => Check ("ABOUT", "ALERT\rCRAXX\b\bNE\r", "LaterRow.txt");

   /// <summary>A repeated letter is colored only as often as it is in the secret</summary>
   [TestMethod]
   public void Repeated () => Check ("ABOUT", "BIBLE\r", "Repeated.txt");

   /// <summary>A key keeps its best color</summary>
   [TestMethod]
   public void KeyColor () => Check ("ABOUT", "ALERT\rCRANE\r", "KeyColor.txt");

   /// <summary>Keys sent after a win change nothing</summary>
   [TestMethod]
   public void AfterWin () => Check ("ABOUT", "ABOUT\rA\b<\r", "AfterWin.txt");

   /// <summary>Keys sent after a loss change nothing</summary>
   [TestMethod]
   public void AfterLoss () => Check ("ABOUT", "ALERT\rCRANE\rSLATE\rPLANT\rBRAIN\rTRACE\rA\b<\r", "AfterLoss.txt");

   /// <summary>Correct guess on the sixth try</summary>
   [TestMethod]
   public void WonSixth () => Check ("ABOUT", "ALERT\rCRANE\rSLATE\rPLANT\rBRAIN\rABOUT\r", "WonSixth.txt");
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

   // Forces the secret word, then sends the keys, saving the board after each one
   static void Play (string secret, string keys, StreamWriter writer) {
      var game = new Wordle (secret);
      game.SelectWord ();
      foreach (char c in keys) {
         game.UpdateGameState (Key (c));
         game.SaveBoard (writer);
         writer.WriteLine ();
      }
   }

   // Saves the board after each key to Actual_<file> and compares it with Ref\<file> in the output folder.
   // If they differ, WinMerge opens (see CheckTextFilesEqual) and the test fails.
   static void Check (string secret, string keys, string file) {
      string reference = Path.Join (AppContext.BaseDirectory, "Ref", file);
      string actual = Path.Join (AppContext.BaseDirectory, $"Actual_{file}");
      Assert.IsTrue (File.Exists (reference), $"Reference file missing: {reference}");
      using (var writer = new StreamWriter (actual))
         Play (secret, keys, writer);
      Assert.IsTrue (CheckTextFilesEqual (reference, actual), $"Boards differ:\n  {reference}\n  {actual}");
   }

   // Compares two text files if they differ,starts WinMerge to show a visual diff
   static bool CheckTextFilesEqual (string f1, string f2) {
      if (File.ReadAllText (f1).ReplaceLineEndings () == File.ReadAllText (f2).ReplaceLineEndings ()) return true;
      if (File.Exists (WINMERGE)) Process.Start (WINMERGE, $"\"{f1}\" \"{f2}\"");
      return false;
   }
   #endregion

   #region Constants ------------------------------------------------
   const string WINMERGE = @"C:\Program Files\WinMerge\WinMergeU.exe";
   #endregion
}
#endregion