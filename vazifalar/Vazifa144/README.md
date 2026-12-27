# Vazifa 144. Kalkulyator server

**Video:** 17.1

Brauzerdan so'ralganda hisoblab beradigan server.

| So'rov | Javob |
|---|---|
| `GET /` | `Kalkulyator` |
| `GET /qoshish/2/3` | `5` |
| `GET /kopaytirish/4/-3` | `-12` |
| `GET /juftmi/8` | `juft` |
| `GET /juftmi/7` | `toq` |

Shartlar:

1. Sonlar `int`. Son o'rniga boshqa narsa kelsa (`/juftmi/olma`), server `404` qaytarsin. Buning uchun alohida kod yozilmaydi.
2. Manfiy sonlar ham to'g'ri ishlasin: `-3` toq.

**Test nimani tekshiradi:** so'rovlarga javobni, manfiy sonlarni va `404` ni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa144
dotnet test --filter Vazifa144
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
