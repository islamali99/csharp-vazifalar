# Vazifa 115. Manzil

**Video:** 14.4

Blazor manzildan `{Slug}` va `{Id:int}` ni o'zi ajratadi. Bu safar siz ajratasiz. Dastur `tamom` gacha manzillarni o'qiydi. Savol chiqarmaydi.

To'g'ri manzil: `/kitob/SLUG/ID`. Slug bo'sh emas, ID butun son. Boshqa hamma narsa topilmaydi.

Kiritilsa:

```
/kitob/hayvonlar/2
/kitob/hayvonlar/abc
/kitob/hayvonlar
/rasm/hayvonlar/2
tamom
```

Natija:

```
Kitob: hayvonlar, bo'lim: 2
Topilmadi
Topilmadi
Topilmadi
```

Shartlar:

1. `Manzil.cs`: `public record Manzil(string Slug, int Id)`, ichida `public static Manzil? Ajrat(string matn)`. To'g'ri bo'lmasa `null` qaytaradi, dastur yiqilmaydi.
2. Son ekanini `int.TryParse` bilan tekshiring.
3. Oxirida ortiqcha bo'lak bo'lsa ham topilmaydi: `/kitob/hayvonlar/2/3`.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `Ajrat` metodini to'g'ri va xato manzilda.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa115
dotnet test --filter Vazifa115
```
