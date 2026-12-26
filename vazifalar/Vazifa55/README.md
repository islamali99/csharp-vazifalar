# Vazifa 55. Chegirma

**Video:** 8.6

Yangi tur yarating: `Narx`. Dastur ikki qator o'qiydi: narx (so'm) va chegirma foizi. Avval asl narxni, keyin chegirmali narxni, keyin yana asl narxni chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
50000
20
```

Natija:

```
50000 so'm
40000 so'm
50000 so'm
```

Shartlar:

1. Yangi `Narx.cs` fayl, ichida `public readonly struct Narx`.
2. `public int Som` faqat o'qiladi, qiymat `Narx(int som)` konstruktoridan kiradi.
3. `public Narx Chegirma(int foiz)`: o'zini o'zgartirmaydi, yangi `Narx` qaytaradi.
4. `ToString`: `50000 so'm`.

**Test nimani tekshiradi:** natijani 4 xil kiritishda; `Narx` rostdan `readonly` ekanini va `Chegirma` ning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa55
dotnet test --filter Vazifa55
```
