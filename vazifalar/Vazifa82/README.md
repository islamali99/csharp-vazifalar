# Vazifa 82. Xatoni toping

**Video:** 10.3

Quyidagi dastur sonning nechta raqami borligini va raqamlari yig'indisini hisoblashi kerak. Lekin ichida **ikkita xato** bor.

```csharp
int son = int.Parse(Console.ReadLine() ?? "0");
int soni = 1;
int yigindi = 0;

while(son > 10)
{
    yigindi += son % 10;
    soni++;
    son /= 10;
}

Console.WriteLine($"Raqamlar soni: {soni}");
Console.WriteLine($"Yig'indi: {yigindi}");
```

`1234` yozilsa, shunday chiqishi kerak:

```
Raqamlar soni: 4
Yig'indi: 10
```

Nima qilish kerak:

1. Kodni `Program.cs` ga ko'chiring (`TODO` qatorini o'chiring) va ishga tushiring. Bitta javob to'g'ri, bittasi noto'g'ri chiqadi.
2. `while` qatoriga breakpoint qo'ying, `F10` bilan yuring. Har aylanishdan keyin `son`, `soni` va `yigindi` ga qarang. Qaysi raqam qo'shilmay qoldi?
3. Ikkala xatoni tuzating. Dasturni qaytadan yozmang.
4. `10` va `7` ni ham sinab ko'ring.

Son doim musbat. Savol chiqarmaydi.

**Test nimani tekshiradi:** natijani 1234, 10, 7, 100 va 999999999 da.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa82
dotnet test --filter Vazifa82
```
