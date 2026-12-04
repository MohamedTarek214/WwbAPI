\# What is a Tuple in C#?



A tuple is a lightweight data structure that groups multiple values

(possibly of different types) into a single object, without creating a class.



\## Example

```csharp

(string Name, int Count) dept = ("Networks", 3);

Console.WriteLine(dept.Name);   // Networks

Console.WriteLine(dept.Count);  // 3

```



\## Returning multiple values from a method

```csharp

static (int Min, int Max) GetRange(int\[] numbers)

{

&#x20;   return (numbers.Min(), numbers.Max());

}



var (min, max) = GetRange(new\[] { 4, 9, 1 });   // deconstruction

```



\## Key points

\- `ValueTuple` (`(int, string)`) is a \*\*value type\*\* (struct) and is mutable.

\- The old `System.Tuple<T1,T2>` is a \*\*reference type\*\* and immutable (`Item1`, `Item2`).

\- Elements can be named for readability.

\- Supports deconstruction and equality comparison.



\## Relation to Data Structures

A tuple is a \*\*fixed-size, ordered, heterogeneous\*\* collection:

\- Unlike `Array` / `List<T>`: elements can have different types, but the size is fixed.

\- Similar to a `struct` or a simple record: it groups related values, but with no

&#x20; custom type declaration.

\- Best for temporary grouping and returning several values from a method.

&#x20; For long-lived or public models, prefer a class or record.

