# Measuring typed property access

The benchmarks compare ordinary C# auto-properties, typed Flex descriptors and `ExpandoObject` members accessed through C# `dynamic`. The direct method is the baseline for each group, so both ratios in a group are relative to direct access.

Run the whole-row comparisons from the repository root.

```powershell
dotnet run -c Release --project .\benchmarks\PropertyFlex.Benchmarks -- --filter '*GetAll' '*SetAll' --job short --iterationCount 6 --iterationTime 250
```

Run all setter benchmarks for both layouts.

```powershell
dotnet run -c Release --project .\benchmarks\PropertyFlex.Benchmarks -- --filter '*PropertySetValueBenchmarks*' --job short --iterationCount 6 --iterationTime 250
```

Use `'*FivePropertySetValueBenchmarks*'` or `'*TenPropertySetValueBenchmarks*'` to select a layout. Use `'*PropertySetValueBenchmarks.*SetAll'` to measure only whole-row updates.

Run the five- and ten-property getter benchmarks together.

```powershell
dotnet run -c Release --project .\benchmarks\PropertyFlex.Benchmarks -- --filter '*FlexBatchBenchmarks*' '*TenPropertyBenchmarks*' --job short --iterationCount 6 --iterationTime 250
```

Use `--filter '*Expando*'` to isolate dynamic access. Include the whole suite to get ratios against the direct baseline.

## Typed reads and writes

The model builder supports five and ten properties. Registration order selects the generic field types. Each descriptor receives an ID at construction. Both getters and setters use that ID to look up a field offset in the row's shared offset array.

```csharp
// Use the descriptor registered for this row.
row.SetValue(age, 42);
int value = row.GetValue(age);
```

The registry calculates field offsets from a sample of the closed generic row type at construction. The row constructor verifies that the model type matches the registry.

## What the benchmarks measure

All three implementations use the same values and member order. Setup constructs the Expando objects and populates all five or ten members before running each benchmark method. This warms the dynamic call sites and measures steady-state updates of existing properties. Object creation, adding new members and first-time binding are outside the timings.

An Expando read uses the ordinary member syntax, for example `(int)row.Property1`. The cast produces the same result type as the other implementations. An Expando write uses `row.Property1 = values[i]`. The inputs remain strongly typed so any boxing during the write is included in BenchmarkDotNet's allocation column.

### Setters

`FivePropertySetValueBenchmarks` and `TenPropertySetValueBenchmarks` compare direct assignment, `Flex.SetValue<T>(property, value)` and dynamic member assignment. All three methods use the same typed input arrays. The tables report means for two different units.

| Category | One reported operation |
| --- | --- |
| Individual type | Write one field on one row |
| `All` | Update all five or ten fields on one row |

Each invocation visits 1,024 distinct rows. Two batches of precomputed values alternate so every write changes the previous value, including strings and booleans. Setup runs the individual setters and whole-row updates with both batches and checks every field in both layouts against the expected values. The timed loops include loading the inputs and storing the values. They exclude value creation, row construction and readback.

### Getters

`FlexBatchBenchmarks` and `TenPropertyBenchmarks` read 1,024 rows. Both cover `int`, `double`, `string`, `Guid` and `long`. The ten-property suite adds `float`, `bool`, `decimal`, `DateTime` and `short`. Setup checks the Flex and Expando results against the direct reads.

- In the five-property `int` group, `Direct`, `ByName` and `Expando` sum the first property. The existing `ByName` method passes a Flex descriptor and measures ID lookup.
- Other single-property methods copy one typed result per row into a preallocated array.
- `GetAll` reads every property into a typed value tuple stored in a preallocated array. One operation is a complete row, including the result store.

The separate `FlexBenchmarks` suite measures a single getter per invocation. Use the batched suites for comparisons because single direct reads can be indistinguishable from BenchmarkDotNet's empty-method overhead.

## Historical name lookup experiment

The earlier `NameLookupBenchmarks` suite is no longer part of the benchmark project. It compared a perfect hash table and a frozen dictionary using the same ordinal-ignore-case rules, value layout and precomputed sequence of 1,024 lowercased queries. The benchmark summed offsets without accessing row fields.

| Names | Key set | Perfect hash strategy |
| ---: | --- | --- |
| 5 | Property1 through Property5 | Final character, eight inline slots |
| 20 | Employee fields | Length and three varying ASCII characters |
| 100 | Region0Product0Amount through Region9Product9Amount | The two varying digits |
| 300 | Property1 through Property300 | Length and three varying ASCII characters |

### How the standalone perfect hash table is built

For up to eight names, the builder tries the low three bits of the final ASCII character. If all the names land in distinct slots, the dictionary stores the entries inline. This avoids loading a separate array and looking up a character position on each read. For example, `Property1` through `Property5` use this path. Every dictionary reserves these eight slots, including when it also needs an external table.

Other key sets use a power-of-two array with at least twice as many slots as keys. The builder first looks for a single distinguishing ASCII character at a common position. Otherwise it partitions names into buckets and selects a multiplier for each bucket, placing larger buckets first. It tries the name length and up to three varying ASCII characters counted from the end. If the selected characters cannot distinguish all names or the buckets cannot be placed, it hashes the entire name. Construction has bounded retries and throws `InvalidOperationException` if it cannot find a collision-free layout.

Perfect hashing guarantees distinct slots for registered names. An unknown name can still land on an occupied slot. Each lookup checks the stored name before returning its value. Identical string references match immediately. For separate strings of 8 to 16 UTF-16 code units, hardware-accelerated comparisons check the first and last eight code units, allowing ASCII letters to differ by case. Other lengths, differences that need Unicode handling and machines without vector support use `StringComparison.OrdinalIgnoreCase`.
