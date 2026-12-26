# Vazifa 81. Mukammal son

**Video:** 10.2

Sonning o'zidan boshqa hamma bo'luvchilari yig'indisi shu sonning o'ziga teng bo'lsa, u **mukammal son** deyiladi. Masalan, 6: 1 + 2 + 3 = 6.

Dastur bitta musbat butun son o'qiydi, bo'luvchilar yig'indisini va xulosani chiqaradi. Savol chiqarmaydi.

`6` yozilsa:

```
Yig'indi: 6
Mukammal
```

`12` yozilsa:

```
Yig'indi: 16
Mukammal emas
```

Shartlar:

1. Yig'indiga sonning o'zi kirmaydi. `1` da yig'indi 0, demak mukammal emas.

**Test nimani tekshiradi:** natijani 6, 28, 8128 (mukammal), 12, 7 va 1 (mukammal emas) da.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa81
dotnet test --filter Vazifa81
```
