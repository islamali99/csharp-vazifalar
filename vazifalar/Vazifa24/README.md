# Vazifa 24. out va ref parametrlar

**Video:** 5.2

Ikkita funksiya yozing:

| Funksiya | Nima qiladi |
|---|---|
| `void Bolish(int a, int b, out int butun, out int qoldiq)` | `a / b` va `a % b` ni ikkita `out` orqali qaytaradi |
| `void Almashtir(ref int x, ref int y)` | ikki o'zgaruvchining qiymatini almashtiradi |

Dastur ikkita qator o'qiydi: `a` va `b` (`b` nol bo'lmaydi). Savol chiqarmaydi.

Foydalanuvchi `17` va `5` deb yozsa, dasturingiz shuni chiqaradi:

```
Butun: 3
Qoldiq: 2
Almashdi: 5 17
```

Shartlar:

1. Birinchi ikki qator `Bolish` funksiyasidan olinadi.
2. Uchinchi qatorda `Almashtir` dan keyingi `a` va `b` chiqadi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; kodda ikkala funksiya `out` va `ref` bilan yozilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa24
dotnet test --filter Vazifa24
```
