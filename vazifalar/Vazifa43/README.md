# Vazifa 43. Ball va bonus

**Video:** 3.19

Foydalanuvchi ikki qator yozadi: avval ball, keyin bonus. Qator bo'sh yoki son emas bo'lsa, demak u hali qo'yilmagan. Savol chiqarmaydi.

`70` va bo'sh qator yozilsa:

```
Ball qo'yilgan: True
Bonus qo'yilgan: False
Jami: 70
```

Shartlar:

1. Ball va bonusni `int?` turida saqlang. Qo'yilmagan bo'lsa, ichida `null` tursin.
2. `0` ham ball: `0` yozilsa, `Ball qo'yilgan: True` chiqadi.
3. Jami uchun `??` ishlating: qo'yilmagani 0 hisoblanadi.

**Test nimani tekshiradi:** natijani 6 xil kiritishda; kodda `int?` va `??` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa43
dotnet test --filter Vazifa43
```
