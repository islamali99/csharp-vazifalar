# Vazifa 157. Har turga bitta filtr

**Video:** 13.9

13.9 dagi `Filtr` ni o'zingiz yozing va natijani chiroyli matnga aylantiring.

Birinchi qatorda sonlar, ikkinchi qatorda oddiy matn. Dastur juft sonlarni va matndagi katta harflarni chiqaradi.

Kiritilsa:

```
4 7 10 3
Salom Dunyo
```

Natija:

```
[ 4, 10 ]
[ S, D ]
```

Mos narsa topilmasa, `[ ]` chiqadi.

Shartlar:

1. `Kengaytma.cs`: `public static class Kengaytma`.
2. `public static IEnumerable<T> Filtr<T>(this IEnumerable<T> manba, Predicate<T> shart)`: `yield return` bilan, tayyor `Where` siz.
3. `public static string Matn<T>(this IEnumerable<T> manba)`: `[ 4, 10 ]` ko'rinishidagi matn. Manbani faqat **bir marta** aylanadi.
4. Sonlarga ham, harflarga ham shu bitta `Filtr` ishlatiladi. `string` ichida harflar bor, uni ham `foreach` bilan aylansa bo'ladi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; `Filtr` ni boshqa turda; `Matn` manbani necha marta aylanganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa157
dotnet test --filter Vazifa157
```
