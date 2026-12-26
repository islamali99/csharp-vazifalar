# Vazifa 49. Xavfsiz bo'lish

**Video:** 7.6

Dastur ikki qator o'qiydi: bo'linuvchi va bo'luvchi (butun sonlar). Xato bo'lsa ham dastur to'xtab qolmaydi. Savol chiqarmaydi.

Kiritilsa:

```
17
5
```

Natija:

```
Natija: 3
Tugadi
```

Kiritilsa:

```
17
0
```

Natija:

```
Nolga bo'lib bo'lmaydi
Tugadi
```

Kiritilsa:

```
salom
5
```

Natija:

```
Bu son emas
Tugadi
```

Kiritilsa:

```
3000000000
5
```

Natija:

```
Son juda katta
Tugadi
```

Shartlar:

1. `int.Parse` va `try / catch` ishlating. `TryParse` ishlatilmaydi.
2. Har xatoga alohida `catch`: `FormatException`, `OverflowException`, `DivideByZeroException`.
3. `Tugadi` har doim chiqadi.

**Test nimani tekshiradi:** natijani 6 xil kiritishda; kodda uchta aniq `catch` borligini, `TryParse` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa49
dotnet test --filter Vazifa49
```
