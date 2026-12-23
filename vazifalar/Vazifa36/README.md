# Vazifa 36. Math: doira, uchburchak, qutilar

**Video:** 3.16

Foydalanuvchi to'rtta son yozadi (har biri alohida qatorda): doira radiusi, uchburchakning ikki kateti va tuxumlar soni. Savol chiqarmaydi.

`5`, `3`, `4`, `47` yozilsa:

```
Yuza: 78.54
Uzunlik: 31.42
Gipotenuza: 5.00
Qutilar: 5
```

Shartlar:

1. Doira yuzi: PI × radius². Aylana uzunligi: 2 × PI × radius.
2. Gipotenuza: ikki katet kvadratlari yig'indisining ildizi.
3. Bitta qutiga 10 ta tuxum sig'adi. Hamma tuxumga nechta quti kerak? `Math.Ceiling` ishlating.
4. Birinchi uch javob nuqtadan keyin 2 ta raqam bilan (`F2`).
5. PI ni qo'lda yozmang: `Math.PI`.

Eslatma: radius va katetlar kasr bo'lishi mumkin (`2.5`), `double.Parse` ga `CultureInfo.InvariantCulture` bering. Kompyuteringiz tili boshqa bo'lsa, ekranda nuqta o'rnida vergul chiqishi mumkin, testga bu ta'sir qilmaydi.

O'ylab ko'ring: `47 / 10` deb yozsangiz, `Math.Ceiling` nega yordam bermaydi?

**Test nimani tekshiradi:** natijani 3 xil kirishda; kodda `Math.PI`, `Math.Sqrt` va `Math.Ceiling` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa36
dotnet test --filter Vazifa36
```
