# Vazifa 54. Kitob o'zini tanishtiradi

**Video:** 8.5

Yangi tur yarating: `Kitob`. Dastur ikki qator o'qiydi: nomi va betlar soni. Kitobni ikki marta chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
O'tkan kunlar
400
```

Natija:

```
O'tkan kunlar, 400 bet
Javonda: O'tkan kunlar, 400 bet
```

Shartlar:

1. Yangi `Kitob.cs` fayl, ichida `public struct Kitob`.
2. Ichida `public string Nomi` va `public int Bet` (ikkalasi `{ get; set; }`).
3. Matn ko'rinishini `ToString` beradi: uni `override` qiling.
4. `Program.cs` da kitobning o'zini chiqaring, `Nomi` va `Bet` ni alohida yozmang.

**Test nimani tekshiradi:** natijani 3 xil kitobda; `ToString` ning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa54
dotnet test --filter Vazifa54
```
