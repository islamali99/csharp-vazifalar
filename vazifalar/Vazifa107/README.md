# Vazifa 107. Kalkulyator

**Video:** 13.1

Dastur `tamom` gacha misollarni o'qiydi va javobini chiqaradi. Har qatorda son, amal, son bor. Savol chiqarmaydi.

Kiritilsa:

```
3 + 4
10 - 25
6 * 7
tamom
```

Natija:

```
7
-15
42
```

Shartlar:

1. `Amal.cs`: `public delegate int Amal(int a, int b);`
2. `Amallar.cs`: `public static class Amallar`, ichida `Qosh`, `Ayir`, `Kopaytir` metodlari: ikkita `int` oladi, `int` qaytaradi.
3. Shu classda `public static Amal Tanla(string belgi)`: `+`, `-` yoki `*` ga mos metodning o'zini qaytaradi, hisoblamaydi.
4. `Program.cs` avval `Tanla` dan amalni oladi, keyin uni chaqiradi.

**Test nimani tekshiradi:** natijani 3 xil misollar ro'yxatida; `Amal` delegate ekanini; `Tanla` to'g'ri metodni qaytarishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa107
dotnet test --filter Vazifa107
```
