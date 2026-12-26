# Vazifa 108. Obunachilar

**Video:** 13.2

Maktab e'lonlari uchta joyga boradi: SMS, Email, Telegram. Ularni ro'yxatga qo'shish va chiqarish mumkin. Dastur `tamom` gacha buyruqlarni o'qiydi. Savol chiqarmaydi.

- `qosh sms`: SMS ro'yxatga qo'shiladi. Xuddi shunday `email`, `telegram`.
- `ochir sms`: ro'yxatdan chiqadi.
- `elon Matn`: ro'yxatdagilarning hammasi qo'shilgan tartibida chiqaradi. Hech kim bo'lmasa, `Obunachi yo'q`.

Kiritilsa:

```
elon Salom
qosh sms
qosh telegram
elon Ertaga dars bor
ochir sms
elon Dars soat 9 da
tamom
```

Natija:

```
Obunachi yo'q
SMS: Ertaga dars bor
Telegram: Ertaga dars bor
Telegram: Dars soat 9 da
```

Shartlar:

1. `Xabarchi.cs`: `public delegate void Xabarchi(string matn);`
2. Obunachilar bitta `Xabarchi?` o'zgaruvchisida turadi, `+=` va `-=` bilan o'zgaradi. Ro'yxat (`List`) ishlatilmaydi.
3. Bitta joy ikki marta qo'shilmaydi, yo'q joy o'chirilmaydi: bunday buyruqlar berilmaydi.

**Test nimani tekshiradi:** natijani 3 xil suhbatda; `Xabarchi` delegate ekanini; `+=` va `-=` ishlatilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa108
dotnet test --filter Vazifa108
```
