# Vazifa 110. Yig'indi va takrorlash

**Video:** 13.4

Ikkita umumiy metod yozasiz: biri 1 dan `n` gacha yig'adi, ikkinchisi 1 dan `n` gacha biror ishni takrorlaydi. Nima yig'ish va nima qilishni chaqirgan odam aytadi. Dastur bitta son o'qiydi. Savol chiqarmaydi.

Kiritilsa:

```
4
```

Natija:

```
Sonlar: 10
Kvadratlar: 30
Juftlar: 6
*
**
***
****
```

`Juftlar` faqat juft sonlarning yig'indisi. Oxirida `n` qator yulduzcha.

Shartlar:

1. `Sikl.cs`: `public static class Sikl`.
2. `public static int Yigindi(int n, Func<int, int> qoida)`: har son uchun `qoida` ni chaqiradi va natijalarini qo'shadi.
3. `public static void Takrorla(int n, Action<int> ish)`: har son uchun `ish` ni chaqiradi.
4. Uchala yig'indi ham `Yigindi` bilan, yulduzchalar `Takrorla` bilan chiqadi. O'z delegate ingiz yozilmaydi.

**Test nimani tekshiradi:** natijani 3 xil sonda; ikkala metodni boshqa qoida bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa110
dotnet test --filter Vazifa110
```
