# DCIT318 Assignment 1 - Student ID: 11074648

This repository contains three C# console applications as part of Assignment 1.

## Programs

### 1. Grade Calculator (`gradeCalculator.cs`)
- Prompts user to enter a numerical grade (0-100)
- Displays corresponding letter grade:
  - 90 and above: A
  - 80-89: B
  - 70-79: C
  - 60-69: D
  - Below 60: F
- Includes input validation and error handling

### 2. Ticket Price Calculator (`ticketPriceCalculator.cs`)
- Calculates movie ticket prices based on age
- Standard price: GHC10.00
- Discounted price: GHC7.00 for:
  - Children (age 12 and below)
  - Senior citizens (age 65 and above)
- Includes age validation and discount reason display

### 3. Triangle Type Identifier (`trianlgeleTypeIdentifier.cs`)
- Determines triangle type based on three side lengths
- Types identified:
  - Equilateral: All three sides equal
  - Isosceles: Two sides equal
  - Scalene: No sides equal
- Validates triangle inequality theorem
- Includes input validation for positive numbers

## How to Run

### Prerequisites
- .NET Framework 4.x or later
- C# Compiler (csc.exe)

### Compilation
```bash
# Compile individual programs
csc gradeCalculator.cs
csc ticketPriceCalculator.cs
csc trianlgeleTypeIdentifier.cs
```

### Execution
```bash
# Run the programs
./gradeCalculator.exe
./ticketPriceCalculator.exe
./trianlgeleTypeIdentifier.exe
```

## Testing

All programs have been thoroughly tested with:
- Valid inputs within expected ranges
- Boundary conditions
- Invalid inputs (text, negative numbers, out-of-range values)
- Edge cases specific to each program's logic

## Author
Student ID: 11074648
Course: DCIT318
Assignment: 1
