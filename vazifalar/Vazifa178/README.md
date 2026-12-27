# Vazifa 178. Yo'ldagi uch post

**Video:** 19.13

Serverga uchta middleware yozasiz: sanovchi, qorovul va xato tutgich.

| So'rov | Javob |
|---|---|
| `GET /` | `200`, `Kalkulyator` |
| `GET /bolish/7/2` | `200`, `3` |
| `GET /sir` | endpoint ichida `throw new InvalidOperationException("maxfiy yo'l")` |
| `GET /hisob` | `200`, `{ "jami": 5, "xato": 2 }` |

Shartlar:

1. **Qorovul.** `/` dan boshqa hamma manzilda `X-Kalit: sinov` sarlavhasi kerak. Bo'lmasa yoki boshqa bo'lsa, `401`, endpointga yetib bormaydi. `/hisob` ham shunday.
2. **Xato tutgich.** `DivideByZeroException`: `400` va `Nolga bo'lib bo'lmaydi`. Boshqa xato: `500` va `Serverda xato`. Xatoning o'z matni tashqariga chiqmasin.
3. **Sanovchi.** `jami`: shu paytgacha tugagan so'rovlar, hozirgisi kirmaydi. `xato`: ulardan kodi 400 va undan kattalari. Qorovul qaytargan `401` ham, `400` va `500` ham sanaladi.
4. Endpointlar ichida `try` bo'lmasin.
5. Ko'p so'rov bir vaqtda kelsa ham, hisob adashmasin.

**Test nimani tekshiradi:** hamma so'rovlarni, uchala postni, bir vaqtda kelgan 600 ta so'rovni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa178
dotnet test --filter Vazifa178
```
