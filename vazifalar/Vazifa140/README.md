# Vazifa 140. Papka hisoboti

**Video:** 16.7

Papka yo'li kiritiladi. Undagi fayllarni kengaytmasi bo'yicha sanang. Katta-kichik harf farqlanmaydi, kengaytma alifbo tartibida, kichik harf bilan. Ichki papkalarga kirilmaydi. Savol chiqarmaydi.

Papkada `dars.mp4`, `KIRISH.MP4`, `izoh.txt` va `Makefile` bo'lsa, natija:

```
(kengaytmasiz): 1
.mp4: 2
.txt: 1
Jami: 4
```

Papka bo'sh bo'lsa:

```
Jami: 0
```

Papka yo'q bo'lsa:

```
Papka topilmadi
```

Shartlar:

1. `Hisobot.cs`: `public static class Hisobot`.
2. `public static string[] Tuz(string papka)`: tayyor qatorlarni qaytaradi, ekranga yozmaydi.
3. Kengaytmasiz fayllar bo'lsa, ular birinchi qatorda.
4. Hech qanday fayl o'zgarmaydi va o'chirilmaydi.

**Test nimani tekshiradi:** vaqtinchalik papka yaratib: aralash fayllar, bo'sh papka, yo'q papka, ichki papka; fayllar joyida qolganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa140
dotnet test --filter Vazifa140
```
