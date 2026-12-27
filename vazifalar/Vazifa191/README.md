# Vazifa 191. Kassa jurnali

**Video:** 20.10-20.11

Kassada pul kirimi va chiqimi bor. Kim nima qilgani jurnalga yoziladi. Yozadigan joy bitta: middleware. Qaysi amal yozilishini esa yorliq aytadi.

Kim ekanini `X-Kim` sarlavhasi aytadi. Haqiqiy saytda token bo'lardi, bu yerda vazifa soddalashtirilgan.

| So'rov | Javob |
|---|---|
| `POST /api/kassa/kirim`, tana `{ "summa": 5000 }` | `200`, `{ "qoldiq": 5000 }`, jurnalda `kirim` |
| `POST /api/kassa/chiqim`, tana `{ "summa": 2000 }` | `200`, `{ "qoldiq": 3000 }`, jurnalda `chiqim` |
| `GET /api/kassa` | `200`, `{ "qoldiq": 3000 }`, jurnalga yozilmaydi |
| `GET /api/jurnal` | `200`, `[{ "kim": "Ali", "ish": "kirim", "kod": 200 }]`, jurnalga yozilmaydi |

Shartlar:

1. `QaydAttribute.cs`: `public class QaydAttribute(string ish) : Attribute`. Kirim va chiqimga yopishtiriladi.
2. Jurnal middleware da manzil yozilmaydi (`/api/kassa/kirim` degan matn bo'lmasin): u yorliqni `GetEndpoint()` dan o'qiydi. Ertaga yangi amal qo'shilsa, yorlig'i yetadi.
3. `POST` da `X-Kim` yo'q yoki bo'sh bo'lsa: `401`, pul o'zgarmaydi. Jurnalda u ham bor: `{ "kim": "noma'lum", "ish": "kirim", "kod": 401 }`.
4. `summa` musbat bo'lmasa: `400`. Qoldiqdan ko'p chiqim: `409`. Ikkalasi ham jurnalga yoziladi.
5. Yo'q manzil (`404`) jurnalga yozilmaydi.
6. Birdan yuzta so'rov kelsa, pul ham, jurnal ham to'g'ri bo'lsin.
7. Ma'lumot xotirada turadi, baza kerak emas.

**Test nimani tekshiradi:** javoblarni, jurnaldagi har bir qatorni, rad etilgan urinishlarni, 100 ta parallel so'rovni. 2-shartni test ko'rmaydi, o'zingiz qarang.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa191
dotnet test --filter Vazifa191
```
