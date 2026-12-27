# Vazifa 198. Telefon daftari

**Video:** 22.15

Bitta odamning telefon raqamlari kiritiladi, bo'sh qator kelguncha. Har kim o'zicha yozadi. Har qatorga bitta javob chiqaring, oxirida daftarni ko'rsating.

Kiritilsa:

```
+998 90 123 45 67
90-123-45-67
12345
(91) 000 11 22
```

Natija:

```
saqlandi: +998 90 123 45 67
bor edi: +998 90 123 45 67
telefon emas: 12345
saqlandi: +998 91 000 11 22
Daftar: +998901234567, +998910001122
```

Shartlar:

1. Matndan faqat `0` dan `9` gacha raqamlar olinadi, qolgan belgilar tashlanadi.
2. 9 ta raqam bo'lsa, oldiga `998` qo'shiladi. 12 ta bo'lsa, `998` dan boshlanishi shart. Boshqasi: `telefon emas: ` va kiritilgan matnning o'zi.
3. Daftarda bor raqam qayta kelsa: `bor edi: ` va chiroyli ko'rinishi.
4. Daftarga ko'pi bilan 3 ta raqam sig'adi. To'rtinchi yangi raqamga: `joy yo'q: ` va chiroyli ko'rinishi.
5. Oxirgi qator: `Daftar: ` va saqlangan raqamlar bo'shliqsiz ko'rinishda, vergul va bo'shliq bilan. Hech narsa saqlanmagan bo'lsa: `Daftar: bo'sh`.

**Test nimani tekshiradi:** turli yozuvlarni, qisqa va uzun matnni, boshqa alifbo raqamlarini, to'lgan daftarda takroriy raqamni, bo'sh daftarni.

O'ylab ko'ring: daftar to'lgan, lekin kelgan raqam unda allaqachon bor. Qaysi javob to'g'ri va tekshiruvlar qaysi tartibda turishi kerak?

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa198
dotnet test --filter Vazifa198
```
