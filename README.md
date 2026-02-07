# Refactoring Course - C#

## About the Course

Welcome to our interactive course on Refactoring!

The main goal of this course is to illustrate the difference between dirty and clean code, and teach you how to convert one into another. We will start by learning the different code smells—examples of how you shouldn't write and structure the code. Then we will go over a broad range of refactoring techniques and learn how to apply them to improve ugly code.

The course consists of short chapters that you will unlock one after another. You can always return and revisit previous chapters. If you need any help, just post a question on our forum.

Good luck and Godspeed! Enjoy the course!

## Code Smells

Code smells are key signs that refactoring is necessary. In the process of refactoring, we get rid of smells, enabling further development of the application with equal or greater speed.

The lack of regular refactoring can lead to a complete paralysis of a project over time, wasting a few years of development and requiring you to spend several more years to rewrite it from scratch.

Therefore, it is necessary to get rid of code smells while they are still small.

### Categories of Code Smells

#### 1. Bloaters

Bloaters are code, methods and classes that have increased to such gargantuan proportions that they are hard to work with. Usually these smells do not crop up right away, rather they accumulate over time as the program evolves (and especially when nobody makes an effort to eradicate them).

**Common Bloater Types:**
- Long Method
- Large Class
- Primitive Obsession
- Long Parameter List
- Data Clumps

##### Long Method

A method contains too many lines of code. Generally, any method longer than ten lines should make you start asking questions.

**Reasons for the Problem:**

Like the Hotel California, something is always being added to a method but nothing is ever taken out. Since it's easier to write code than to read it, this "smell" remains unnoticed until the method turns into an ugly, oversized beast.

Mentally, it's often harder to create a new method than to add to an existing one: "But it's just two lines, there's no use in creating a whole method just for that..." Which means that another line is added and then yet another, giving birth to a tangle of spaghetti code.

**Treatment:**

As a rule of thumb, if you feel the need to comment on something inside a method, you should take this code and put it in a new method. Even a single line can and should be split off into a separate method, if it requires explanations. And if the method has a descriptive name, nobody will need to look at the code to see what it does.

**Refactoring Techniques:**

**Recipe #1: Extract Method**
- To reduce the length of a method body, use Extract Method.

**Recipe #2: Reduce Local Variables and Parameters Before Extracting**
- If local variables and parameters interfere with extracting a method, use:
  - **Replace Temp with Query** - Replace temporary variables with method calls
  - **Introduce Parameter Object** - Group related parameters into an object
  - **Preserve Whole Object** - Pass entire object instead of individual fields

**Recipe #3: Replace Method with Method Object**
- If none of the previous recipes help, try moving the entire method to a separate object
- Transform the method into a separate class so that local variables become fields of the class
- Then you can split the method into several methods within the same class
- This is particularly useful for very complex methods with many local variables and interdependencies

#### 2. Object-Orientation Abusers

These smells are incomplete or incorrect application of object-oriented programming principles.

#### 3. Change Preventers

These smells mean that if you need to change something in one place in your code, you have to make many changes in other places too.

#### 4. Dispensables

A dispensable is something pointless and unneeded whose absence would make the code cleaner, more efficient and easier to understand.

#### 5. Couplers

Couplers represent excessive coupling between classes or show what happens if coupling is replaced by excessive delegation.

## Working Methodology

This course uses **C#** as the primary programming language. Each code smell example will be implemented as a **separate C# class file** to maintain organization and clarity.

### Project Organization

- Each code smell example = One C# class file
- Clear naming conventions for easy identification
- Before and After versions to demonstrate refactoring
- Practical, real-world scenarios in C#

## Course Structure

The course is organized into chapters that progressively build your understanding of:

1. **Code Smells** - Identifying problematic patterns in code
2. **Refactoring Techniques** - Methods to improve code structure
3. **Practical Application** - Converting dirty code into clean code

## Goals

- Learn to identify code smells
- Understand various refactoring techniques
- Practice transforming problematic code into maintainable, clean code
- Prevent code paralysis through regular refactoring

## Resources

- Course chapters (unlocked progressively)
- Forum for questions and support
- Practical examples and exercises

---

## Quick Reference Prompt

Use this prompt in future conversations to get context about this project:

```
Check the README.md file in this repository to understand the project context and methodology we're following for the refactoring course.
```

---

*This repository contains exercises and examples for learning refactoring techniques in C#.*
