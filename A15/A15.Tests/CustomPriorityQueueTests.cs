// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation
// ------------------------------------------------------------------------------------------------
using CustomPriorityQueue;

#region class CustomPriorityQueueTests ------------------------------------------------------------
[TestClass]
[DoNotParallelize]   // All tests share one queue, so they must not run at the same time
public sealed class CustomPriorityQueueTests {
   #region Methods --------------------------------------------------
   // Covers IsEmpty, Count, Clear and the exception when dequeuing from an empty queue
   [TestMethod]
   public void TestEmptyQueue () {
      sQueue.Clear ();
      Assert.IsTrue (sQueue.IsEmpty);
      Assert.AreEqual (0, sQueue.Count);
      sQueue.Enqueue (45);
      Assert.IsFalse (sQueue.IsEmpty);
      Assert.AreEqual (1, sQueue.Count);
      bool isThrown = false;
      for (int i = 0; i < 2; i++) {   // The first Dequeue succeeds, the second one throws
         try { sQueue.Dequeue (); } catch (InvalidOperationException) { isThrown = true; }
      }
      Assert.IsTrue (isThrown);
      sQueue.Enqueue (10);
      sQueue.Clear ();
      Assert.IsTrue (sQueue.IsEmpty);
      Assert.AreEqual (0, sQueue.Count);
   }

   // One input covering negatives, zero, duplicates and every move up and down the heap
   [TestMethod]
   public void TestEnqueueDequeue () {
      List<int> nums = [5, -3, 8, 0, 0, 7, -3, 9, 1, 4];
      sQueue.Clear ();
      foreach (int num in nums) sQueue.Enqueue (num);
      Assert.AreEqual (nums.Count, sQueue.Count);
      nums.Sort ();
      for (int pos = 0; pos < nums.Count; pos++) {
         Assert.AreEqual (nums.Count - pos, sQueue.Count);
         Assert.AreEqual (nums[pos], sQueue.Dequeue ());
      }
      Assert.IsTrue (sQueue.IsEmpty);
   }

   // Covers random input
   [TestMethod]
   public void TestRandom () {
      sQueue.Clear ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0; i < 10; i++) {
         int rNum = random.Next (100);
         sQueue.Enqueue (rNum);
         nums.Add (rNum);
      }
      nums.Sort ();
      foreach (int num in nums) Assert.AreEqual (num, sQueue.Dequeue ());
      Assert.IsTrue (sQueue.IsEmpty);
   }
   #endregion

   #region Private data ---------------------------------------------
   // The single queue shared by all tests
   static readonly MyPriorityQueue<int> sQueue = new ();
   #endregion
}
#endregion