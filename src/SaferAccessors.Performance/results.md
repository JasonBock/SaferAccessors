## FieldUsage

| Method                             | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|----------------------------------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| GetAndSetFieldsViaReflection       | 27.1837 ns | 0.0957 ns | 0.0799 ns |  1.00 | 0.0069 |     120 B |        1.00 |
| GetAndSetFieldsViaCachedReflection | 20.5367 ns | 0.1710 ns | 0.1599 ns |  0.76 | 0.0069 |     120 B |        1.00 |
| GetAndSetFieldsViaUnsafeAccessors  |  0.7552 ns | 0.0043 ns | 0.0038 ns |  0.03 |      - |         - |        0.00 |

## MethodUsage

| Method                     | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|--------------------------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| ComputeViaReflection       | 17.5139 ns | 0.1606 ns | 0.1502 ns |  1.00 | 0.0046 |      80 B |        1.00 |
| ComputeViaCachedReflection | 11.9096 ns | 0.1033 ns | 0.0966 ns |  0.68 | 0.0046 |      80 B |        1.00 |
| ComputeViaUnsafeAccessors  |  0.7491 ns | 0.0071 ns | 0.0066 ns |  0.04 |      - |         - |        0.00 |

## PropertyUsage

| Method                                 | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| GetAndSetPropertiesViaReflection       | 34.7732 ns | 0.4492 ns | 0.4202 ns |  1.00 | 0.0069 |     120 B |        1.00 |
| GetAndSetPropertiesViaCachedReflection | 28.0689 ns | 0.1235 ns | 0.1095 ns |  0.81 | 0.0069 |     120 B |        1.00 |
| GetAndSetPropertiesViaUnsafeAccessors  |  0.7680 ns | 0.0038 ns | 0.0035 ns |  0.02 |      - |         - |        0.00 |

## ConstructorUsage

| Method                    | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|-------------------------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| CreateViaReflection       | 51.6488 ns | 0.8623 ns | 0.8066 ns |  1.00 | 0.0106 |     184 B |        1.00 |
| CreateViaCachedReflection | 10.0544 ns | 0.0609 ns | 0.0540 ns |  0.19 | 0.0032 |      56 B |        0.30 |
| CreateViaUnsafeAccessors  |  0.7545 ns | 0.0045 ns | 0.0042 ns |  0.01 |      - |         - |        0.00 |