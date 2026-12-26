# Vazifa 48. Chipta narxi

**Video:** 7.5

Kinoteatr. Dastur yoshni (butun son) o'qiydi va chipta narxini chiqaradi. Savol chiqarmaydi.

`6` yozilsa:

```
Bepul
```

`17` yozilsa:

```
20000 so'm
```

`30` yozilsa:

```
40000 so'm
```

`60` yozilsa:

```
25000 so'm
```

`-1` yozilsa:

```
Yosh noto'g'ri
```

Shartlar:

1. 0-6 yosh: bepul. 7-17: 20000. 18-59: 40000. 60 va undan katta: 25000.
2. 0 dan kichik yoki 120 dan katta bo'lsa: `Yosh noto'g'ri`.
3. Oraliqlarni pattern bilan yozing (`>= 7 and <= 17`). `&&` ishlatilmaydi.

**Test nimani tekshiradi:** natijani 11 xil yoshda, hamma chegaralarda; kodda `and` borligini, `&&` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa48
dotnet test --filter Vazifa48
```
