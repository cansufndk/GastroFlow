# GastroFlow – Algorithm Pseudocode

## 1. Introduction

This document describes the algorithms implemented
in the GastroFlow Engineering Lab.

The system compares three data structures:

- List
- Binary Search Tree (BST)
- AVL Tree

Merge Sort is implemented manually for sorting records.

All three data structures implement the common
IRecordStore interface.

---

## 2. Data Model

The algorithms use fictional restaurant menu records.

Each record is represented by MenuRecord.

The record ID is used as the unique search key.

### Common Operations

- Insert
- Search
- Update
- Delete
- GetAllOrdered

### Common Rules

- Duplicate IDs are not allowed.
- Missing records must be handled safely.
- Updating a record must preserve its ID.
- Ordered results must follow ascending ID order.

---

## 3. List-Based Storage

Source: GastroFlow.Algorithms/Linear/ListStore.cs

The List implementation stores records sequentially.

It is used as the baseline for performance comparison.

### 3.1 Insert

```text
ALGORITHM ListInsert(record)

    IF Search(record.ID) is not NULL
        RETURN FALSE
    END IF

    ADD record to list

    RETURN TRUE

END ALGORITHM
```

Time Complexity: O(n)

The duplicate ID check requires a linear search.

### 3.2 Search

```text
ALGORITHM ListSearch(id)

    FOR EACH record IN list

        IF record.ID = id
            RETURN record
        END IF

    END FOR

    RETURN NULL

END ALGORITHM
```

Time Complexity: O(n)

### 3.3 Update

```text
ALGORITHM ListUpdate(record)

    FOR i FROM 0 TO list.Count - 1

        IF list[i].ID = record.ID

            list[i] = record

            RETURN TRUE

        END IF

    END FOR

    RETURN FALSE

END ALGORITHM
```

Time Complexity: O(n)

### 3.4 Delete

```text
ALGORITHM ListDelete(id)

    FOR i FROM 0 TO list.Count - 1

        IF list[i].ID = id

            REMOVE list[i]

            RETURN TRUE

        END IF

    END FOR

    RETURN FALSE

END ALGORITHM
```

Time Complexity: O(n)

### 3.5 Ordered Listing

```text
ALGORITHM ListGetAllOrdered()

    RETURN MergeSortById(list)

END ALGORITHM
```

Time Complexity: O(n log n)

The original list is not modified.

---

## 4. Binary Search Tree

Source: GastroFlow.Algorithms/Trees/BinarySearchTree.cs

A Binary Search Tree stores records in nodes.

Each node contains:

- Record
- Left child
- Right child

Smaller IDs are stored on the left.
Larger IDs are stored on the right.

### 4.1 Insert

```text
ALGORITHM BSTInsert(record)

    IF root is NULL

        root = NEW Node(record)
        Count = Count + 1

        RETURN TRUE

    END IF

    current = root

    WHILE TRUE

        IF record.ID = current.Record.ID
            RETURN FALSE
        END IF

        IF record.ID < current.Record.ID

            IF current.Left is NULL

                current.Left = NEW Node(record)
                Count = Count + 1

                RETURN TRUE

            END IF

            current = current.Left

        ELSE

            IF current.Right is NULL

                current.Right = NEW Node(record)
                Count = Count + 1

                RETURN TRUE

            END IF

            current = current.Right

        END IF

    END WHILE

END ALGORITHM
```

Average Time Complexity: O(log n)

Worst Time Complexity: O(n)

### 4.2 Find Node

```text
ALGORITHM FindNode(id)

    current = root

    WHILE current is not NULL

        IF id = current.Record.ID
            RETURN current
        END IF

        IF id < current.Record.ID
            current = current.Left
        ELSE
            current = current.Right
        END IF

    END WHILE

    RETURN NULL

END ALGORITHM
```

### 4.3 Search

```text
ALGORITHM BSTSearch(id)

    node = FindNode(id)

    IF node is NULL
        RETURN NULL
    END IF

    RETURN node.Record

END ALGORITHM
```

Average Time Complexity: O(log n)

Worst Time Complexity: O(n)

### 4.4 Update

```text
ALGORITHM BSTUpdate(record)

    node = FindNode(record.ID)

    IF node is NULL
        RETURN FALSE
    END IF

    node.Record = record

    RETURN TRUE

END ALGORITHM
```

The record ID remains unchanged.

### 4.5 Delete

```text
ALGORITHM BSTDelete(id)

    parent = NULL
    current = root

    WHILE current is not NULL
          AND current.Record.ID != id

        parent = current

        IF id < current.Record.ID
            current = current.Left
        ELSE
            current = current.Right
        END IF

    END WHILE

    IF current is NULL
        RETURN FALSE
    END IF

    IF current.Left is not NULL
       AND current.Right is not NULL

        successorParent = current
        successor = current.Right

        WHILE successor.Left is not NULL

            successorParent = successor
            successor = successor.Left

        END WHILE

        current.Record = successor.Record

        parent = successorParent
        current = successor

    END IF

    IF current.Left is not NULL
        replacement = current.Left
    ELSE
        replacement = current.Right
    END IF

    IF parent is NULL

        root = replacement

    ELSE IF parent.Left = current

        parent.Left = replacement

    ELSE

        parent.Right = replacement

    END IF

    Count = Count - 1

    RETURN TRUE

END ALGORITHM
```

Deletion supports three cases:

1. A leaf node.
2. A node with one child.
3. A node with two children.

For a node with two children, the inorder successor
is used to preserve the BST ordering property.

### 4.6 Inorder Traversal

```text
ALGORITHM BSTGetAllOrdered()

    result = EMPTY LIST
    stack = EMPTY STACK
    current = root

    WHILE current is not NULL OR stack is not empty

        WHILE current is not NULL

            PUSH current INTO stack
            current = current.Left

        END WHILE

        current = POP stack

        ADD current.Record TO result

        current = current.Right

    END WHILE

    RETURN result

END ALGORITHM
```

Time Complexity: O(n)

The BST implementation uses iterative inorder
traversal with a stack.

---

## 5. AVL Tree

Source: GastroFlow.Algorithms/Trees/AvlTree.cs

An AVL Tree is a self-balancing Binary Search Tree.

Each node stores its height.

The tree uses rotations to maintain its balance.

### 5.1 Get Height

```text
ALGORITHM GetHeight(node)

    IF node is NULL
        RETURN 0
    END IF

    RETURN node.Height

END ALGORITHM
```

### 5.2 Update Height

```text
ALGORITHM UpdateHeight(node)

    node.Height = 1 + MAX(
        GetHeight(node.Left),
        GetHeight(node.Right)
    )

END ALGORITHM
```

### 5.3 Balance Factor

```text
ALGORITHM GetBalance(node)

    IF node is NULL
        RETURN 0
    END IF

    RETURN GetHeight(node.Left)
           - GetHeight(node.Right)

END ALGORITHM
```

A balanced node has a balance factor of:

- -1
- 0
- 1

A balance factor greater than 1 or less than -1
requires a rotation.

### 5.4 Right Rotation

```text
ALGORITHM RotateRight(y)

    x = y.Left
    temporary = x.Right

    x.Right = y
    y.Left = temporary

    UpdateHeight(y)
    UpdateHeight(x)

    RotationCount = RotationCount + 1

    RETURN x

END ALGORITHM
```

### 5.5 Left Rotation

```text
ALGORITHM RotateLeft(x)

    y = x.Right
    temporary = y.Left

    y.Left = x
    x.Right = temporary

    UpdateHeight(x)
    UpdateHeight(y)

    RotationCount = RotationCount + 1

    RETURN y

END ALGORITHM
```

Both individual rotations require O(1) time.

### 5.6 Rebalance

```text
ALGORITHM Rebalance(node)

    UpdateHeight(node)

    balance = GetBalance(node)

    IF balance > 1

        IF GetBalance(node.Left) < 0

            LastRotation = "LR"

            node.Left = RotateLeft(node.Left)

            RETURN RotateRight(node)

        END IF

        LastRotation = "LL"

        RETURN RotateRight(node)

    END IF

    IF balance < -1

        IF GetBalance(node.Right) > 0

            LastRotation = "RL"

            node.Right = RotateRight(node.Right)

            RETURN RotateLeft(node)

        END IF

        LastRotation = "RR"

        RETURN RotateLeft(node)

    END IF

    RETURN node

END ALGORITHM
```

### 5.7 Insert

```text
ALGORITHM AVLInsert(record)

    LastRotation = "None"
    inserted = FALSE

    root = InsertNode(root, record, REF inserted)

    IF inserted = TRUE
        Count = Count + 1
    END IF

    RETURN inserted

END ALGORITHM
```

```text
ALGORITHM InsertNode(node, record, REF inserted)

    IF node is NULL

        inserted = TRUE

        RETURN NEW AVLNode(record)

    END IF

    IF record.ID < node.Record.ID

        node.Left = InsertNode(
            node.Left, record, REF inserted
        )

    ELSE IF record.ID > node.Record.ID

        node.Right = InsertNode(
            node.Right, record, REF inserted
        )

    ELSE

        RETURN node

    END IF

    RETURN Rebalance(node)

END ALGORITHM
```

Time Complexity: O(log n)

Duplicate IDs are rejected.

### 5.8 Search

```text
ALGORITHM AVLSearch(id)

    node = FindNode(id)

    IF node is NULL
        RETURN NULL
    END IF

    RETURN node.Record

END ALGORITHM
```

The AVL tree uses the same iterative search logic
as the Binary Search Tree.

Time Complexity: O(log n)

### 5.9 Update

```text
ALGORITHM AVLUpdate(record)

    node = FindNode(record.ID)

    IF node is NULL
        RETURN FALSE
    END IF

    node.Record = record

    RETURN TRUE

END ALGORITHM
```

The ID does not change, so rebalancing is not required.

Time Complexity: O(log n)

### 5.10 Delete

```text
ALGORITHM AVLDelete(id)

    LastRotation = "None"
    deleted = FALSE

    root = DeleteNode(root, id, REF deleted)

    IF deleted = TRUE
        Count = Count - 1
    END IF

    RETURN deleted

END ALGORITHM
```

```text
ALGORITHM DeleteNode(node, id, REF deleted)

    IF node is NULL
        RETURN NULL
    END IF

    IF id < node.Record.ID

        node.Left = DeleteNode(
            node.Left, id, REF deleted
        )

    ELSE IF id > node.Record.ID

        node.Right = DeleteNode(
            node.Right, id, REF deleted
        )

    ELSE

        deleted = TRUE

        IF node.Left is NULL
            RETURN node.Right
        END IF

        IF node.Right is NULL
            RETURN node.Left
        END IF

        successor = node.Right

        WHILE successor.Left is not NULL
            successor = successor.Left
        END WHILE

        node.Record = successor.Record

        successorDeleted = FALSE

        node.Right = DeleteNode(
            node.Right,
            successor.Record.ID,
            REF successorDeleted
        )

    END IF

    RETURN Rebalance(node)

END ALGORITHM
```

Time Complexity: O(log n)

The AVL tree restores its balance after deletion.

### 5.11 Inorder Traversal

```text
ALGORITHM AVLGetAllOrdered()

    result = EMPTY LIST

    Traverse(root, result)

    RETURN result

END ALGORITHM
```

```text
ALGORITHM Traverse(node, result)

    IF node is NULL
        RETURN
    END IF

    Traverse(node.Left, result)

    ADD node.Record TO result

    Traverse(node.Right, result)

END ALGORITHM
```

Time Complexity: O(n)

Unlike the BST implementation, the AVL tree uses
recursive inorder traversal.

### 5.12 Balance Validation

```text
ALGORITHM ValidateBalance(node)

    IF node is NULL
        RETURN 0
    END IF

    left = ValidateBalance(node.Left)
    right = ValidateBalance(node.Right)

    IF left < 0 OR right < 0
        RETURN -1
    END IF

    IF ABS(left - right) > 1
        RETURN -1
    END IF

    actualHeight = 1 + MAX(left, right)

    IF node.Height != actualHeight
        RETURN -1
    END IF

    RETURN actualHeight

END ALGORITHM
```

```text
ALGORITHM IsBalanced()

    RETURN ValidateBalance(root) >= 0

END ALGORITHM
```

Time Complexity: O(n)

This operation verifies the balance and stored height
of every node.

---

## 6. AVL Rotation Cases

### 6.1 LL Rotation

Insertion sequence: 30, 20, 10

```text
Before:          After:

    30              20
   /               /  \
  20              10   30
 /
10
```

Solution: Right rotation.

### 6.2 RR Rotation

Insertion sequence: 10, 20, 30

```text
Before:          After:

10                  20
  \                /  \
   20             10   30
     \
      30
```

Solution: Left rotation.

### 6.3 LR Rotation

Insertion sequence: 30, 10, 20

```text
Before:          After:

    30              20
   /               /  \
  10              10   30
    \
     20
```

Solution:

1. Left rotation on the left child.
2. Right rotation on the unbalanced node.

### 6.4 RL Rotation

Insertion sequence: 10, 30, 20

```text
Before:          After:

10                  20
  \                /  \
   30             10   30
  /
 20
```

Solution:

1. Right rotation on the right child.
2. Left rotation on the unbalanced node.

---

## 7. Merge Sort

Source: GastroFlow.Algorithms/Sorting/MergeSort.cs

Merge Sort uses the divide-and-conquer approach.

The implementation supports sorting by ID and price.

It uses a comparison function to define the
sorting criteria.

### 7.1 Main Sort Operation

```text
ALGORITHM MergeSort(records, comparison)

    array = COPY records INTO ARRAY

    temporary = NEW ARRAY of array.Length

    SortInternal(
        array,
        temporary,
        0,
        array.Length - 1,
        comparison
    )

    RETURN read-only array

END ALGORITHM
```

The original input collection is not modified.

### 7.2 Recursive Division

```text
ALGORITHM SortInternal(
    array, temporary, left, right, comparison
)

    IF left >= right
        RETURN
    END IF

    middle = left + FLOOR((right - left) / 2)

    SortInternal(
        array, temporary,
        left, middle, comparison
    )

    SortInternal(
        array, temporary,
        middle + 1, right, comparison
    )

    Merge(
        array, temporary,
        left, middle, right, comparison
    )

END ALGORITHM
```

### 7.3 Merge Operation

```text
ALGORITHM Merge(
    array, temporary,
    left, middle, right, comparison
)

    i = left
    j = middle + 1
    k = left

    WHILE i <= middle AND j <= right

        IF comparison(array[i], array[j]) <= 0

            temporary[k] = array[i]
            i = i + 1

        ELSE

            temporary[k] = array[j]
            j = j + 1

        END IF

        k = k + 1

    END WHILE

    WHILE i <= middle

        temporary[k] = array[i]

        i = i + 1
        k = k + 1

    END WHILE

    WHILE j <= right

        temporary[k] = array[j]

        j = j + 1
        k = k + 1

    END WHILE

    FOR index FROM left TO right

        array[index] = temporary[index]

    END FOR

END ALGORITHM
```

### 7.4 Sorting Example

```text
Input:

[40, 10, 30, 20]

Divide:

[40, 10]    [30, 20]

Divide again:

[40] [10]   [30] [20]

Merge:

[10, 40]    [20, 30]

Final merge:

[10, 20, 30, 40]
```

### 7.5 Complexity

- Best Case: O(n log n)
- Average Case: O(n log n)
- Worst Case: O(n log n)
- Auxiliary Space: O(n)

Merge Sort is stable because equal elements from
the left half are selected first.

---

## 8. Algorithm Complexity Summary

| Operation       | List       | BST Average | BST Worst | AVL Worst |
| --------------- | ---------- | ----------- | --------- | --------- |
| Insert          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Search          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Update          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Delete          | O(n)       | O(log n)    | O(n)      | O(log n)  |
| Ordered listing | O(n log n) | O(n)        | O(n)      | O(n)      |

The List insertion operation requires O(n) time
because duplicate IDs must be checked.

BST performance depends on the tree height.

AVL maintains logarithmic height through rotations.

---

## 9. Standard Library Usage

The project uses standard .NET collections for
supporting operations:

- List<T>
- Stack<T>
- Arrays
- IEnumerable<T>
- IReadOnlyList<T>

The BST and AVL tree structures are implemented
manually using custom nodes.

Merge Sort is implemented manually without using
a built-in sorting algorithm.

---

## 10. Correctness and Validation

Algorithm correctness is verified through the
automated Algorithms test project.

Important validation scenarios include:

- Empty data structures.
- Duplicate IDs.
- Missing IDs.
- Successful insertion.
- Successful searching.
- Record updates.
- Record deletion.
- Ordered traversal.
- Sorted input.
- Reverse-sorted input.
- All four AVL rotation cases.
- AVL height and balance validation.
- Merge Sort correctness.

Final test results must be verified before submission.

---

## 11. Conclusion

The List implementation provides a simple baseline.

The Binary Search Tree provides efficient operations
when its height remains small.

The AVL Tree maintains balance and provides
predictable logarithmic performance.

Merge Sort provides stable and efficient sorting.

These implementations allow GastroFlow to demonstrate
algorithm correctness, performance differences and
data structure trade-offs within one application.

---

GastroFlow – Academic Edition
Universum International College
Academic Year 2026/2027
