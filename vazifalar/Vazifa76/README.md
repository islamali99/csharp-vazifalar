# Vazifa 76. Navbatni surish

**Video:** 9.1

Birinchi qatorda sonlar, ikkinchisida `k`. Dastur birinchi `k` ta sonni oxiriga o'tkazadi. Savol chiqarmaydi.

Kiritilsa:

```
1 2 3 4 5
2
```

Natija:

```
3 4 5 1 2
Oxirgisi: 2
```

Kiritilsa:

```
7 8 9
4
```

Natija:

```
8 9 7
Oxirgisi: 7
```

Shartlar:

1. `k` sonlar sonidan katta bo'lishi mumkin: 3 ta sonni 4 marta surish, 1 marta surish bilan bir xil. `k` manfiy bo'lmaydi.
2. Yangi massivni `..` bilan yig'ing: `[.. birinchisi, .. ikkinchisi]`.
3. Oxirgi sonni `^1` bilan oling.
4. Kamida bitta son bo'ladi.

**Test nimani tekshiradi:** natijani 5 xil kiritishda; kodda `..` va `^1` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa76
dotnet test --filter Vazifa76
```
