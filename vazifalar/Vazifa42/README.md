# Vazifa 42. Belgi haqida uch savol

**Video:** 3.18

Foydalanuvchi bitta belgi yozadi. Dastur uchta savolga javob beradi. Savol chiqarmaydi.

`e` yozilsa:

```
Harf: True
Raqam: False
Unli: True
```

Shartlar:

1. Harf: inglizcha `a`-`z` va `A`-`Z`. Raqam: `0`-`9`. Unli: `a`, `e`, `i`, `o`, `u`, katta-kichigi farqsiz.
2. Belgini `Console.Read()` bilan o'qing.
3. Faqat solishtirish, `&&` va `||` ishlating. `if`, ternary va `char.IsLetter` kabi tayyor metodlar ishlatilmaydi.
4. Chegarani raqam bilan emas (`65`), belgi bilan yozing (`'A'`).

**Test nimani tekshiradi:** natijani 6 xil belgida; kodda `&&` va `||` borligini, `if` va `char.Is...` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa42
dotnet test --filter Vazifa42
```
