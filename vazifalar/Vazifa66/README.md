# Vazifa 66. Talaba kartasi

**Video:** 8.17

O'zgarmas `Talaba` turini yarating. Dastur besh qator o'qiydi: ism, tug'ilgan sana, bugungi sana, ball va qayta topshirgandagi ball. Avval eski kartani, keyin yangisini, keyin yana eskisini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
Ali
2010-12-30
2026-12-26
65
100
```

Natija:

```
Ali, 15 yosh, 65 ball, D
Ali, 15 yosh, 100 ball, A
Ali, 15 yosh, 65 ball, D
```

Shartlar:

1. `Talaba.cs`: `public enum Baho` (`A, B, C, D, F`) va `public readonly struct Talaba(string ism, DateOnly tugilgan, int ball)`.
2. `Ism`, `Tugilgan`, `Ball` propertylari `init` bilan. `public Baho Baho` balldan hisoblanadi: 90 dan `A`, 80 dan `B`, 70 dan `C`, 60 dan `D`, qolgani `F`.
3. `public int Yosh(DateOnly bugun)`: to'liq yoshi. Tug'ilgan kuni hali kelmagan bo'lsa, bittaga kam.
4. Yangi kartani `with` bilan oling.
5. Sanani shunday o'qing: `DateOnly.Parse(Console.ReadLine() ?? "")`.

**Test nimani tekshiradi:** natijani 4 xil talabada, tug'ilgan kunning o'zida ham; tur va `with` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa66
dotnet test --filter Vazifa66
```
