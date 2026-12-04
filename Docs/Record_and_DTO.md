\# What is a record in C#?



`record` is a reference type (introduced in C# 9) designed to hold \*\*immutable data\*\*.

It gives you value-based equality, a built-in `ToString()`, and the `with` expression

for non-destructive copying, with very little code.



\## Example

```csharp

public record DepartmentDto(string DepartmentName, int NumberOfCourses);

```



This one line gives us:

\- A constructor with the two parameters.

\- Init-only properties (immutable).

\- Value-based `Equals` / `GetHashCode`.

\- A readable `ToString()`.



\## Class vs Record

| | class | record |

|---|---|---|

| Equality | By reference | By values |

| Mutability | Mutable by default | Immutable by default |

| Boilerplate | More code | One line |

| `with` expression | No | Yes |



\## Relation to DTO

A DTO (Data Transfer Object) is an object that only carries data between layers

(for example from the API to the client) and has no business logic.

Since a DTO should just hold data and usually should not change after creation,

`record` is a perfect fit for it: short syntax, immutability, and value equality.



In this project the DTO was written as a class:

```csharp

public class DepartmentDto { ... }

```

and it can be written as a record instead:

```csharp

public record DepartmentDto(string? DepartmentName, int NumberOfCourses);

```

