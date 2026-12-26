# Vazifa 118. Kompyuterning yurishi

**Video:** 14.7

Kompyuter yurishidan oldin bo'sh kataklarni topadi. Doska 3 qatorda beriladi, har qatorda bo'sh joy bilan 3 ta son: `0` bo'sh, `1` X, `2` O. Savol chiqarmaydi.

Dastur bo'sh kataklarning qator va ustun raqamini (0 dan) yuqoridan pastga, chapdan o'ngga chiqaradi, oxirida sonini.

Kiritilsa:

```
1 0 2
2 1 1
0 1 2
```

Natija:

```
0 1
2 0
Jami: 2
```

Shartlar:

1. `Kompyuter.cs`: `public static class Kompyuter`.
2. `public static List<(int Qator, int Ustun)> Boshlar(int[][] d)`: bo'sh kataklar, tartib bilan.
3. `public static (int Qator, int Ustun) Tanla(int[][] d)`: bo'shlaridan bittasini tasodifiy tanlaydi. Doskani o'zgartirmaydi. `Program.cs` uni chaqirmaydi, test chaqiradi.

**Test nimani tekshiradi:** natijani 3 xil doskada; `Tanla` 300 marta chaqirilganda faqat bo'sh katak berishini va har bir bo'sh katak kamida bir marta chiqishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa118
dotnet test --filter Vazifa118
```
