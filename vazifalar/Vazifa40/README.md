# Vazifa 40. Rasmiy ism

**Video:** 6.10

Foydalanuvchi uchta narsa yozadi (har biri alohida qatorda): ism, familiya va `erkak` yoki `ayol`. Dastur rasmiy ko'rinishini chiqaradi. Savol chiqarmaydi.

`aLI`, `VALIYEV`, `erkak` yozilsa:

```
Janob Ali Valiyev
```

`zuhra`, `karimova`, `ayol` yozilsa:

```
Xonim Zuhra Karimova
```

Shartlar:

1. Birinchi harf katta, qolgani kichik. Buni bitta funksiyaga yozib, ikki marta ishlating.
2. Ism yoki familiyaning boshi va oxiridagi bo'sh joylarni olib tashlang (`Trim`).
3. Ism yoki familiya bo'sh bo'lsa, faqat `Ism yoki familiya yozilmagan` chiqsin.
4. `Janob` yoki `Xonim` ni ternary bilan tanlang.

**Test nimani tekshiradi:** natijani 6 xil kirishda va kodda ternary borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa40
dotnet test --filter Vazifa40
```
