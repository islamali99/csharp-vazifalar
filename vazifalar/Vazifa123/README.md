# Vazifa 123. Two Sum

**Video:** 15.3

Birinchi qatorda sonlar, ikkinchi qatorda maqsad. Yig'indisi maqsadga teng ikki sonning o'rnini (0 dan) chiqaring, kichigi oldin. Bunday juftlik bo'lmasa, `Topilmadi`. Bittadan ortiq javob bo'ladigan ro'yxat berilmaydi. Savol chiqarmaydi.

Kiritilsa:

```
2 7 11 15
9
```

Natija:

```
0 1
```

Shartlar:

1. `Juftlik.cs`: `public static class Juftlik`, ichida `public static (int, int)? Top(int[] sonlar, int maqsad)`. Topilmasa `null`.
2. Bitta elementni ikki marta olib bo'lmaydi: `3 2 4` va maqsad 6 da javob `1 2`.
3. Bitta sikl bilan. 100 000 ta son bir zumda tekshirilsin.

Yechimni [LeetCode](https://leetcode.com/problems/two-sum/) ga ham topshiring.

**Test nimani tekshiradi:** natijani 5 xil ro'yxatda; juftligi yo'q 100 000 ta sonda 2 soniyaga ulgurishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa123
dotnet test --filter Vazifa123
```
