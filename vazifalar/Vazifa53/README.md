# Vazifa 53. To'g'ri to'rtburchak

**Video:** 8.4

Yangi tur yarating: `Tortburchak`. Dastur ikki qator o'qiydi: eni va bo'yi. Uchta to'rtburchak yaratib, yuzalarini chiqaradi: ikki tomonli, faqat eni bilan (kvadrat) va parametrsiz. Savol chiqarmaydi.

Kiritilsa:

```
3
4
```

Natija:

```
12
9
1
```

Shartlar:

1. Yangi `Tortburchak.cs` fayl, ichida `public struct Tortburchak`, `Eni` va `Boyi` propertylari.
2. Uchta konstruktor: `(int eni, int boyi)`, `(int tomon)` va parametrsiz (`1` ga `1`).
3. Qiymatlar faqat birinchi konstruktorda beriladi, qolgan ikkitasi uni `this(...)` bilan chaqiradi.
4. `public int Yuza()` metodi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; uchta konstruktorning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa53
dotnet test --filter Vazifa53
```
