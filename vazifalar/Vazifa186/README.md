# Vazifa 186. Dars sanalari va bayramlar

**Video:** 22.3-22.4

Guruh qaysi kunlari o'qishini bilamiz. Bayram kuni dars bo'lmaydi, lekin darslar soni kamaymaydi: keyingi kunga suriladi.

To'rt qator kiritiladi: boshlanish sanasi, hafta kunlari, darslar soni, bayramlar (bo'sh bo'lishi mumkin).

Kunlar: `Du`, `Se`, `Cho`, `Pay`, `Ju`, `Sha`, `Yak`.

Kiritilsa:

```
2027-03-05
Du Cho Ju
4
2027-03-08 2027-03-14
```

Natija:

```
2027-03-05 Ju
2027-03-10 Cho
2027-03-12 Ju
2027-03-15 Du
Bayram tufayli: 1
```

Shartlar:

1. Boshlanish sanasi dars kuniga to'g'ri kelsa, birinchi dars o'sha kuni.
2. Oxirgi qator: nechta dars bayramga to'g'ri kelib surilgan. Dars kuni bo'lmagan bayram sanalmaydi (14-mart yakshanba). Oxirgi darsdan keyingi bayram ham sanalmaydi.
3. Kunlar istalgan tartibda va takror yozilishi mumkin: `Ju Du Ju`.
4. Kunlar qatori bo'sh bo'lsa, faqat `Kamida bitta kun kerak` chiqadi.
5. Darslar soni 1 dan 500 gacha.

**Test nimani tekshiradi:** yil almashishini, 29-fevralni, yakshanbani, ketma-ket bayramlarni, bo'sh qatorlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa186
dotnet test --filter Vazifa186
```
