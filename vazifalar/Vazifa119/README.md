# Vazifa 119. G'olib

**Video:** 14.8

Doskaga qarab kim yutganini ayting. Doska 3 qatorda beriladi, har qatorda bo'sh joy bilan 3 ta son: `0` bo'sh, `1` X, `2` O. Savol chiqarmaydi.

Kiritilsa:

```
1 2 0
2 1 0
0 0 1
```

Natija:

```
X yutdi
```

O yutsa `O yutdi`, hech kim yutmagan bo'lsa `G'olib yo'q`.

Shartlar:

1. `Oyin.cs`: `public static class Oyin`, ichida `public static int Golib(int[][] d)`. 1, 2 yoki 0 qaytaradi.
2. 3 qator, 3 ustun va 2 diagonal tekshirilsin. Ikki o'yinchi birga yutgan doska berilmaydi.
3. X va O uchun kodni ikki marta yozmang.

**Test nimani tekshiradi:** natijani 6 xil doskada; `Golib` ni ikkala o'yinchining sakkizta chizig'ida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa119
dotnet test --filter Vazifa119
```
