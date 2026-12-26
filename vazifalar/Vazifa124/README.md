# Vazifa 124. Koordinata

**Video:** 15.4

Dastur `tamom` gacha koordinatalarni o'qiydi: kenglik, vergul, uzunlik. Savol chiqarmaydi.

Kiritilsa:

```
41.311081, 69.240562
-33.86,151.2
95, 10
salom
tamom
```

Natija:

```
shimol 41.311081, sharq 69.240562
janub 33.86, sharq 151.2
Chegaradan chiqdi
Xato yozilgan
```

Manfiy kenglik janub, manfiy uzunlik g'arb. Nol shimol va sharqqa kiradi.

Shartlar:

1. `Koordinata.cs`: `public readonly record struct Koordinata(double Kenglik, double Uzunlik)`.
2. Kenglik -90 dan 90 gacha, uzunlik -180 dan 180 gacha (chegaralar ham mumkin). Aks holda `ArgumentOutOfRangeException`. Tekshiruv `new` da ham, `with` da ham ishlasin.
3. `public static Koordinata Oqi(string matn)`. Aniq ikkita son bo'lmasa `FormatException`.
4. Dastur o'zbekcha, ruscha va inglizcha kompyuterda bir xil o'qisin: `CultureInfo.InvariantCulture`.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `new` va `with` dagi tekshiruvni; `Oqi` ni o'zbekcha sozlamada.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa124
dotnet test --filter Vazifa124
```
