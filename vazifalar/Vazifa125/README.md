# Vazifa 125. Eng yaqin do'kon

**Video:** 15.5

Birinchi qatorda sizning koordinatangiz. Keyin `tamom` gacha do'konlar: nomi, `|` belgisi, koordinatasi. Dastur eng yaqin do'konni va 1 kilometr ichida (1000 m ham kiradi) nechta do'kon borligini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
41.311081, 69.240562
Bozor|41.326418, 69.235359
Nonvoy|41.312500, 69.243000
Kitob|41.305000, 69.250000
tamom
```

Natija:

```
Eng yaqin: Nonvoy, 258 m
1 km ichida: 1
```

Do'kon bo'lmasa, faqat `Do'kon yo'q`.

Shartlar:

1. Vazifa124 dagi `Koordinata.cs` ni oling va `public double Masofa(Koordinata boshqa)` qo'shing. Javob metrda.
2. Haversine formulasi, Yer radiusi `const` va 6 371 000 metr.
3. Metr butun songa yaxlitlanadi (`:F0`).

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `Masofa` ni: o'zigacha 0, borish va qaytish teng, Toshkentdan Samarqandgacha taxminan 267 km, ekvatorning ikki cheti taxminan 20 015 km.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa125
dotnet test --filter Vazifa125
```
