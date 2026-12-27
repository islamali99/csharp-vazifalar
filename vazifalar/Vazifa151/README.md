# Vazifa 151. Do'kon sozlamasi

**Video:** 17.9

Do'kon nomi va chegirma kodda emas, sozlamada turadi.

| Fayl | `Dokon:Nomi` | `Dokon:Chegirma` |
|---|---|---|
| `appsettings.json` | `Baraka` | `10` |
| `appsettings.Development.json` | yozilmaydi | `50` |

`GET /nomi`: do'kon nomi.

`GET /narx/20000`: chegirmadan keyingi narx, butun son. Chegirma `10` bo'lsa, `18000`.

Shartlar:

1. Ikkala fayl ham shu papkada turadi, uni o'zingiz to'ldirasiz.
2. Kodda `Baraka`, `10` va `50` bo'lmasin.
3. `Dokon__Chegirma=25` muhit o'zgaruvchisi berilsa, `25` ishlasin. Buning uchun alohida kod yozilmaydi.

**Test nimani tekshiradi:** Production, Development va muhit o'zgaruvchisi bilan narxni.

## Tekshirish

```bash
dotnet test --filter Vazifa151
```

Serverni shu papkaning ichida turib yoqing: `dotnet run`. Uni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
