# Vazifa 17. Butun son turlari

**Video:** 3.8

Dasturingiz ekranga aynan shu 6 qatorni chiqarsin:

```
byte: 0 .. 255
short: -32768 .. 32767
long: -9223372036854775808 .. 9223372036854775807
Aholi: 8000000000
Rang: 255
Bayroqlar: 10
```

Shartlar:

1. Birinchi 3 qatordagi sonlarni qo'lda yozmang: ularni `MinValue` va `MaxValue` dan oling (`byte`, `short`, `long`).
2. `aholi` nomli `long` o'zgaruvchi yarating, qiymati sakkiz milliard. Sonni pastki chiziq bilan yozing: `8_000_000_000`.
3. `rang` nomli `int` o'zgaruvchi yarating. Qiymatini o'n oltilik (hexadecimal) literal bilan yozing: `0x` bilan boshlansin.
4. `bayroqlar` nomli `byte` o'zgaruvchi yarating. Qiymatini ikkilik (binary) literal bilan yozing: `0b` bilan boshlansin.
5. Hammasini interpolation bilan chiqaring.

**Test nimani tekshiradi:** natijani harfma-harf; kodda `MinValue`/`MaxValue` ishlatilganini va diapazon sonlari qo'lda yozilmaganini; `long aholi` pastki chiziqli literal bilan, `int rang` `0x` bilan, `byte bayroqlar` `0b` bilan yozilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa17
dotnet test --filter Vazifa17
```
