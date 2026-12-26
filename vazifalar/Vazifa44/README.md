# Vazifa 44. Chegirma

**Video:** 7.1

Do'konda 200 000 so'm va undan katta xaridga 10% chegirma bor. Dastur xarid summasini (butun son) o'qiydi. Savol chiqarmaydi.

`200000` yozilsa:

```
Chegirma: 20000
To'lov: 180000
```

`199999` yozilsa:

```
Chegirma yo'q
To'lov: 199999
```

Shartlar:

1. Chegirma: summaning 10 foizi, butun son (`summa / 10`).
2. `if` va `else` ishlating. Ternary (`? :`) ishlatilmaydi.
3. Bitta qator bo'lsa ham `{ }` qo'ying.

**Test nimani tekshiradi:** natijani 5 xil summada, chegarada ham; kodda `if` va `else` borligini, ternary yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa44
dotnet test --filter Vazifa44
```
