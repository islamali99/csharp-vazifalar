# Vazifa 83. Bankomat va PIN

**Video:** 10.4

Birinchi qatorda kartaning to'g'ri PIN kodi, keyingi qatorlarda odam kiritgan kodlar. Uch marta xato qilsa, karta bloklanadi. Savol chiqarmaydi.

Birinchi qator `4321`, keyin `1111` va `4321` yozilsa:

```
Noto'g'ri, yana 2 ta urinish
Xush kelibsiz
```

`4321`, keyin `1111`, `2222`, `3333` yozilsa:

```
Noto'g'ri, yana 2 ta urinish
Noto'g'ri, yana 1 ta urinish
Karta bloklandi
```

Shartlar:

1. PIN ni matn sifatida solishtiring: `0123` va `123` boshqa-boshqa kod.
2. To'g'ri kod kelganda sikldan `break` bilan chiqing.
3. Karta bloklangandan keyin kod so'ralmaydi.

**Test nimani tekshiradi:** birinchi, ikkinchi va uchinchi urinishda topishni, bloklanishni, bloklangandan keyin to'g'ri kod kelsa ham ochilmasligini, `0123` ni; kodda `break` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa83
dotnet test --filter Vazifa83
```
