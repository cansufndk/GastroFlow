# Performance Analysis

## Testing Environment

- Runtime: .NET 10.0.14
- Operating System: macOS 26.5.1
- Architecture: ARM64
- Logical Processors: 10
- Build Configuration: Release
- Dataset Sizes: 1,000, 5,000 and 10,000
- Search Operations: 1,000
- Repetitions: 5
- Random Seed: 42
- Measurement Tool: Stopwatch

## Results

The benchmark compares three data structures: List, Binary Search Tree and AVL Tree.

All structures use the same generated records and search IDs. Each measurement is repeated five times, and the average execution time is calculated.

For 10,000 records, List requires approximately 61.34 ms for insertion. BST requires 1.87 ms, while AVL requires 2.43 ms.

BST provides the fastest insertion and search performance in this experiment.

AVL is slightly slower because it performs height updates, balance checks and rotations.

## Correctness

All three data structures return 502 successful searches for each dataset size. This confirms that their successful search counts are consistent.

## Limitations

Execution times may change because of CPU activity, memory allocation, garbage collection and JIT compilation.

Some measurements do not increase consistently with dataset size. Therefore, the results should not be treated as exact theoretical complexity measurements.

The benchmark uses randomly ordered data. It does not measure performance with sorted or reverse-sorted input.

## Conclusion

BST provides the best measured performance for the generated random datasets.

However, AVL guarantees logarithmic insertion and search complexity in the worst case.

For applications that require predictable performance with different input orders, AVL is a suitable choice.
