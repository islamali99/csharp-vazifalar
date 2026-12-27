# Vazifa 147. To'lov xabarlari

**Video:** 17.4

To'lov tizimi har to'lovda serveringizga webhook yuboradi.

`POST /webhook`:

```json
{ "eventId": "t-1", "vaqt": "2026-12-27", "data": { "ism": "Ali", "summa": 50000 } }
```

Javob: `200`.

`GET /balans/Ali`: Alining hamma to'lovlari yig'indisi, bitta son. To'lovi bo'lmasa, `0`.

Shartlar:

1. Bitta xabar bir necha marta kelishi mumkin. `eventId` bir xil bo'lsa, pul bir marta qo'shiladi, javob esa baribir `200`.
2. Bir xil xabar bir paytda kelsa ham, qoida buzilmasin.
3. `vaqt` bizga kerak emas, `record` ga yozmang.

**Test nimani tekshiradi:** balansni, takror xabarni va bir paytda kelgan 40 ta bir xil xabarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa147
dotnet test --filter Vazifa147
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
