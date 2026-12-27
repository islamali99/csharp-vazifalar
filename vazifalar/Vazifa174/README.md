# Vazifa 174. Birinchi controller

**Video:** 19.6

Do'kon tovarlari serveri, controller bilan. Boshida uchta tovar bor, `id` lari 1, 2, 3:

| nom | narx |
|---|---|
| Daftar | 5000 |
| Ruchka | 3000 |
| Atlas | 12000 |

| So'rov | Javob |
|---|---|
| `GET /api/tovarlar` | `200`, hammasi `id` bo'yicha |
| `GET /api/tovarlar/2` | `200`, bitta tovar |
| `GET /api/tovarlar/nom/ruchka` | `200`, bitta tovar. Harf katta-kichikligi farq qilmaydi |
| `GET /api/tovarlar/arzon/5000` | `200`, narxi 5000 dan oshmaydiganlar |
| `DELETE /api/tovarlar/2` | `204` |

Bitta tovar shunday ko'rinadi:

```json
{ "id": 2, "nom": "Ruchka", "narx": 3000 }
```

Shartlar:

1. Yo'q tovar: `404`. `GET /api/tovarlar/salom` va `DELETE /api/tovarlar/salom` ham `404`.
2. Arzon tovar topilmasa, `404` emas, bo'sh ro'yxat.
3. `ControllerBase` dan meros olgan controller. `app.MapGet` ishlatmang.
4. O'chirilgan tovar keyingi so'rovlarda ham yo'q.

**Test nimani tekshiradi:** hamma so'rovlarni, yo'q tovarlarni, controller borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa174
dotnet test --filter Vazifa174
```
