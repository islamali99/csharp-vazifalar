# Vazifa 78. Sinf jurnali

**Video:** 9.3

Birinchi qatorda jadvalning o'lchami: qatorlar va ustunlar soni. Keyin jadvalning o'zi. Dastur har qator va har ustunning yig'indisini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
2 3
1 2 3
4 5 6
```

Natija:

```
1-qator: 6
2-qator: 15
1-ustun: 5
2-ustun: 7
3-ustun: 9
```

Shartlar:

1. Jadvalni `int[,]` da saqlang.
2. Aylanib chiqishda o'lchamlarni `GetLength` dan oling.
3. Avval hamma qatorlar, keyin hamma ustunlar.

**Test nimani tekshiradi:** natijani 4 xil jadvalda, qatorlari ko'p jadvalda ham; `int[,]` va `GetLength` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa78
dotnet test --filter Vazifa78
```
