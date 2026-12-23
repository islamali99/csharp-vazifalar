# Vazifa 25. O'z TryParse: manfiy sonlar bilan

**Video:** 5.3

Videodagi `TryParse` funksiyasiga manfiy sonni qo'shing:

```csharp
bool TryParse(string matn, out int son)
```

Dastur bitta qator o'qiydi (savolsiz) va funksiyangiz javobini chiqaradi. Foydalanuvchi `-123` deb yozsa:

```
Bo'ldi: True
Son: -123
```

`12a` deb yozsa:

```
Bo'ldi: False
Son: 0
```

Shartlar:

1. `int.TryParse`, `int.Parse` va `Convert` ishlatmang.
2. Minus faqat boshida bo'lishi mumkin. Yolg'iz `-` va `--5` son emas.
3. `int` ga sig'maydigan son uchun ham `False` va 0.

Maslahat: `int` ning eng kichik qiymati -2147483648, eng kattasi 2147483647. Ular teng emas, shuni hisobga oling.

**Test nimani tekshiradi:** natijani 9 xil matnda, `int` chegaralari bilan birga; tayyor aylantirish funksiyalari ishlatilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa25
dotnet test --filter Vazifa25
```
