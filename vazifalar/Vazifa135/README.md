# Vazifa 135. Tub sonlar navbati

**Video:** 16.1

Bir qatorda bo'sh joy bilan ajratilgan sonlar kiritiladi. Har biri uchun undan kichik nechta tub son borligini chiqaring. Savol chiqarmaydi.

Kiritilsa:

```
10 100 1000
```

Natija:

```
Hisob boshlandi
10: 4
100: 25
1000: 168
```

Shartlar:

1. `Tub.cs`: `public static class Tub`.
2. `public static Task<int> SanaAsync(int n)`: `n` dan kichik tub sonlar soni. 2 dan kichik `n` uchun 0.
3. Hisob ketayotganda dastur qotmaydi: metod javobni kutmasdan darrov qaytadi.
4. Katta sonda ham tez ishlasin: bo'luvchini `b * b <= i` gacha qidiring.

**Test nimani tekshiradi:** natijani 3 xil qatorda; `SanaAsync(3_000_000)` darrov qaytishini va javobi to'g'riligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa135
dotnet test --filter Vazifa135
```
