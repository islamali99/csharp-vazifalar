# Vazifa 87. Kassa

**Video:** 10.8

Kassir narxlarni bittadan kiritadi. `0` kiritilsa, savdo tugadi. Manfiy son adashib kiritilgan, u hisobga olinmaydi.

Dastur nechta mahsulot sotilganini va jami summani chiqaradi. Savol chiqarmaydi.

`5000`, `-300`, `12000`, `0` yozilsa:

```
Soni: 2
Jami: 17000
```

Shartlar:

1. Manfiy sonni `continue` bilan tashlab keting.
2. `0` dan keyingi sonlar o'qilmaydi.

**Test nimani tekshiradi:** aralash, faqat manfiy va darrov `0` kelgan holatlarni, `0` dan keyingi sonlar qo'shilmasligini; kodda `continue` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa87
dotnet test --filter Vazifa87
```
