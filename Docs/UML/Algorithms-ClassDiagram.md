classDiagram
direction TB

class MenuRecord {
+int Id
+string Name
+decimal Price
}

class IRecordStore {
<<interface>>
+int Count
+Insert(MenuRecord record) bool
+Search(int id) MenuRecord
+Update(MenuRecord record) bool
+Delete(int id) bool
+GetAllOrdered()
}

class ListStore {
-List~MenuRecord~ \_records
+Insert()
+Search()
+Update()
+Delete()
+GetAllOrdered()
}

class BinarySearchTree {
-BstNode \_root
+Insert()
+Search()
+Update()
+Delete()
+GetAllOrdered()
}

class BstNode {
+MenuRecord Record
+BstNode Left
+BstNode Right
}

class AvlTree {
-AvlNode \_root
+int Height
+int RootId
+int RotationCount
+string LastRotation
+Insert()
+Search()
+Update()
+Delete()
+GetAllOrdered()
+IsBalanced() bool
-RotateLeft()
-RotateRight()
-Rebalance()
-UpdateHeight()
}

class AvlNode {
+MenuRecord Record
+AvlNode Left
+AvlNode Right
+int Height
}

class MergeSort {
+Sort()
+SortById()
+SortByPrice()
}

class DataGenerator {
+Generate()
+GenerateSearchIds()
}

class BenchmarkService {
+Run()
}

class BenchmarkResult {
+string Structure
+int DatasetSize
+int SearchOperations
+int Repetitions
+double InsertMilliseconds
+double SearchMilliseconds
+int FoundRecords
}

IRecordStore <|.. ListStore
IRecordStore <|.. BinarySearchTree
IRecordStore <|.. AvlTree

ListStore "1" --> "0.._" MenuRecord
BinarySearchTree "1" _-- "0.._" BstNode
AvlTree "1" _-- "0..\*" AvlNode

BstNode --> MenuRecord
AvlNode --> MenuRecord

BstNode --> BstNode : children
AvlNode --> AvlNode : children

ListStore ..> MergeSort
DataGenerator ..> MenuRecord
BenchmarkService ..> DataGenerator
BenchmarkService ..> IRecordStore
BenchmarkService ..> BenchmarkResult
