# Vazifa 91. Eng kichigi va tartibi

**Video:** 9.6

Ikkita metod yozing. Dastur bitta qator butun sonlarni o'qiydi va ikkala metod natijasini chiqaradi. Savol chiqarmaydi.

`4 -2 7` yozilsa:

```
Eng kichik: -2
O'suvchi: yo'q
```

`1 3 3 8` yozilsa:

```
Eng kichik: 1
O'suvchi: ha
```

Shartlar:

1. Yangi `Sonlar.cs` fayl, ichida `public static class Sonlar`.
2. `public static int EngKichik(int[] a)`: eng kichik element. Tayyor `Min` ni ishlatmang, o'zingiz aylanib chiqing.
3. Massiv bo'sh bo'lsa, `EngKichik` `ArgumentException` beradi.
4. `public static bool Osuvchi(int[] a)`: har bir element oldingisidan kichik bo'lmasa, `true`. Teng qo'shnilar ham mumkin. Bo'sh va bitta elementli massiv o'suvchi hisoblanadi.
5. Dasturga kamida bitta son kiritiladi.

**Test nimani tekshiradi:** natijani 5 xil kiritishda; ikkala metodning o'zini, bo'sh massivda ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa91
dotnet test --filter Vazifa91
```
