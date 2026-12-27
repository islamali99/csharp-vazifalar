# Vazifa 146. Kitoblar javoni

**Video:** 17.3

`POST /kitoblar`:

```json
{ "nomi": "Sariq devni minib", "sahifa": 240 }
```

| Holat | Javob |
|---|---|
| hammasi joyida | `201`, `Location: /kitoblar/1`, tanada `{"id":1,"nomi":"Sariq devni minib","sahifa":240}` |
| nomi bo'sh yoki faqat probel, yoki umuman yo'q | `400`, `"Nomi kerak"` |
| sahifa 1 dan kichik | `400`, `"Sahifa 1 dan kam bo'lmasin"` |

`GET /kitoblar/1`: shu kitob, `200`. Yo'q bo'lsa, `404`.

`GET /kitoblar`: hamma kitoblar, `id` bo'yicha o'sish tartibida.

`id` ni server beradi: 1, 2, 3... Rad etilgan kitob raqam olmaydi.

**Test nimani tekshiradi:** kodlarni, xato matnlarini, `Location` ni va ro'yxatni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa146
dotnet test --filter Vazifa146
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
