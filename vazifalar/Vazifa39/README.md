# Vazifa 39. Ternary operator

**Video:** 5.5

Foydalanuvchi ikkita butun son yozadi (har biri alohida qatorda). Dastur uchta javob chiqaradi: birinchi son juftmi yoki toq, ikkalasidan kattasi va ular orasidagi farq. Savol chiqarmaydi.

`7` va `12` yozilsa:

```
Birinchi son: toq
Kattasi: 12
Farqi: 5
```

Shartlar:

1. Uchala javobda ham ternary operator (`shart ? a : b`) ishlating.
2. `if` va `Math` ishlatmang.
3. Farq manfiy bo'lmaydi: `12` va `7` da ham `5`.

O'ylab ko'ring: `-3 % 2` nechchi? Shuning uchun toqlikni `% 2 == 1` bilan tekshirsangiz, nima bo'ladi?

**Test nimani tekshiradi:** natijani 4 xil kirishda; kodda ternary borligini, `if` va `Math` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa39
dotnet test --filter Vazifa39
```
