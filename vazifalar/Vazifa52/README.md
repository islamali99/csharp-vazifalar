# Vazifa 52. Talabaning bali

**Video:** 8.3

Yangi tur yarating: `Talaba`. Dastur ikki qator o'qiydi: birinchi ball va yangi ball. Ikkalasini shu tartibda `Ball` ga yozadi, keyin ballni va o'tgan-o'tmaganini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
70
40
```

Natija:

```
Ball: 40
O'tdi: False
```

Kiritilsa:

```
70
150
```

Natija:

```
Ball 0-100 oralig'ida bo'lsin
Ball: 70
O'tdi: True
```

Shartlar:

1. Yangi `Talaba.cs` fayl, ichida `public struct Talaba` va `private int ball`.
2. `public int Ball` property. `set` da 0-100 dan tashqari qiymat kelsa xabar chiqadi, eski ball qoladi.
3. `public bool Otdi`: ball 60 va undan katta bo'lsa `True`. `set` i bo'lmasin.

**Test nimani tekshiradi:** natijani 6 xil kiritishda, chegaralarda ham; `Otdi` faqat o'qilishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa52
dotnet test --filter Vazifa52
```
