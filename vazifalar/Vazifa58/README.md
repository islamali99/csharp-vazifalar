# Vazifa 58. Bir xil ma'lumot, ikki xil o'lcham

**Video:** 8.9

Ikkita struct yarating: `Keng` va `Ixcham`. Ichida bir xil uchta field: ikkita `bool` va bitta `long`. Faqat tartibi har xil. Dastur ikkalasining o'lchamini chiqaradi, hech narsa o'qimaydi.

Natija:

```
Keng: 24
Ixcham: 16
```

Shartlar:

1. `Keng.cs` va `Ixcham.cs`, ikkalasi `public struct`.
2. Tartibni o'zingiz toping: `Keng` 24 bayt, `Ixcham` 16 bayt bo'lsin.
3. O'lchamni `Unsafe.SizeOf` bilan oling, `24` va `16` ni qo'lda yozmang.

**Test nimani tekshiradi:** natijani; fieldlar bir xilligini va haqiqiy o'lchamlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa58
dotnet test --filter Vazifa58
```
