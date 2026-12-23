# Vazifa 34. Overflow: checked va unchecked

**Video:** 3.14

Dasturingizda shu o'zgaruvchilar bo'lsin:

```csharp
int max = int.MaxValue;
int min = int.MinValue;
byte jon = 250;
```

Ekranga aynan shu 4 qator chiqsin:

```
Max + 1: -2147483648
Min - 1: 2147483647
Jon + 10: 4
To'g'ri: 2147483648
```

Shartlar:

1. Birinchi uch qatorni `unchecked` ichida hisoblang: bu yerda toshish ataylab qilinadi.
2. Uchinchi qatorda `jon` ga 10 qo'shib, natijani `byte` ga cast qiling.
3. To'rtinchi qatorda `max` ga 1 qo'shing, lekin natija toshmasin. Hisobni `checked` ichida bajaring. `max` ning turini o'zgartirmang.

O'ylab ko'ring: to'rtinchi qator `checked` ichida, nega exception chiqmadi? 250 + 10 nega 4 bo'ldi?

**Test nimani tekshiradi:** natijani harfma-harf; kodda `unchecked`, `checked` va `(byte)` borligini va javoblar qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa34
dotnet test --filter Vazifa34
```
