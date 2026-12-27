# Vazifa 177. Ikki xil buyurtma

**Video:** 19.12

Oshxonaga ikki xil buyurtma keladi: odam o'zi olib ketadi yoki kuryer yetkazadi. Manzil bitta, tanadagi `tur` ikkalasini ajratadi.

```json
{ "tur": "olib-ketish", "mijoz": "Ali", "summa": 40000, "daqiqa": 20 }
```

```json
{ "tur": "yetkazish", "mijoz": "Vali", "summa": 40000, "manzil": "Navoiy ko'chasi 5" }
```

| So'rov | Javob |
|---|---|
| `POST /api/buyurtmalar` | `200`, saqlangan buyurtma |
| `GET /api/buyurtmalar` | `200`, hammasi `id` bo'yicha |
| `GET /api/buyurtmalar/1` | `200`, bittasi |

Javobda kelgan maydonlar yoniga `id` va `jami` qo'shiladi:

```json
{ "tur": "yetkazish", "id": 2, "mijoz": "Vali", "summa": 40000, "manzil": "Navoiy ko'chasi 5", "jami": 55000 }
```

Shartlar:

1. `jami`: olib ketishda `summa` ning o'zi, yetkazishda ustiga 15000. Buni har class o'zi hisoblaydi.
2. `mijoz` 2-50 belgi, `summa` kamida 1000, `daqiqa` 10-120, `manzil` 5-100 belgi. Bo'lmasa `400`.
3. Notanish `tur`: `400`. Yo'q buyurtma: `404`.
4. `tur` tananing oxirida kelsa ham ishlasin.
5. Uchala javobda ham `tur` bo'lsin.

**Test nimani tekshiradi:** ikkala turni, `tur` ning o'rnini, noto'g'ri ma'lumotni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa177
dotnet test --filter Vazifa177
```
