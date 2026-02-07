# Long Method - Code Smell Example

## Overview

This example demonstrates the **Long Method** code smell and how to refactor it using the **Extract Method** technique.

## The Problem

The `OrderProcessorBefore.cs` file contains a `ProcessOrder` method that is over 100 lines long and performs multiple responsibilities:

1. Validates customer data
2. Validates order data
3. Calculates subtotal
4. Applies discount logic
5. Calculates tax based on state
6. Calculates shipping costs
7. Updates order totals
8. Saves to database
9. Sends confirmation email
10. Updates inventory
11. Logs the transaction

This makes the method:
- Hard to read and understand
- Difficult to test individual pieces of logic
- Prone to bugs when making changes
- Violates Single Responsibility Principle

## The Solution

The `OrderProcessorAfter.cs` file shows the refactored version using **Extract Method**:

### Key Improvements

1. **Main method is now clear and readable** - The `ProcessOrder` method now reads like a high-level workflow
2. **Each extracted method has a single responsibility**
3. **Descriptive method names** - No need to read implementation to understand what happens
4. **Easier to test** - Each method can be tested independently
5. **Easier to maintain** - Changes to tax logic only affect `CalculateTax` method

### Extracted Methods

- `ValidateCustomer()` - Customer validation logic
- `ValidateOrder()` - Order validation logic
- `CalculateSubtotal()` - Subtotal calculation
- `CalculateDiscount()` - Discount logic
- `CalculateTax()` - Tax calculation
- `GetTaxRateForState()` - State-specific tax rates
- `CalculateShipping()` - Shipping cost logic
- `UpdateOrderTotals()` - Update order properties
- `SaveOrderToDatabase()` - Database persistence
- `SendConfirmationEmail()` - Email notification
- `BuildEmailBody()` - Email content creation
- `UpdateInventory()` - Inventory updates
- `LogTransaction()` - Transaction logging

## Comparison

### Before (OrderProcessorBefore.cs)
- **Lines**: ~100+ lines in one method
- **Responsibilities**: 11+ different concerns
- **Readability**: Low - requires reading entire method to understand flow
- **Testability**: Difficult - can only test the entire workflow

### After (OrderProcessorAfter.cs)
- **Lines**: Main method is ~15 lines, each helper is 5-15 lines
- **Responsibilities**: Each method has one clear responsibility
- **Readability**: High - method names describe what they do
- **Testability**: Easy - each method can be tested in isolation

## Rule of Thumb

**If you feel the need to add a comment explaining what a section of code does, extract it into a method with a descriptive name instead.**

Even 2-3 lines of code can be extracted if they represent a distinct concept.

## Recipe #2: Reduce Local Variables and Parameters

When extracting methods, local variables and parameters can interfere. Use these techniques first:

### Replace Temp with Query

**Files:** `ReplaceTempWithQueryBefore.cs` / `ReplaceTempWithQueryAfter.cs`

**Problem:** Temporary variables create dependencies that make extraction difficult.

**Solution:** Replace temp variables with query methods (getter methods). This eliminates parameter passing since each method can call other query methods directly.

**Example:**
- Before: `decimal basePrice = quantity * itemPrice;` (temp variable)
- After: `private decimal GetBasePrice() { return _quantity * _itemPrice; }` (query method)

### Introduce Parameter Object

**Files:** `IntroduceParameterObjectBefore.cs` / `IntroduceParameterObjectAfter.cs`

**Problem:** Too many related parameters make method signatures long and extraction awkward.

**Solution:** Group related parameters into cohesive objects.

**Example:**
- Before: `GenerateReport(firstName, lastName, email, phone, street, city, state, zip, ...)`
- After: `GenerateReport(CustomerInfo customer, Address address, ReportOptions options)`

### Preserve Whole Object

**Files:** `PreserveWholeObjectBefore.cs` / `PreserveWholeObjectAfter.cs`

**Problem:** Extracting individual fields from objects and passing them separately makes code fragile.

**Solution:** Pass the entire object instead of individual fields.

**Example:**
- Before: `SendAlert(temp.High, temp.Low, temp.Location, temp.Date)`
- After: `SendAlert(temperature)` (entire object)

**Benefits:**
- Shorter parameter lists
- More flexible when object changes
- Keeps related data together

## Recipe #3: Replace Method with Method Object

**Files:** `ReplaceMethodWithMethodObjectBefore.cs` / `ReplaceMethodWithMethodObjectAfter.cs`

When a method is too complex with many interdependent local variables, and the previous recipes don't help:

**Solution:** Transform the entire method into a dedicated class where:
- Local variables become fields of the class
- The method logic is split into multiple smaller methods within the class
- All methods can access the fields without parameter passing

**When to use:**
- Very complex calculations with 10+ local variables
- Variables have complex interdependencies
- Can't use Replace Temp with Query (calculations are expensive)
- Can't easily group parameters

**Example:** The `MortgageCalculation` class transforms a 70+ line method into a clean object with:
- Clear initialization
- Step-by-step calculation methods
- Easy-to-test individual components
- Better separation of concerns

## Running the Examples

All example classes are self-contained and can be instantiated to see the difference between the before and after approaches.
