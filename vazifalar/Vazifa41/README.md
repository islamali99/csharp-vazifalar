# Vazifa 41. Operatorlar: bankomat

**Video:** 3.17

Foydalanuvchi bitta summa yozadi (so'mda, manfiy bo'lmagan butun son). Bankomat uni eng yirik kupyuradan boshlab beradi: 100 000, 50 000 va 10 000. Savol chiqarmaydi.

`285000` yozilsa:

```
100000 dan: 2
50000 dan: 1
10000 dan: 3
Qoldi: 5000
```

Shartlar:

1. Faqat `/` va `%` (yoki `%=`) bilan hisoblang. `if` va sikl kerak emas.
2. Summa 2 milliarddan katta bo'lishi mumkin: turini o'ylab tanlang.

O'ylab ko'ring: qatorlar o'rnini almashtirib, avval 10 000 likni hisoblasangiz, nima bo'ladi?

**Test nimani tekshiradi:** natijani 4 xil summada; kodda `%` borligini, `if` va sikl yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa41
dotnet test --filter Vazifa41
```
