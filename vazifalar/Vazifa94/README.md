# Vazifa 94. Juftlar oldinda

**Video:** 9.7

Dastur butun sonlarni har birini alohida qatordan o'qiydi. Bo'sh qator kelganda to'xtaydi. Nechta son kelishi oldindan noma'lum.

Keyin avval juftlarni, keyin toqlarni bitta qatorda chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
3
8
5
2

```

Natija:

```
Soni: 4
8 2 3 5
```

Birorta ham son kiritilmasa:

```
Son yo'q
```

Shartlar:

1. Sonlarni `List<int>` da saqlang.
2. Juftlar o'zaro, toqlar ham o'zaro kiritilgan tartibda qoladi.
3. Manfiy sonlar ham bo'ladi: `-3` toq, `0` juft.
4. Kiritish bo'sh qatorsiz tugab qolsa ham (`ReadLine` `null` qaytarsa) dastur to'xtasin.

**Test nimani tekshiradi:** natijani 6 xil kiritishda; kodda `List<int>` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa94
dotnet test --filter Vazifa94
```
