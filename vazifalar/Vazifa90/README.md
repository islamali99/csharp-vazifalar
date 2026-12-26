# Vazifa 90. So'zlar hisobi

**Video:** 9.5

Dastur bitta qator o'qiydi: so'zlar, orasida bittadan bo'sh joy. Nechta so'z, jami nechta harf va so'zlarning teskari tartibini chiqaradi. Savol chiqarmaydi.

`olma anor nok` yozilsa:

```
Soni: 3
Harflar: 11
Teskari: nok anor olma
```

Shartlar:

1. Harflarni `foreach` bilan sanang. Bo'sh joylar sanalmaydi.
2. Teskari tartib uchun `for` ishlating: oxirgi indeksdan nolgacha. `Reverse` ishlatmang.
3. Kamida bitta so'z bo'ladi.

**Test nimani tekshiradi:** natijani 4 xil kiritishda; kodda `foreach` va kamayuvchi `for` borligini, `Reverse` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa90
dotnet test --filter Vazifa90
```
