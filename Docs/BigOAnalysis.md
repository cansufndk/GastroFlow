# GastroFlow – Big-O Complexity Analysis

## 1. Introduction

Big-O notation describes how the execution time
or memory usage of an algorithm grows when
the input size increases.

In GastroFlow, three data structures are compared:

- List
- Binary Search Tree (BST)
- AVL Tree

The project also implements Merge Sort manually.

The purpose of this analysis is to compare theoretical
complexity with actual benchmark measurements.

---

## 2. Big-O Notation

| Complexity | Name         | Description                        |
| ---------- | ------------ | ---------------------------------- |
| O(1)       | Constant     | Independent of input size          |
| O(log n)   | Logarithmic  | Grows slowly as input increases    |
| O(n)       | Linear       | Grows with input size              |
| O(n log n) | Linearithmic | Efficient comparison-based sorting |
| O(n²)      | Quadratic    | Grows quadratically                |

Where n represents the number of records.

---

## 3. List Complexity

Source: ListStore.cs

The List implementation stores records sequentially
using the standard .NET List collection.

| Operation            | Best Case  | Worst Case |
| -------------------- | ---------- | ---------- |
| Insert unique record | O(n)       | O(n)       |
| Search               | O(1)       | O(n)       |
| Update               | O(1)       | O(n)       |
| Delete               | O(n)       | O(n)       |
| Ordered listing      | O(n log n) | O(n log n) |
| Count                | O(1)       | O(1)       |

### Insertion

A normal List append has amortized O(1) complexity.

However, GastroFlow checks for duplicate IDs before
adding a new record.

This requires a linear search.

Therefore, successful insertion has O(n) complexity.

Inserting n unique records into an empty List
requires O(n²) total time.

### Search

Records are checked sequentially until the requested
ID is found.

The best case occurs when the first record matches.

The worst case occurs when the record is missing
or located at the end of the List.

### Delete

Deletion requires searching for the record and
shifting the remaining elements.

Therefore, deletion requires O(n) time.

### Ordered Listing

ListStore uses the manually implemented Merge Sort
algorithm instead of a built-in sorting method.

Time complexity: O(n log n).

---

## 4. Binary Search Tree Complexity

Source: BinarySearchTree.cs

The Binary Search Tree organizes records using
their unique identifiers.

Smaller IDs are stored in the left subtree.

Larger IDs are stored in the right subtree.

The complexity of tree operations depends on
the height of the tree.

| Operation            | Best Case | Average Case | Worst Case |
| -------------------- | --------- | ------------ | ---------- |
| Insert unique record | O(1)      | O(log n)     | O(n)       |
| Search               | O(1)      | O(log n)     | O(n)       |
| Update               | O(1)      | O(log n)     | O(n)       |
| Delete               | O(1)      | O(log n)     | O(n)       |
| Ordered traversal    | O(n)      | O(n)         | O(n)       |

### Balanced Tree

When records are distributed across both subtrees,
the tree height can remain logarithmic.

```text
        40
       /  \
     20    60
    / \    / \
   10 30  50 70
```

Search complexity: O(log n).

### Unbalanced Tree

Sorted insertion can produce an unbalanced tree.

```text
10
  \
   20
     \
      30
        \
         40
```

The tree behaves similarly to a linear structure.

Search complexity: O(n).

### Total Insertion Complexity

For randomly ordered input:

Expected complexity: O(n log n).

For sorted or reverse-sorted input:

Worst-case complexity: O(n²).

---

## 5. AVL Tree Complexity

Source: AvlTree.cs

The AVL Tree is a self-balancing Binary Search Tree.

Every node stores its height.

The tree calculates a balance factor:

Balance Factor = Left Height - Right Height

A valid AVL balance factor is:

- -1
- 0
- 1

When a node becomes unbalanced, rotations are used
to restore balance.

| Operation          | Worst Case |
| ------------------ | ---------- |
| Insert             | O(log n)   |
| Search             | O(log n)   |
| Update             | O(log n)   |
| Delete             | O(log n)   |
| Single rotation    | O(1)       |
| Double rotation    | O(1)       |
| Ordered traversal  | O(n)       |
| Balance validation | O(n)       |

### Rotation Complexity

The four rotation cases are:

- LL: Right rotation
- RR: Left rotation
- LR: Left rotation followed by right rotation
- RL: Right rotation followed by left rotation

Each individual rotation modifies a constant number
of node references and height values.

Therefore, a single or double rotation requires
O(1) time.

### Total Insertion Complexity

The AVL Tree maintains logarithmic height.

Inserting n records requires O(n log n) time
in the worst case.

This guarantee is the main advantage of AVL
compared with an ordinary Binary Search Tree.

---

## 6. Merge Sort Complexity

Source: MergeSort.cs

Merge Sort uses the divide-and-conquer approach.

The algorithm divides the input into smaller parts,
sorts each part and merges the sorted results.

```text
            [40, 10, 30, 20]
               /        \
          [40, 10]    [30, 20]
           /   \        /   \
         [40] [10]    [30] [20]
           \   /        \   /
          [10, 40]    [20, 30]
               \        /
            [10, 20, 30, 40]
```

### Time Complexity

| Case         | Complexity |
| ------------ | ---------- |
| Best Case    | O(n log n) |
| Average Case | O(n log n) |
| Worst Case   | O(n log n) |

The recurrence relation is:

T(n) = 2T(n/2) + O(n)

The input is divided into two parts.

Each level requires O(n) merging work.

There are O(log n) levels.

Therefore:

T(n) = O(n log n)

### Space Complexity

The implementation creates:

- A working array.
- A temporary array.
- A recursive call stack.

Auxiliary space complexity: O(n).

Recursive stack complexity: O(log n).

Overall auxiliary space complexity: O(n).

### Stability

Merge Sort is stable because equal elements from
the left half are selected first during merging.

The implementation supports sorting by ID and price.

The original input collection is not modified.

---

## 7. Overall Complexity Comparison

| Operation       | List       | BST Average | BST Worst | AVL Worst |
| --------------- | ---------- | ----------- | --------- | --------- |
| Insert          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Search          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Update          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Delete          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Ordered listing | O(n log n) | O(n)        | O(n)      | O(n)      |
| Storage space   | O(n)       | O(n)        | O(n)      | O(n)      |

### Building a Data Structure

| Structure | Expected Time | Worst Case |
| --------- | ------------- | ---------- |
| List      | O(n²)         | O(n²)      |
| BST       | O(n log n)    | O(n²)      |
| AVL       | O(n log n)    | O(n log n) |

The List requires duplicate ID validation
before every successful insertion.

The BST depends on the insertion order.

The AVL maintains balance automatically.

---

## 8. Memory Complexity

| Structure  | Storage Complexity | Additional Information            |
| ---------- | ------------------ | --------------------------------- |
| List       | O(n)               | Internal array                    |
| BST        | O(n)               | Left and right node references    |
| AVL        | O(n)               | Node references and stored height |
| Merge Sort | O(n) auxiliary     | Working and temporary arrays      |

Although all three data structures require O(n)
storage space, their actual memory usage may differ.

AVL nodes require additional height information.

Tree nodes also require references to their children.

The benchmark measures execution time, not actual
memory consumption.

---

## 9. Benchmark Methodology

The benchmark uses the same generated records
and search IDs for every data structure.

### Configuration

| Parameter           | Value           |
| ------------------- | --------------- |
| Dataset 1           | 1,000 records   |
| Dataset 2           | 5,000 records   |
| Dataset 3           | 10,000 records  |
| Search operations   | 1,000           |
| Repetitions         | 5               |
| Random seed         | 42              |
| Measurement tool    | Stopwatch       |
| Measurement unit    | Milliseconds    |
| Result aggregation  | Arithmetic mean |
| Build configuration | Release         |

### Testing Environment

- Runtime: .NET 10.0.14
- Operating System: macOS 26.5.1
- Architecture: ARM64
- Logical Processors: 10
- Benchmark Date: 21 December 2026

### Measurement Procedure

1. Generate deterministic menu records.
2. Generate identical search IDs.
3. Perform warm-up operations.
4. Create an empty data structure.
5. Measure insertion time.
6. Verify the number of inserted records.
7. Measure search time.
8. Verify successful search counts.
9. Repeat the experiment five times.
10. Calculate the arithmetic mean.

The execution order of the structures is changed
between repetitions to reduce order-related bias.

---

## 10. Actual Benchmark Results

The following results are taken from the existing
BenchmarkResults.csv evidence file.

All execution times are expressed in milliseconds.

### 10.1 Insertion Results

| Records |     List |     BST |     AVL |
| ------: | -------: | ------: | ------: |
|   1,000 |  4.20770 | 0.27844 | 0.50012 |
|   5,000 | 15.00764 | 1.72380 | 2.86910 |
|  10,000 | 61.34120 | 1.87150 | 2.43014 |

### 10.2 Search Results

Each measurement contains 1,000 search operations.

| Records |     List |     BST |     AVL |
| ------: | -------: | ------: | ------: |
|   1,000 |  8.23298 | 0.13658 | 0.18678 |
|   5,000 | 14.92696 | 0.04158 | 0.21682 |
|  10,000 |  9.35214 | 0.07306 | 0.11904 |

### 10.3 Search Correctness

| Records | List | BST | AVL |
| ------: | ---: | --: | --: |
|   1,000 |  502 | 502 | 502 |
|   5,000 |  502 | 502 | 502 |
|  10,000 |  502 | 502 | 502 |

All three structures returned the same number
of successful searches.

The benchmark also verifies the expected number
of successful searches.

This provides evidence of consistent search behavior.

---

## 11. Performance Comparison

### Insertion Performance

For 10,000 records:

- List: 61.34120 ms
- BST: 1.87150 ms
- AVL: 2.43014 ms

The BST completed insertion approximately
32.78 times faster than the List.

The AVL completed insertion approximately
25.24 times faster than the List.

These ratios apply only to this benchmark result.

### Search Performance

For 10,000 records and 1,000 search operations:

- List: 9.35214 ms
- BST: 0.07306 ms
- AVL: 0.11904 ms

Both tree structures performed faster than
the List in this experiment.

### BST vs AVL

BST achieved the lowest measured insertion
and search times for the tested datasets.

AVL introduces additional operations:

- Height updates.
- Balance factor calculations.
- Tree rotations.

These operations introduce additional constant costs.

However, AVL provides stronger worst-case
performance guarantees.

---

## 12. Theory vs Actual Results

The theoretical complexity predicts that:

- List searches grow linearly.
- BST performance depends on tree height.
- AVL maintains logarithmic search complexity.
- Merge Sort requires O(n log n) time.

The measured results generally support the expected
performance advantage of tree-based structures.

However, execution times do not always increase
consistently with dataset size.

For example, some search measurements decrease
when the dataset becomes larger.

This does not mean that the theoretical
complexity is incorrect.

Big-O describes asymptotic growth rather than
exact execution time.

The benchmark measures insertion and searching.

It does not directly measure Merge Sort,
deletion or memory consumption.

---

## 13. Benchmark Limitations

The results may be affected by:

- CPU activity.
- Garbage collection.
- JIT compilation.
- Memory allocation.
- Operating system scheduling.
- CPU cache behavior.
- Background applications.
- Timer precision.

The benchmark uses randomly ordered input data.

Sorted and reverse-sorted input are covered by
correctness testing but are not included in
the recorded performance benchmark.

Only five repetitions are used.

Standard deviation and confidence intervals
are not reported.

Therefore, the results should not be interpreted
as universal performance guarantees.

---

## 14. Recommended Data Structure

### List

Suitable for small collections where simplicity
is more important than search performance.

### Binary Search Tree

Suitable when input is reasonably distributed
and low implementation overhead is important.

### AVL Tree

Suitable when predictable performance is required
regardless of insertion order.

### Final Recommendation

BST provides the best measured performance
in the recorded random-input benchmark.

However, AVL is recommended for scenarios that
require reliable worst-case search and insertion
performance.

For larger menu datasets with frequent ID-based
search operations, AVL is a suitable candidate.

This recommendation applies to the Engineering Lab.

The current restaurant persistence layer uses
JSON repositories rather than AVL-based storage.

---

## 15. Reproducing the Benchmark

Run the following command from the project root:

```bash
dotnet run --project GastroFlow.BenchmarkRunner/GastroFlow.BenchmarkRunner.csproj -c Release -- Docs/Evidence/Algorithms
```

The benchmark generates:

- BenchmarkResults.csv
- BenchmarkEnvironment.txt

Existing benchmark evidence should be archived
before generating new results.

---

## 16. Evidence Files

- Docs/Evidence/Algorithms/BenchmarkResults.csv
- Docs/Evidence/Algorithms/BenchmarkEnvironment.txt
- Docs/Evidence/Algorithms/AlgorithmsPerformanceAnalysis.md
- Docs/AlgorithmPseudocode.md
- GastroFlow.Algorithms.Tests

---

## 17. Conclusion

GastroFlow demonstrates the relationship between
theoretical algorithm complexity and practical
execution performance.

List provides a simple baseline.

BST provides efficient average-case operations.

AVL provides predictable worst-case performance.

Merge Sort provides stable and efficient sorting.

The results demonstrate that selecting a data
structure requires understanding both theoretical
complexity and practical application requirements.

---

GastroFlow – Academic Edition
Universum International College
Academic Year 2026/2027
