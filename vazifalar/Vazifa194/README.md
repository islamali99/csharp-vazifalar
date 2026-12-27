# Vazifa 194. Kutish jadvali

**Video:** 23.2

Server yiqildi, dastur qayta urinadi. Har safar oldingisidan ikki barobar ko'p kutadi, lekin chegaradan oshmaydi. Uchta son kiritiladi: birinchi kutish, urinishlar soni, chegara. Vaqtlar soniyada.

Kiritilsa:

```
2
6
30
```

Natija:

```
Kutishlar: 2, 4, 8, 16, 30, 30
Jami: 90
```

Shartlar:

1. Har kutish oldingisidan ikki barobar ko'p.
2. Chegaradan katta bo'lsa, chegaraning o'zi olinadi. Birinchi kutish ham.
3. Urinishlar soni `0` bo'lsa: `Kutishlar: yo'q` va `Jami: 0`.
4. Sonlar manfiy emas. Birinchi kutish va chegara `1` dan `1000000` gacha, urinishlar soni `100` gacha.

**Test nimani tekshiradi:** chegarani, nol urinishni, 100 ta urinishni. Ikki barobar oshib borgan son `int` ga sig'may qolishi mumkin, o'ylab ko'ring.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa194
dotnet test --filter Vazifa194
```
