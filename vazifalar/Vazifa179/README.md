# Vazifa 179. Yaratildi, mana manzili

**Video:** 19.16

Eslatmalar serveri, controller va servis bilan.

| So'rov | Javob |
|---|---|
| `POST /api/eslatmalar`, tana `{ "matn": "Kitob olish" }` | `201`, `Location` da yangi eslatma manzili, tanada o'zi |
| `GET /api/eslatmalar/1` | `200`, eslatma |
| `DELETE /api/eslatmalar/1` | `204` |

Bitta eslatma shunday ko'rinadi:

```json
{ "id": 1, "matn": "Kitob olish" }
```

Shartlar:

1. `Location` dagi manzilga `GET` yuborilsa, xuddi shu eslatma chiqsin.
2. Bir xil matnli eslatma bor bo'lsa, `409`. O'chirilganidan keyin yana qo'shsa bo'ladi.
3. `matn` 3-100 belgi, bo'lmasa `400`. Yo'q eslatma: `404`.
4. O'chirilgan `id` boshqa eslatmaga berilmaydi.
5. `EslatmaXizmati` degan class: qoidalar shu yerda, `409` va `404` controllerda.
6. Metodlar asinxron bo'lmasa ham bo'ladi, ma'lumot xotirada tursin.

**Test nimani tekshiradi:** hamma so'rovlarni, `Location` ochilishini, takrorni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa179
dotnet test --filter Vazifa179
```
