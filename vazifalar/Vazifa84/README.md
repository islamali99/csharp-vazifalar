# Vazifa 84. Faktorial

**Video:** 10.5

Sonning faktoriali 1 dan shu songacha hamma sonlarning ko'paytmasi: 5! = 1 · 2 · 3 · 4 · 5 = 120. Kelishuvga ko'ra 0! = 1.

Dastur bitta butun son o'qiydi (0 dan 20 gacha) va faktorialini chiqaradi. Savol chiqarmaydi.

`5` yozilsa:

```
120
```

Shartlar:

1. `for` ishlating.
2. Natijani `long` da saqlang: 13! dan boshlab `int` ga sig'maydi.

**Test nimani tekshiradi:** natijani 5, 0, 1, 13 va 20 da; kodda `for` va `long` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa84
dotnet test --filter Vazifa84
```
