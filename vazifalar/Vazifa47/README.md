# Vazifa 47. Qutida nima bor?

**Video:** 7.4

`Tavsifla` nomli funksiya yozing: `object?` oladi, `string` qaytaradi. Keyin quyidagi besh qiymatni shu tartibda berib, natijalarni chiqaring: `41`, `"olma"`, `true`, `null`, `2.5`.

Natija:

```
int: 42
string: 4 belgi
bool: True
null
boshqa: Double
```

Shartlar:

1. `int` bo'lsa, bittaga oshirib chiqaring.
2. `string` bo'lsa, uzunligini chiqaring.
3. `null` uchun alohida holat bo'lsin.
4. Qolgan turlar uchun tur nomi: `quti.GetType().Name`.
5. `(int)` kabi majburiy aylantirish ishlatilmaydi.

**Test nimani tekshiradi:** besh qatorli natijani; funksiyani boshqa qiymatlar bilan; kodda `(int)` va `(string)` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa47
dotnet test --filter Vazifa47
```
