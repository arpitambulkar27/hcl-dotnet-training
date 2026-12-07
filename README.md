# HCL .NET Training

Code and notes from my HCL .NET training: C# fundamentals, OOP concepts, collections, small menu-driven programs, plus a bit of SQL and .NET web configuration.

Most files were first written and run in an online C# compiler, so each `.cs` file is a standalone program with its own `Main()`. Run them one at a time, not together in one project.

## Folder Structure

```
hcl/
├── csharp/
│   ├── 01-basics/         Variables, data types, type conversion, console input, arrays, loops, constructors
│   ├── 02-oops/           Inheritance, method overriding, abstract classes, interfaces, enums
│   ├── 03-collections/    Dictionary, HashSet, Queue notes
│   ├── 04-programs/       Menu-driven programs (bank account, employee portal, shopping cart)
│   └── notes/             Theory notes (inheritance types, constructor calling, overriding, interface)
├── sql/
│   └── 01-ddl/            CREATE TABLE with a foreign key
├── dotnet-web/            Database connection string for localhost (SQL Server)
└── notes/                 General concepts
```

## What's Covered

**C# basics**
- Printing, variables, data types, string interpolation
- Type conversion (`Convert.ToInt32`, `int.Parse`)
- Reading console input, arrays, `for` loops
- Constructors, constructor chaining with `this(...)`

**OOP**
- Inheritance: single, multilevel, hierarchical
- Constructor calling hierarchy
- Method overriding with `virtual` / `override`
- Abstract classes and abstract inheritance
- Interfaces
- Enums

**Collections**
- `Dictionary<TKey, TValue>`: add, search, remove, iterate
- `HashSet<T>`: unique values, union, intersection, except

**Programs**
- Bank account with inheritance (`SavingsAccount` extends `BankAccount`)
- Bank account with an abstract base class (`SavingsAccount`, `CurrentAccount`, interest calculation)
- Employee portal using a `Dictionary` (add, search, display, remove)
- Shopping cart (work in progress)

**SQL**
- `CREATE TABLE` with a foreign key reference

## File Status

These files are training notes and exercises kept as written in class, so a few are incomplete:

| File | Status |
|------|--------|
| `04-programs/ShoppingCart.cs` | Work in progress, does not compile yet |
| `02-oops/MethodOverriding.cs` | Note-style snippet, not runnable as is |
| `02-oops/AbstractClassInheritance.cs` | Note-style snippet, needs a small cleanup to compile |
| `02-oops/Interface.cs` | Note-style snippet, not runnable as is |

All other `.cs` files are complete programs.

## How to Run

**Online:** paste a single `.cs` file into any online C# compiler and run it.

**Locally** (requires the .NET SDK):

```bash
dotnet new console -o DemoApp
cd DemoApp
# replace Program.cs with the contents of the .cs file you want to run
dotnet run
```

Only one `Main()` can exist per project, so use a fresh project for each file.