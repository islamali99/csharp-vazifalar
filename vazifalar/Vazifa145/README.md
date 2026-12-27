# Vazifa 145. Chek server

**Video:** 17.2

Do'kon kassasi serverga har bir sotuvni yuboradi.

`POST /chek`:

```json
{ "nom": "olma", "narx": 12000, "soni": 3 }
```

Javob: `olma: 3 x 12000 = 36000`

`GET /jami`: shu paytgacha yuborilgan hamma cheklar summasi, bitta son. Hali chek bo'lmasa, `0`.

Shartlar:

1. JSON uchun `record` yozing, `Deserialize` chaqirmang.
2. Bir paytda ko'p kassa yuborsa ham, `jami` adashmasin (16.5 va 17.2).

**Test nimani tekshiradi:** javob matnini, jamini va 300 ta chek birdan kelganda ham summa to'g'ri bo'lishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa145
dotnet test --filter Vazifa145
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
