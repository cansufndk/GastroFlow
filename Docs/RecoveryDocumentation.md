# GastroFlow – JSON Backup and Recovery

## 1. Introduction

GastroFlow uses local JSON files to store restaurant data.

The persistence layer protects existing records through
validation, temporary files and backup files.

This document explains data storage, error handling,
backup creation and manual recovery procedures.

---

## 2. Data Storage

The application uses System.Text.Json for serialization
and deserialization.

The main data files are:

```text
Data/
├── categories.json
├── menu.json
└── orders.json
```

The data directory is configurable through
GastroFlow.Web/appsettings.json.

```json
{
  "GastroFlow": {
    "DataDirectory": "../Data"
  }
}
```

The application does not require a database server.

---

## 3. Persistence Architecture

The persistence layer implements the Repository Pattern.

Main components:

- IRepository
- JsonRepository
- MappedRepository
- DataIntegrityService

The user interface does not directly manage JSON files.

Application services communicate with repository
interfaces to perform data operations.

---

## 4. Safe Saving Mechanism

Source: JsonRepository.cs

Before saving records, the repository validates
the collection.

The saving process follows these steps:

1. Validate all records.
2. Serialize records into JSON.
3. Write the JSON into a temporary file.
4. Create a backup of the existing data file.
5. Replace the original file with the temporary file.
6. Remove the remaining temporary file.

### Saving Workflow

```mermaid
flowchart TD
    A[Save Request] --> B[Validate Records]
    B --> C{Valid Records?}
    C -->|No| D[Reject Operation]
    C -->|Yes| E[Serialize JSON]
    E --> F[Write Temporary File]
    F --> G{Original File Exists?}
    G -->|Yes| H[Create Backup]
    G -->|No| I[Replace Original File]
    H --> I
    I --> J[Clean Temporary File]
    J --> K[Save Completed]
```

This approach reduces the risk of damaging
existing data during saving.

---

## 5. Backup Files

The repository uses the following file extensions:

| Extension | Purpose                  |
| --------- | ------------------------ |
| .json     | Current application data |
| .tmp      | Temporary saving file    |
| .bak      | Previous version backup  |

Example:

```text
Data/
├── categories.json
├── categories.json.bak
├── menu.json
├── menu.json.bak
├── orders.json
└── orders.json.bak
```

A backup is created when an existing data file
is replaced.

The first successful save does not create a backup
because no previous file exists.

Each subsequent backup replaces the previous backup.

The application does not maintain a complete
backup history.

---

## 6. Data Integrity Validation

The repository validates:

- Null records.
- Invalid identifiers.
- Duplicate identifiers.

Domain models and application services provide
additional business validation.

The DataIntegrityService checks relationships
between stored records.

Examples:

- Menu items must reference existing categories.
- Order items must reference valid menu items.
- Record identifiers must remain valid and unique.

Data integrity is validated during application startup.

If validation fails, the application logs the error
and prevents normal startup.

Existing JSON files are not silently replaced.

---

## 7. Error Handling

| Scenario                       | System Behavior                          |
| ------------------------------ | ---------------------------------------- |
| Missing JSON file              | Returns an empty collection              |
| Malformed JSON                 | Throws InvalidDataException              |
| Duplicate IDs                  | Rejects invalid records                  |
| Invalid record ID              | Rejects invalid records                  |
| Null records                   | Rejects invalid records                  |
| Missing record during update   | Throws KeyNotFoundException              |
| Missing record during deletion | Throws KeyNotFoundException              |
| Unauthorized file access       | Reports an IOException during loading    |
| Invalid data relationships     | Rejects data during integrity validation |
| Unavailable storage directory  | File or directory operation fails        |

### Missing Files

A missing JSON file is treated as an empty collection.

This supports first-time application execution.

However, missing files may cause relationship
validation errors when other files contain
dependent records.

### Corrupted JSON

Malformed JSON is not treated as an empty collection.

The repository throws an exception and prevents
normal read and write operations on the corrupted file.

This protects existing data from silent replacement.

### Unavailable Storage

File access and directory creation errors are
reported through exceptions.

The application cannot continue normally when
the required storage location is unavailable.

---

## 8. Manual Recovery Procedure

If a data file becomes corrupted, follow these steps.

### Step 1: Stop the Application

Press Ctrl + C in the terminal.

### Step 2: Preserve Existing Data

Create a copy of the complete Data directory.

Do not delete the corrupted files or available backups.

### Step 3: Identify the Problem

Check the application logs to identify the
affected file or invalid relationship.

### Step 4: Inspect Backup Files

Check the available .bak files.

Verify that the backup contains valid JSON.

### Step 5: Restore Valid Data

Copy the selected backup over the affected JSON file.

For example:

```bash
cp Data/menu.json.bak Data/menu.json
```

Restore related files when necessary.

The restored files must contain consistent
identifiers and relationships.

### Step 6: Restart the Application

```bash
dotnet run --project GastroFlow.Web/GastroFlow.Web.csproj --launch-profile http
```

### Step 7: Verify Recovery

Check that:

- The application starts successfully.
- Categories are available.
- Menu items are available.
- Orders are available.
- Relationships are valid.
- Reports display consistent information.

If validation still fails, stop the application
and inspect the preserved data again.

---

## 9. Automated Persistence Tests

Source: GastroFlow.OOP.Tests/PersistenceTests.cs

The persistence test suite includes the following tests:

| Test                                       | Purpose                    |
| ------------------------------------------ | -------------------------- |
| MissingFile_ReturnsEmptyCollection         | Missing file handling      |
| Category_RoundTrip_PreservesData           | Category persistence       |
| MenuItems_RoundTrip_PreservesConcreteTypes | Type preservation          |
| Order_RoundTrip_PreservesRelationships     | Order persistence          |
| Update_PersistsChanges                     | Update persistence         |
| Delete_RemovesStoredRecord                 | Delete persistence         |
| Add_RejectsDuplicateId                     | Duplicate prevention       |
| CorruptedJson_RejectsReadAndWrite          | Corruption protection      |
| StoredDuplicateIds_AreRejected             | Stored data validation     |
| InvalidDomainData_IsRejected               | Domain validation          |
| Update_CreatesBackup                       | Backup creation            |
| Save_RemovesTemporaryFile                  | Temporary file cleanup     |
| Integrity_ValidRelationships_AreAccepted   | Valid relationships        |
| Integrity_MissingCategory_IsRejected       | Invalid category reference |
| Integrity_MissingMenuItem_IsRejected       | Invalid menu reference     |

The test suite contains 17 persistence tests.

Final execution results must be verified before
academic submission.

### Run Persistence Tests

```bash
dotnet test GastroFlow.OOP.Tests/GastroFlow.OOP.Tests.csproj --filter FullyQualifiedName~PersistenceTests
```

### Additional Verification Required

Unavailable storage locations and failed save operations
must be tested separately.

The expected behavior is that errors are reported
and existing valid data is preserved.

---

## 10. Demonstration Scenario

The following scenario demonstrates persistence
and backup functionality.

1. Start the application.
2. Create a category.
3. Create a menu item.
4. Inspect the generated JSON files.
5. Update the menu item price.
6. Inspect the generated backup file.
7. Stop the application.
8. Restart the application.
9. Verify that the updated records are available.
10. Run the persistence tests.

Corruption and recovery demonstrations must use
an isolated data directory.

Normal application data must not be damaged
during academic demonstrations.

---

## 11. Current Limitations

The current persistence implementation is designed
for an academic application.

Limitations include:

- Only one previous backup per data file.
- No automatic backup restoration.
- No scheduled backups.
- No cloud backup.
- No database transactions.
- No coordinated multi-file rollback.
- No guaranteed recovery from every possible
  filesystem or hardware failure.

The repository uses an instance-level lock.

This does not provide distributed or multi-process
transaction protection.

---

## 12. Future Improvements

A commercial version may include:

- Database integration.
- Database transactions.
- Automatic backup scheduling.
- Versioned backups.
- Automatic recovery.
- Centralized error monitoring.
- Multi-user concurrency management.

---

## 13. Conclusion

GastroFlow implements JSON-based persistence,
record validation, temporary file saving
and previous-version backups.

The system rejects corrupted data instead of
silently replacing it.

Manual recovery procedures and automated tests
support data integrity and reliability.

The current implementation demonstrates practical
persistence concepts within the academic project scope.

---

GastroFlow – Academic Edition
Universum International College
Academic Year 2026/2027
