# Measuring typed property access

Run the Release benchmarks from the repository root.

```powershell
dotnet run -c Release --project .\benchmarks\PropertyFlex.Benchmarks -- --filter '*TenPropertyBenchmarks*' --job short --iterationCount 6 --iterationTime 250
```

## Typed reads and writes

The model builder supports five and ten properties. Registration order selects the generic field types. Both registry builders currently look up field offsets by property ID. Use a distinct nonnegative ID for each property and access rows with the matching registered descriptors. The current ID lookup does not check the field type or name.

```csharp
// Use the descriptor registered for this row.
row.SetValue(age, 42);
int value = row.GetValue(age);
```

The registry calculates field offsets from a sample of the closed generic row type at construction. The row constructor verifies that the model type matches the registry.

## What the benchmarks measure

`TenPropertyBenchmarks` compares ordinary auto-properties with `Flex.GetValue<T>(property)` on 1,024 ten-property rows. Each of `int`, `double`, `string`, `Guid`, `long`, `float`, `bool`, `decimal`, `DateTime` and `short` has its own direct baseline. Setup verifies every result against the corresponding direct read.

Each operation includes the loop, one property read and a store into a preallocated array of the property type. This consumes the entire value, including both halves of a `Guid` or `decimal`. A `string` read copies the reference. Compare the two methods within each type because the cost of the store varies.

`FlexBatchBenchmarks` sums the first integer property across 1,024 five-property objects. Its existing `ByName` method passes a descriptor and therefore also measures the current ID lookup.

`NameLookupBenchmarks` isolates lookup using the same ordinal-ignore-case rules and value layout for the perfect hash table and the frozen dictionary. Both receive the same precomputed sequence of 1,024 lowercased queries. The benchmark sums offsets without accessing row fields. The sizes exercise different key shapes.

| Names | Key set | Perfect hash strategy |
| ---: | --- | --- |
| 5 | Property1 through Property5 | Final character, eight inline slots |
| 20 | Employee fields | Length and three varying ASCII characters |
| 100 | Region0Product0Amount through Region9Product9Amount | The two varying digits |
| 300 | Property1 through Property300 | Length and three varying ASCII characters |

The tables, query strings and rows are created during setup. The original `FlexBenchmarks` suite times individual getters, where direct reads can be indistinguishable from BenchmarkDotNet's empty-method overhead.

## How the standalone perfect hash table is built

For up to eight names, the builder tries the low three bits of the final ASCII character. If all the names land in distinct slots, the dictionary stores the entries inline. This avoids loading a separate array and looking up a character position on each read. For example, `Property1` through `Property5` use this path. Every dictionary reserves these eight slots, including when it also needs an external table.

Other key sets use a power-of-two array with at least twice as many slots as keys. The builder first looks for a single distinguishing ASCII character at a common position. Otherwise it partitions names into buckets and selects a multiplier for each bucket, placing larger buckets first. It tries the name length and up to three varying ASCII characters counted from the end. If the selected characters cannot distinguish all names or the buckets cannot be placed, it hashes the entire name. Construction has bounded retries and throws `InvalidOperationException` if it cannot find a collision-free layout.

Perfect hashing guarantees distinct slots for registered names. An unknown name can still land on an occupied slot. Each lookup checks the stored name before returning its value. Identical string references match immediately. For separate strings of 8 to 16 UTF-16 code units, hardware-accelerated comparisons check the first and last eight code units, allowing ASCII letters to differ by case. Other lengths, differences that need Unicode handling and machines without vector support use `StringComparison.OrdinalIgnoreCase`.
