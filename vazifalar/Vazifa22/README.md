# Vazifa 22. Matn baytlarda: UTF-8

**Video:** 3.13

Foydalanuvchi so'z yozadi. Dastur uning belgilari sonini, UTF-8 dagi baytlari sonini va baytlarning o'zini chiqaradi.

Foydalanuvchi `Salom` deb yozsa:

```
So'z kiriting:
Salom
Belgilar: 5
Baytlar: 5
Kodlar: 83 97 108 111 109
```

`Salom` ni foydalanuvchi yozadi, qolgan 4 qatorni dasturingiz chiqaradi.

Shartlar:

1. Baytlarni `Encoding.UTF8.GetBytes` bilan oling.
2. Kodlar bitta bo'sh joy bilan ajratilsin.

O'zingiz ham kirillcha so'z yozib ko'ring: belgilar va baytlar soni nega teng emas?

**Test nimani tekshiradi:** natijani lotincha, kirillcha so'z va `o‘` harfi bilan; kodda `GetBytes` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa22
dotnet test --filter Vazifa22
```
