# Vazifa 35. Kasr aniqligi

**Video:** 3.15

Foydalanuvchi ikkita kasr son yozadi (har biri alohida qatorda, nuqta bilan). Dastur ularni avval `double`, keyin `decimal` turida qo'shadi. Savol chiqarmaydi.

`0.1` va `0.2` yozilsa:

```
double: 0.30000000000000004
decimal: 0.3
```

Son emas narsa yozilsa (masalan `abc`), bitta qator:

```
Xato kiritildi
```

Shartlar:

1. `TryParse` ishlating va unga `CultureInfo.InvariantCulture` bering: `double.TryParse(matn, CultureInfo.InvariantCulture, out double son)`.
2. Natijani ham shu bilan chiqaring: `yigindi.ToString(CultureInfo.InvariantCulture)`. Shunda ekranda har doim nuqta bo'ladi.
3. `decimal` yig'indini `double` dan aylantirib olmang, matnning o'zidan oling.

O'ylab ko'ring: `0.5` va `0.25` da ikkala javob nega bir xil?

**Test nimani tekshiradi:** natijani 4 xil kirishda va kodda `InvariantCulture` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa35
dotnet test --filter Vazifa35
```
