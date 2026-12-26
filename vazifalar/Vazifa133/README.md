# Vazifa 133. Harorat kundaligi

**Video:** 8.27

Bir qatorda kunlik haroratlar vergul bilan yozilgan. Ba'zi joylari buzilgan: son o'rnida so'z yoki bo'sh joy turibdi, ular tashlab ketiladi. Nechta o'lchov borligini, eng issig'ini va eng sovug'ini chiqaring. Savol chiqarmaydi.

Kiritilsa:

```
-5, buzuq, -2,, -9
```

Natija:

```
O'lchovlar: 3
Eng issig'i: -2
Eng sovug'i: -9
```

Bitta ham son bo'lmasa, masalan `buzuq`:

```
O'lchovlar: 0
Eng issig'i: yo'q
Eng sovug'i: yo'q
```

Shartlar:

1. `Haroratlar.cs`: `public static class Haroratlar`, ichida uchta extension metod.
2. `public static int Sonlar(this string? matn, out int[] sonlar)`: sonlar nechtaligini qaytaradi. `matn` `null` bo'lsa, `0` va bo'sh massiv.
3. `public static int? EngKattasi(this int[]? sonlar)` va `public static int? EngKichigi(this int[]? sonlar)`: massiv `null` yoki bo'sh bo'lsa, `null`.
4. Berilgan massiv o'zgarmaydi.
5. `Program.cs` da metodlar nuqta bilan chaqiriladi.

**Test nimani tekshiradi:** natijani 5 xil qatorda, hech narsa kiritilmagan holat ham; uchala metodni alohida, `null` va bo'sh massiv bilan ham; metodlar rostdan extension ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa133
dotnet test --filter Vazifa133
```
