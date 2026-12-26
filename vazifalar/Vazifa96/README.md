# Vazifa 96. Eng katta farq

**Video:** 9.9

Eng katta va eng kichik elementning farqini topadigan metod yozing. Metod noto'g'ri holatda jim turmaydi, xato beradi.

Dastur bitta qator butun sonlarni o'qiydi, savol chiqarmaydi.

`4 -2 7` yozilsa:

```
Farq: 9
```

Bo'sh qator kiritilsa:

```
Xato: massiv bo'sh
```

`2147483647 -1` yozilsa:

```
Xato: javob int ga sig'madi
```

Shartlar:

1. Yangi `Sonlar.cs` fayl, ichida `public static class Sonlar`.
2. `public static int Farq(int[] a)`: eng kattasidan eng kichigini ayiradi. Bitta elementda javob `0`.
3. Massiv `null` yoki bo'sh bo'lsa, `ArgumentException` beradi.
4. Javob `int` ga sig'masa, `OverflowException` beradi.
5. `Program.cs` shu ikkita xatoni ushlab, yuqoridagi matnlarni chiqaradi.

**Test nimani tekshiradi:** natijani 6 xil kiritishda; metodning o'zi ikkala holatda to'g'ri xato berishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa96
dotnet test --filter Vazifa96
```
