# Vazifa 153. Ishlar ro'yxati

**Video:** 17.12

Ishlar bazada saqlanadi, server o'chib yonsa ham qoladi. Baza fayli `ishlar.db`: `Data Source=ishlar.db`. Paket loyihaga qo'shib qo'yilgan.

| So'rov | Javob |
|---|---|
| `POST /ishlar`, tana `{ "matn": "Non olish" }` | `201`, `Location: /ishlar/1`, `{"id":1,"matn":"Non olish","bajarildi":false}` |
| `POST /ishlar`, matn bo'sh | `400`, `"Matn kerak"` |
| `POST /ishlar/1/bajar` | `200`. Bunday ish bo'lmasa, `404` |
| `GET /ishlar` | bajarilmagan ishlar, `id` bo'yicha o'sish tartibida |
| `GET /hisobot` | `{"jami":2,"bajarilgan":1}` |

Shartlar:

1. `Ish.cs`: `public class Ish` (`Id`, `Matn`, `Bajarildi`). `IshlarDb.cs`: `public class IshlarDb`, `DbContext` dan meros oladi.
2. Baza bo'lmasa, server yoqilganda yaratilsin: `EnsureCreated()`.
3. Sanoqni baza hisoblasin: `ToList` qilib, keyin sanamang.

**Test nimani tekshiradi:** hamma so'rovni va server qayta yoqilganda ishlar joyida ekanini.

## Tekshirish

```bash
dotnet test --filter Vazifa153
```

Serverni shu papkaning ichida turib yoqing: `dotnet run`. Uni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
