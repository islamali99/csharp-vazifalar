# Vazifa 18. Parse va TryParse

**Video:** 3.9

Dastur foydalanuvchidan mahsulot narxi va sonini so'raydi, keyin jami summani hisoblaydi.

Foydalanuvchi `12000` va `3` deb yozsa, ekranda shunday bo'lsin:

```
Narxni kiriting:
12000
Sonini kiriting:
3
Narx to'g'ri: True
Soni to'g'ri: True
Jami: 36000
```

`12000` va `3` ni foydalanuvchi yozadi, qolgan 5 qatorni dasturingiz chiqaradi.

Foydalanuvchi son o'rniga `uch` deb yozsa, dastur to'xtab qolmasligi kerak:

```
Narxni kiriting:
12000
Sonini kiriting:
uch
Narx to'g'ri: True
Soni to'g'ri: False
Jami: 0
```

Shartlar:

1. Ikkala savolni `Console.WriteLine` bilan chiqaring (javob keyingi qatorda yoziladi).
2. Javoblarni `Console.ReadLine` bilan o'qing.
3. Narxni `long.TryParse` bilan `narx` o'zgaruvchisiga, sonini `int.TryParse` bilan `soni` o'zgaruvchisiga aylantiring.
4. `TryParse` qaytargan `bool` javoblarni ham o'zgaruvchilarga saqlang va ekranga chiqaring.
5. Jami = narx * soni.

**Test nimani tekshiradi:** dasturni to'rt xil javob bilan ishga tushiradi: to'g'ri sonlar, matn (`uch`), juda katta son va bo'sh qator. Natijani harfma-harf solishtiradi; kodda `long.TryParse` va `int.TryParse` ishlatilganini ko'radi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa18
dotnet test --filter Vazifa18
```
