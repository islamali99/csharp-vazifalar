# Vazifa 129. Sehrli kvadrat

**Video:** 15.8

Kvadrat jadval beriladi: qatorlari `;` bilan, sonlari bo'sh joy bilan ajratilgan. Hamma qatorlar, hamma ustunlar va ikkala diagonalning yig'indisi bir xil bo'lsa, `Sehrli: ` va shu yig'indini chiqaring. Aks holda `Sehrli emas`. Savol chiqarmaydi.

Kiritilsa:

```
2 7 6;9 5 1;4 3 8
```

Natija:

```
Sehrli: 15
```

Shartlar:

1. `Kvadrat.cs`: `public static class Kvadrat`, ichida `public static bool Sehrlimi(int[,] a)`.
2. Jadval kvadrat bo'lmasa, metod `false` qaytaradi, xato bermaydi.
3. Ikkinchi diagonal: `a[i, n - 1 - i]`.

**Test nimani tekshiradi:** 6 xil jadval, faqat bitta diagonali yoki bitta ustuni buzilgan holatlar ham; `Sehrlimi` ni kvadrat bo'lmagan jadvalda.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa129
dotnet test --filter Vazifa129
```
