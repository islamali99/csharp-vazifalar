# Vazifa 20. Turni o'tkazish: cast va Convert

**Video:** 3.11

Dasturingizda shu o'zgaruvchilar bo'lsin:

```csharp
double narx = 1999.99;
int son = 300;
int kod = 68;
int jami = 7;
int soni = 2;
```

Ekranga aynan shu 5 qator chiqsin:

```
Cast: 1999
Convert: 2000
Byte: 44
Belgi: D
O'rtacha: 3.5
```

Shartlar:

1. `narx` ni `int` ga ikki usulda o'tkazing: cast bilan va `Convert.ToInt32` bilan.
2. `son` ni `byte` ga cast qiling.
3. `kod` ni `char` ga cast qiling.
4. O'rtachani `jami` va `soni` dan hisoblang. Ularning turini o'zgartirmang, cast ishlating.

O'ylab ko'ring: nega birinchi ikki qator har xil? Nega 300 dan 44 chiqdi?

**Test nimani tekshiradi:** natijani harfma-harf; kodda `(int)`, `Convert.ToInt32`, `(byte)`, `(char)`, `(double)` borligini va javoblar qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa20
dotnet test --filter Vazifa20
```
