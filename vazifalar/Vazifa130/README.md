# Vazifa 130. Ikki to'garak

**Video:** 15.9

Birinchi qatorda futbol to'garagidagi ismlar, ikkinchi qatorda shaxmat to'garagidagi ismlar, bo'sh joy bilan ajratilgan. Bitta ism takror yozilgan bo'lishi mumkin. To'rt qator chiqaring: ikkalasiga boradiganlar, faqat futbolga boradiganlar, faqat bitta to'garakka boradiganlar soni va jami bolalar soni. Ismlar alifbo tartibida. Hech kim bo'lmasa, `yo'q`. Savol chiqarmaydi.

Kiritilsa:

```
Ali Vali Gani Ali
Gani Lola Ali
```

Natija:

```
Ikkalasi: Ali Gani
Faqat futbol: Vali
Bittasi: 2
Jami: 4
```

Shartlar:

1. `Togarak.cs`: `public static class Togarak`, ichida `public static HashSet<string> Ikkalasi(HashSet<string> a, HashSet<string> b)`.
2. `Ikkalasi` yangi to'plam qaytaradi, `a` va `b` o'zgarmaydi. Diqqat: `IntersectWith` o'zini o'zgartiradi.
3. Alifbo tartibi: `Order()`.

**Test nimani tekshiradi:** natijani 5 xil kirishda, umumiy bola yo'q va bitta ro'yxat bo'sh holatlar ham; `Ikkalasi` dan keyin berilgan to'plamlar o'zgarmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa130
dotnet test --filter Vazifa130
```
