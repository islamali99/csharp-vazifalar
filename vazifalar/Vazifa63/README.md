# Vazifa 63. Har xil buyumlar

**Video:** 8.14

Dastur bitta qator o'qiydi va uni turiga aylantiradi: bo'sh qator `null`, son `int`, `true` yoki `false` `bool`, qolgani `string`. Keyin `Tavsif` nomli funksiya uni tasvirlaydi. Savol chiqarmaydi.

`42` yozilsa:

```
Son: 42
```

`-500` yozilsa:

```
Qarz: 500
```

`true` yozilsa:

```
Ha
```

`mandarin` yozilsa:

```
Matn: mandarin
```

Shartlar:

1. `string Tavsif(object? q)`: ichida bitta `switch` ifodasi. `case` ishlatilmaydi.
2. `null` bo'lsa: `Hech narsa`.
3. Manfiy son: `Qarz: 500` (minussiz). Qolgan sonlar: `Son: 42`.
4. `true` bo'lsa `Ha`, `false` bo'lsa `Yo'q`.
5. 10 ta belgidan uzun matn: `Uzun matn: 12 ta belgi`. Boshqasi: `Matn: mandarin`.
6. Qo'shimcha shartlarni `when` bilan yozing.

**Test nimani tekshiradi:** natijani 10 xil qatorda; `switch` ifodasi va `when` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa63
dotnet test --filter Vazifa63
```
