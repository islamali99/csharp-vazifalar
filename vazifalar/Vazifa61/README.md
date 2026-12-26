# Vazifa 61. Hafta kuni

**Video:** 8.12

`Kun` enumini yarating (dushanbadan yakshanbagacha). Dastur kun nomini o'qiydi va ish kuni yoki dam olish kuni ekanini aytadi. Savol chiqarmaydi.

`juma` yozilsa:

```
Juma: ish kuni
```

`SHANBA` yozilsa:

```
Shanba: dam olish kuni
```

`50` yozilsa:

```
Bunday kun yo'q
```

Shartlar:

1. Yangi `Kun.cs` fayl, ichida `public enum Kun`: `Dushanba`, ..., `Yakshanba`.
2. Katta-kichik harf farq qilmasin.
3. Shanba va yakshanba dam olish kuni.
4. Bunday kun bo'lmasa, `50` kabi son yoki bo'sh qator kelsa ham: `Bunday kun yo'q`.

**Test nimani tekshiradi:** natijani 7 xil matnda; enumning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa61
dotnet test --filter Vazifa61
```
