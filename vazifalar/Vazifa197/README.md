# Vazifa 197. Konvert ichida nima bor?

**Video:** 23.7

Har qatorda xabarchi serveridan kelgan bitta JSON javob, bo'sh qator kelguncha. Har biriga bitta gap chiqaring.

Kiritilsa:

```
{"ok":true,"result":{"request_id":"a1"}}
{"ok":true,"result":{"request_id":"a1","verification_status":{"status":"code_invalid"}}}
{"ok":true,"result":{"request_id":"a1","verification_status":{"status":"code_valid"}}}
{"ok":false,"error":"ACCESS_TOKEN_INVALID"}
```

Natija:

```
a1: yuborildi
a1: kod xato
a1: kod to'g'ri
rad etildi: ACCESS_TOKEN_INVALID
```

Shartlar:

1. `ok` `false` bo'lsa: `rad etildi: ` va `error` matni.
2. `verification_status` yo'q yoki `null` bo'lsa: `yuborildi`.
3. Holatlar: `code_valid` → `kod to'g'ri`, `code_invalid` → `kod xato`, `code_max_attempts_exceeded` → `urinishlar tugadi`, `expired` → `muddati o'tgan`.
4. Boshqa holat kelsa, dastur yiqilmaydi: `noma'lum holat` va qavs ichida holatning o'zi, masalan `a1: noma'lum holat (code_locked)`.
5. Javobda siz bilmaydigan maydonlar ham bo'lishi mumkin, ular xalaqit bermasin.

**Test nimani tekshiradi:** snake_case nomlarni, xato javobda `result` yo'qligini, to'rtta holatni, `null` holatni, yangi (noma'lum) holatni, ortiqcha maydonlarni.

O'ylab ko'ring: 4-shart uchun enum qulaymi yoki oddiy `string`?

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa197
dotnet test --filter Vazifa197
```
