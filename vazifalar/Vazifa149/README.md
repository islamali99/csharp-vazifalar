# Vazifa 149. Sirli server

**Video:** 17.6

Ob-havo sayti sizga kalit bergan. Kalit sozlamada `Ob:Kalit` nomi bilan turadi.

1. Kalit topilmasa, server ishga tushmasin: `InvalidOperationException`, matnida `Ob:Kalit topilmadi` bo'lsin.
2. `GET /holat`: `Kalit bor`.
3. `POST /tekshir`, tanasi `{ "kalit": "..." }`: mos kelsa `200`, bo'lmasa `401` (`Results.Unauthorized()`).
4. Kalitning o'zi javobda ham, terminalda ham ko'rinmasin. Kodga ham yozilmasin.

O'z kompyuteringizda:

```bash
cd vazifalar/Vazifa149
dotnet user-secrets init
dotnet user-secrets set "Ob:Kalit" "sinov-123"
dotnet run
```

Testda kalit muhit o'zgaruvchisidan beriladi: `Ob__Kalit`. Kod ikkalasida ham bir xil.

**Test nimani tekshiradi:** kalitsiz to'xtashini, to'g'ri va noto'g'ri kalitni, kalit hech qayerda ko'rinmasligini.

## Tekshirish

```bash
dotnet test --filter Vazifa149
```

Serverni shu papkaning ichida turib yoqing: `dotnet run`. Uni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
