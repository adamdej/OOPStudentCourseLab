\# OOP Student Course Management System



\## Project Overview

A console-based Student Course Management System built in C# (.NET 8) 

demonstrating the core principles of Object-Oriented Programming (OOP).



\## OOP Concepts Demonstrated



| Concept | Description | Where Used |

|---|---|---|

| \*\*Encapsulation\*\* | Protecting data with private fields and public properties | `Person.cs` |

| \*\*Inheritance\*\* | Child classes inheriting from a parent class | `Student`, `Instructor` inheriting from `Person` |

| \*\*Method Overriding\*\* | Redefining a parent method in a child class | `DisplayDetails()` in each class |

| \*\*Polymorphism\*\* | Same method call, different behaviour per object | `List<Person>` loop in `Program.cs` |

| \*\*Composition\*\* | One class containing another as a property | `Course` containing an `Instructor` object |

| \*\*Abstraction\*\* | Hiding implementation details behind methods | `Enrol()`, `DisplayDetails()` |



\## Classes



\### Person (Base Class)

\- Name and Email properties with validation

\- Virtual `DisplayDetails()` method

\- Base constructor



\### Student (inherits from Person)

\- StudentId

\- List of enrolled courses

\- `Enrol()` method with duplicate prevention

\- Overrides `DisplayDetails()`



\### FullTimeStudent (inherits from Student)

\- StudyMode property (default: Full-Time)

\- Overrides `DisplayDetails()`



\### PartTimeStudent (inherits from Student)

\- HoursPerWeek property

\- Overrides `DisplayDetails()`



\### Instructor (inherits from Person)

\- InstructorId

\- Specialism property

\- Overrides `DisplayDetails()`



\### Course

\- CourseId, CourseName, CourseLevel, CourseDuration

\- Contains an Instructor object

\- `DisplayCourseDetails()` method



\## Features

\- Create students, instructors and courses

\- Enrol students on courses with duplicate prevention

\- Display details for each object type

\- Demonstrate polymorphism through a shared `List<Person>`

\- Course duration and level tracking



\## How to Run



```bash

cd OOPStudentCourseLab

dotnet run

```



\## Technologies Used

\- C# (.NET 8)

\- Git / GitHub for version control



\## Project Structure

