# Vazifa 71. Harorat jurnali

**Video:** 8.22

`Jurnal` turini yarating: unda haftaning 7 kunlik harorati turadi. Dastur ikki qator o'qiydi: 7 ta son, keyin kun va yangi harorat. Shu kunni almashtiradi. Savol chiqarmaydi.

Kiritilsa:

```
20 21 22 23 24 25 26
3 29
```

Natija:

```
Eski: 22
Yangi: 29
O'rtacha: 24.0
```

Kiritilsa:

```
20 21 22 23 24 25 26
8 29
```

Natija:

```
Kun 1 dan 7 gacha
```

Shartlar:

1. Yangi `Jurnal.cs` fayl, ichida `public class Jurnal` va `public int this[int kun]` (`get` va `set`).
2. Kunlar 1 dan 7 gacha. Boshqa kunda indexer `IndexOutOfRangeException` tashlaydi, xabari: `Kun 1 dan 7 gacha`. O'qishda ham, yozishda ham.
3. `Program.cs` shu xatoni ushlab, faqat xabarini chiqaradi.
4. O'rtacha bitta xonagacha: `{ortacha:F1}`. Kompyuteringiz `24,0` chiqarsa ham to'g'ri.

**Test nimani tekshiradi:** natijani 5 xil kiritishda; indexerning o'zini, noto'g'ri kunlarda ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa71
dotnet test --filter Vazifa71
```
