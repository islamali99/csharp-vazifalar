# Vazifa 190. Buyurtma qoidalari

**Video:** 22.9

Do'kon buyurtma oladi. Qoidalar ko'p va bir-biriga bog'liq, shuning uchun ular alohida classda turadi. Baza kerak emas.

`POST /api/buyurtmalar`:

```json
{
  "mijoz": "Ali",
  "yetkazish": true,
  "manzil": "Chilonzor 5",
  "mahsulotlar": [{ "nom": "Choy", "narx": 30000, "soni": 2 }]
}
```

Hammasi to'g'ri bo'lsa: `200`, `{ "jami": 60000 }`.

| Maydon | Qoida | Xabar |
|---|---|---|
| `Mijoz` | bo'sh emas | `Ism kerak` |
| `Manzil` | yetkazish bor, manzil yo'q | `Manzil kerak` |
| `Manzil` | yetkazish yo'q, lekin manzil yozilgan | `Manzil ortiqcha` |
| `Mahsulotlar` | kamida bitta | `Savat bo'sh` |
| `Mahsulotlar[0].Soni` | 1 dan 100 gacha | `Soni 1 dan 100 gacha` |
| `Mahsulotlar[0].Narx` | musbat | `Narx musbat bo'lsin` |
| `Mahsulotlar` | yetkazish bor, jami 50000 dan kam | `Yetkazish 50000 so'mdan` |

Shartlar:

1. `BuyurtmaQoidalari.cs`: `public class BuyurtmaQoidalari : AbstractValidator<Buyurtma>` (FluentValidation paketi loyihada bor).
2. Xato bo'lsa, `400` va `errors`: maydon nomi va xabarlar ro'yxati. Hamma xato birdan chiqadi.
3. `Mahsulotlar[0]` dagi raqam: ro'yxatdagi o'rni.
4. Savat bo'sh bo'lsa yoki biror mahsulotning soni yoki narxi xato bo'lsa, 50000 qoidasi tekshirilmaydi.
5. Maydon umuman yuborilmasa ham o'sha xabar chiqsin, server yiqilmasin.

**Test nimani tekshiradi:** yetkazish va manzilning to'rtta holatini, chegaralarni (100 va 101, 49999 va 50000), bir nechta xatoni birga. Maydon nomining katta-kichik harfiga qaramaydi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa190
dotnet test --filter Vazifa190
```
