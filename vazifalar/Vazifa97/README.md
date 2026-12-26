# Vazifa 97. Manzil yasash

**Video:** 11.13

Maqola sarlavhasidan sayt manzilining oxirgi qismini (slug) yasang.

Dastur bitta qator matn o'qiydi, savol chiqarmaydi.

`O'quvchilar bayrami, 2-qism!` yozilsa:

```
oquvchilar-bayrami-2-qism
```

Shartlar:

1. Yangi `Manzil.cs` fayl, ichida `public static class Manzil`.
2. `public static string Slug(string sarlavha)` manzilni qaytaradi.
3. Hamma harf kichik bo'ladi.
4. Faqat `a` dan `z` gacha harflar va `0` dan `9` gacha raqamlar qoladi.
5. Bo'sh joy va `-` bitta `-` ga aylanadi. Ketma-ket kelsa ham bitta `-` chiqadi.
6. Boshqa hamma belgi (tutuq belgisi, vergul, undov) tashlab yuboriladi: `o'quvchi` dan `oquvchi` chiqadi.
7. Javob `-` bilan boshlanmaydi va tugamaydi.

**Test nimani tekshiradi:** natijani 7 xil sarlavhada; metodning o'zini, bo'sh matnda ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa97
dotnet test --filter Vazifa97
```
