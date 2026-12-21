# GastroFlow – Test Strategy

## Testing Framework

The project uses xUnit for automated testing.

## Test Objectives

- Verify domain model correctness.
- Validate business rules.
- Verify discount calculations.
- Test JSON persistence and recovery mechanisms.
- Validate data relationships.
- Verify algorithm correctness.
- Compare data structure performance.

## Test Coverage

| Test Group              | Test Cases |
| ----------------------- | ---------: |
| Algorithms              |         50 |
| OOP Domain and Strategy |         26 |
| Persistence             |         15 |
| Application Services    |         20 |
| Total Planned           |        111 |

## OOP Testing

- Domain validation
- Inheritance and polymorphism
- Order lifecycle
- Discount strategies
- Business rules
- Sales reports

## Persistence Testing

- Missing JSON files
- Corrupted JSON files
- Duplicate IDs
- Serialization and deserialization
- Concrete type preservation
- Backup creation
- Temporary file cleanup
- Invalid relationships

Each persistence test uses an isolated temporary directory.

## Algorithm Testing

- Empty data structures
- Record insertion
- Duplicate records
- Record searching
- Record updating
- Record deletion
- Ordered listing
- LL, RR, LR and RL rotations
- AVL balance validation
- Merge Sort correctness
- Deterministic data generation

## Performance Testing

Dataset sizes: 1000, 5000 and 10000.

Search operations: 1000 per repetition.

Repetitions: 5.

Random seed: 42.

Measurement tool: Stopwatch.

Build configuration: Release.

## Test Execution

Run all tests:

    dotnet test -c Release

Run OOP tests:

    dotnet test GastroFlow.OOP.Tests -c Release

Run Algorithms tests:

    dotnet test GastroFlow.Algorithms.Tests -c Release

## Evidence

Test results and benchmark measurements are stored in:

- Docs/Evidence/OOP
- Docs/Evidence/Algorithms

## Limitations

Automated tests do not currently cover browser interaction,
multi-user concurrency or production deployment.
