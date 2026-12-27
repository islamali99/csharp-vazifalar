# Vazifa 156. Aksiyali mahsulot

**Video:** 13.8

Har mahsulotning aksiyasi har xil. Class ichiga `if` yozmaymiz, aksiyani obyektga metod qilib beramiz.

Har qatorda mahsulot: nomi, narxi va bo'lsa, aksiyasi. Oxirida `tamom`.

Kiritilsa:

```
olma 12000
nok 18000 yarim
non 4000 chegirma 500
tamom
```

Natija:

```
olma: 12000
nok: 9000
non: 3500
```

- `yarim`: narxning yarmi (butun qismi)
- `chegirma 500`: narxdan 500 so'm kam, lekin noldan past emas

Shartlar:

1. `Mahsulot.cs`: `public class Mahsulot(string nom, int narx)`, `Nom` va `Narx` faqat o'qiladi.
2. `public Func<int, int>? Aksiya { get; set; }`: narxni olib, yangi narxni qaytaradi.
3. `public int YakuniyNarx()`: aksiya bo'lsa, u aytgan narx, bo'lmasa `Narx`.
4. `yarim` va `chegirma` so'zlari `Mahsulot.cs` da bo'lmaydi, class aksiya turlarini bilmaydi.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; classga butunlay boshqa aksiya berib ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa156
dotnet test --filter Vazifa156
```
