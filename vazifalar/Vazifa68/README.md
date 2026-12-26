# Vazifa 68. Robot yo'li

**Video:** 8.19

Robot `0, 0` nuqtada turibdi. Dastur bitta qator o'qiydi: robotning qadamlari. Oxirida qayerda turganini va boshiga qaytganini chiqaradi. Savol chiqarmaydi.

`TTO` yozilsa:

```
Nuqta { X = 1, Y = 2 }
Boshiga qaytdimi: False
```

`TOPC` yozilsa:

```
Nuqta { X = 0, Y = 0 }
Boshiga qaytdimi: True
```

Shartlar:

1. Yangi `Nuqta.cs` fayl: `public readonly record struct Nuqta(int X, int Y);`
2. `T` tepaga (Y oshadi), `P` pastga, `O` o'ngga (X oshadi), `C` chapga. Boshqa harf kelmaydi.
3. Har qadamda `with` bilan yangi nuqta oling.
4. Boshiga qaytganini `==` bilan tekshiring, `X` va `Y` ni alohida emas.

**Test nimani tekshiradi:** natijani 5 xil yo'lda, bo'sh qatorda ham; `Nuqta` ning turini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa68
dotnet test --filter Vazifa68
```
