# Vazifa 112. O'z Select ingiz

**Video:** 13.6

`Select` kabi ishlaydigan generic metod yozasiz. U ishni so'ralgandagina bajaradi. Dastur bitta qatorda bo'sh joy bilan ajratilgan so'zlarni o'qiydi. Savol chiqarmaydi.

Kiritilsa:

```
olma nok behi
```

Natija:

```
4 3 4
OLMA NOK BEHI
o n b
```

Birinchi qator so'zlarning uzunligi, ikkinchisi katta harflarda, uchinchisi birinchi harflari.

Shartlar:

1. `Kengaytma.cs`: `public static class Kengaytma`.
2. `public static IEnumerable<R> Aylantir<T, R>(this IEnumerable<T> manba, Func<T, R> ish)`.
3. Ichida `yield return`. Ro'yxat yig'ilmaydi, tayyor `Select` ishlatilmaydi.
4. Uchala qator ham `Aylantir` bilan chiqadi.

**Test nimani tekshiradi:** natijani 3 xil qatorda; metod so'ralmaguncha ishlamasligini; bitta element so'ralsa, bitta ish bajarilishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa112
dotnet test --filter Vazifa112
```
