# Vazifa 154. Ruxsatli sayt

**Video:** 17.14

`GET /salom`: `Salom, sayt!`

`POST /xabar`, tana `{ "matn": "Yaxshi" }`: `Qabul qilindi: Yaxshi`

Serverga faqat bitta sayt brauzerdan so'rov yubora oladi. Uning manzili sozlamada: `Sayt`. Yozilmagan bo'lsa, `http://localhost:5200`.

Shartlar:

1. Ruxsat `AddCors` va `UseCors` bilan beriladi, `AllowAnyOrigin` ishlatilmaydi.
2. Ruxsat berilgan saytdan JSON yuborsa bo'lsin.

**Test nimani tekshiradi:** brauzer yuboradigan so'rovlarni: ruxsat berilgan va begona saytdan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa154
dotnet test --filter Vazifa154
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
