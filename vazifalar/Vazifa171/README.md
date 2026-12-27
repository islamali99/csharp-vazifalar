# Vazifa 171. Qisqa havolalar serveri

**Video:** 18.21

18-bo'limning yakuniy vazifasi. Kutubxonaga bo'lish shart emas, lekin mantiq alohida classda tursin.

| So'rov | Javob |
|---|---|
| `POST /havolalar`, tana `{ "asl": "https://github.com" }` | yangi: `201`, oldin bo'lgan: `200` va o'sha kod |
| `GET /{kod}` | `302`, `Location` da asl manzil |
| `GET /havolalar?sahifa=1&olcham=10` | `200`, ro'yxat |

Bitta havola shunday ko'rinadi:

```json
{ "kod": "mW4fcU", "asl": "https://github.com", "ochilgan": 0 }
```

Ro'yxat javobi:

```json
{ "jami": 1, "havolalar": [ { "kod": "mW4fcU", "asl": "https://github.com", "ochilgan": 3 } ] }
```

Shartlar:

1. Kod kamida 6 belgi: faqat lotin harflari, raqamlar, `-` va `_`. Qanday yasashni o'zingiz tanlaysiz.
2. Manzil `http` yoki `https` bo'lmasa, `400`. Yo'q kod: `404`.
3. Har ochilganda `ochilgan` bittaga oshadi.
4. Ro'yxatda ko'p ochilgani birinchi, teng bo'lsa kodi bo'yicha (`StringComparer.Ordinal`). `sahifa` yozilmasa 1, `olcham` yozilmasa 10. 1 dan kichik bo'lsa, `400`.
5. Ko'p odam bir vaqtda so'rasa ham, birorta havola yoki ochilish yo'qolmasin.
6. Ma'lumot xotirada tursa bo'ladi.

**Test nimani tekshiradi:** hamma manzillarni, xato so'rovlarni, bir vaqtda kelgan 6000 ta so'rovni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa171
dotnet test --filter Vazifa171
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
