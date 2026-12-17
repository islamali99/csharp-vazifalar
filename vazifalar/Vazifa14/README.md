# Vazifa 14. Tekislash va solishtirish

**Video:** 4.10

Kodingizni shu 7 qator bilan boshlang:

```csharp
string kod = "42";
string mahsulot = "Olma";
string narx = "5000";
string login1 = "Admin";
string login2 = "admin";
string ism1 = "Bobur";
string ism2 = "Aziz";
```

Keyin string metodlarini ishlatib, ekranga aynan shu 7 qatorni chiqaring:

```
Kod: 00042
[Olma......][  5000]
== natijasi: False
Equals (farqsiz): True
Compare: 1
CompareTo: -1
Ordinal: -32
```

Shartlar:

1. Natijalarni qo'lda yozmang: ularni metodlar qaytarsin. Interpolation (`$"..."`, 4.3-video) qulay.
2. 1-qator: `kod` ni `PadLeft` bilan 5 xonaga, nollar bilan to'ldiring.
3. 2-qator: `mahsulot` ni `PadRight` bilan 10 belgigacha nuqtalar bilan, `narx` ni `PadLeft` bilan 6 belgigacha bo'sh joy bilan.
4. 3-qator: `login1 == login2`.
5. 4-qator: `string.Equals` va `StringComparison.OrdinalIgnoreCase` bilan `login1` va `login2`.
6. 5-qator: `string.Compare(ism1, ism2)`. 6-qator: `ism2.CompareTo(ism1)`.
7. 7-qator: `string.Compare(login1, login2, StringComparison.Ordinal)`. Nega -32 chiqqanini o'ylab ko'ring: "A" va "a" ning kodlari qancha?

**Test nimani tekshiradi:** natijani harfma-harf; kodda `PadLeft`, `PadRight`, `==`, `Equals`, `OrdinalIgnoreCase`, `Compare`, `CompareTo`, `StringComparison.Ordinal` borligini; `True`, `False`, `00042`, `1`, `-1`, `32`, tayyor nuqtalar va bo'sh joylar qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa14
dotnet test --filter Vazifa14
```
