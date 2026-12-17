# Vazifa 09. Composite formatting: chek

**Video:** 4.5

8-vazifadagi chekni **`string.Format`** (yoki `Console.WriteLine("{0}...", ...)`) bilan qayta yozing. Interpolation (`$"`) ishlatmang.

Natija 8-vazifadagi bilan bir xil bo'lishi kerak:

```
Mahsulot   Soni       Summa
Olma          2      24,000
Non           3      12,000
Sut           1      15,500
Jami                 51,500
Sana: 17.12.2026
```

Maslahat: `{0,-10}{1,5}{2,12:N0}`

**Test nimani tekshiradi:** natijani, `$"` ishlatilmaganini va `{0` bilan qolip ishlatilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa09
dotnet test --filter Vazifa09
```
