# Vazifa 93. Cho'qqi

**Video:** 9.6

Ikkala qo'shnisidan ham katta element cho'qqi deyiladi. Chetdagi elementning bitta qo'shnisi bor, u faqat o'shandan katta bo'lishi kerak.

Dastur bitta qator sonlarni o'qiydi va chapdan birinchi cho'qqini chiqaradi. Savol chiqarmaydi.

`1 3 7 4 9` yozilsa:

```
Cho'qqi: 7, indeksi 2
```

`5 5 5` yozilsa:

```
Cho'qqi yo'q
```

Shartlar:

1. Teng qo'shni bo'lsa, element cho'qqi emas.
2. Bitta sonning qo'shnisi yo'q, u cho'qqi hisoblanadi.
3. Indeks noldan boshlanadi.
4. Kamida bitta son bo'ladi.

**Test nimani tekshiradi:** natijani 8 xil kiritishda: boshida, oxirida, bitta element, teng sonlar.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa93
dotnet test --filter Vazifa93
```
