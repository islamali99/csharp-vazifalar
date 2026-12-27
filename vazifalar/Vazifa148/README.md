# Vazifa 148. Aralash javoblar

**Video:** 17.5

Bu konsol dasturi, server emas. Bitta qatorda JSON o'qiladi: savollar va javoblar ro'yxati. Har biri alohida qatorda chiqadi. Savol chiqarmaydi.

Kiritilsa:

```
[{"label":"Ism","value":"Ali"},{"label":"Soat","value":2.5},{"label":"Mavzular","value":["Massiv","Sikl"]},{"label":"Vazifa","value":true},{"label":"Izoh","value":null}]
```

Natija:

```
Ism: Ali
Soat: 2.5
Mavzular: Massiv, Sikl
Vazifa: ha
Izoh: javob yo'q
```

Qoidalar: `true` bo'lsa `ha`, `false` bo'lsa `yo'q`, ro'yxat vergul va probel bilan, `null` bo'lsa `javob yo'q`. JSON buzuq bo'lsa, bitta qator chiqadi: `JSON buzuq`.

Shartlar:

1. `QiymatConverter.cs`: `public class QiymatConverter : JsonConverter<string>`.
2. `label` va `value` kichik harfda keladi: `JsonSerializerOptions.Web`.

**Test nimani tekshiradi:** har xil turlarni, ro'yxat ichidagi sonlarni, buzuq JSON ni va converter borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa148
dotnet test --filter Vazifa148
```
