// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// MyPriorityQueue.cs
// Custom PriorityQueue implementation
// ------------------------------------------------------------------------------------------------
namespace CustomPriorityQueue;

#region Class MyPriorityQueue ---------------------------------------------------------------------
/// <summary>Implements a custom min-heap priority queue</summary>
public class MyPriorityQueue<T> where T : IComparable<T> {
   #region Constructors ---------------------------------------------
   public MyPriorityQueue () => mHeap = [];
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mHeap.Count;

   /// <summary>Returns true if the queue is empty; otherwise, false</summary>
   public bool IsEmpty => mHeap.Count == 0;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Removes all elements from the queue</summary>
   public void Clear () => mHeap.Clear ();

   /// <summary>Adds an element to the queue</summary>
   public void Enqueue (T value) {
      mHeap.Add (value);
      int child = mHeap.Count - 1, parent = (child - 1) / 2;
      while (child > Root && IsLess (child, parent)) {   // Move up while smaller than the parent
         Swap (child, parent);
         child = parent;
         parent = (child - 1) / 2;
      }
   }

   /// <summary>Removes and returns the smallest element from the queue</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Priority queue is empty.");
      T min = mHeap[Root];
      mHeap[Root] = mHeap[^1];
      mHeap.RemoveAt (mHeap.Count - 1);
      int current = Root, smallest = Smallest (current);
      while (smallest != current) {   // Move down while a child is smaller
         Swap (current, smallest);
         current = smallest;
         smallest = Smallest (current);
      }
      return min;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Returns the index of the smallest among the node and its two children
   int Smallest (int index) {
      int smallest = index, left = 2 * index + 1, right = left + 1;
      if (left < mHeap.Count && IsLess (left, smallest)) smallest = left;
      if (right < mHeap.Count && IsLess (right, smallest)) smallest = right;
      return smallest;
   }

   // Returns true if the element at index a is smaller than the one at index b
   bool IsLess (int a, int b) => mHeap[a].CompareTo (mHeap[b]) < 0;

   // Swaps the elements at the given two indices
   void Swap (int a, int b) => (mHeap[a], mHeap[b]) = (mHeap[b], mHeap[a]);
   #endregion

   #region Fields ---------------------------------------------------
   const int Root = 0;
   readonly List<T> mHeap;
   #endregion
}
#endregion