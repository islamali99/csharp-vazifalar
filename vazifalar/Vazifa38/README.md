# Vazifa 38. Alohida klass: xavfsiz ko'paytirish

**Video:** 6.9

Foydalanuvchi ikkita butun son yozadi (har biri alohida qatorda). Dastur ko'paytmasini chiqaradi, `int` ga sig'masa `Sig'madi` deydi. Savol chiqarmaydi.

`6` va `7` yozilsa:

```
42
```

`100000` va `100000` yozilsa:

```
Sig'madi
```

Shartlar:

1. Yangi `Hisob.cs` fayl yarating, ichida `public class Hisob`.
2. Klassda shu metod bo'lsin: `public bool TryKopaytir(int a, int b, out int natija)`. Sig'sa `true` va ko'paytma, sig'masa `false` va `0`.
3. `Program.cs` da obyekt yaratib, shu metodni ishlating.

O'ylab ko'ring: videodagi `-1` usulidan bu nimasi bilan yaxshi?

**Test nimani tekshiradi:** natijani 5 xil kirishda va `Hisob` klassidagi metodning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa38
dotnet test --filter Vazifa38
```
