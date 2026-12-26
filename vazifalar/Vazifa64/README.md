# Vazifa 64. Bugun qanday kun?

**Video:** 8.15

Dastur sanani o'qiydi (`2027-03-21` ko'rinishida) va u qanday kun ekanini aytadi. Savol chiqarmaydi.

`2027-03-21` yozilsa:

```
Navro'z
```

`2027-01-02` yozilsa:

```
Dam olish kuni
```

`salom` yozilsa:

```
Sana noto'g'ri
```

Shartlar:

1. 1-yanvar: `Yangi yil`. 21-mart: `Navro'z`. 1-sentabr: `Mustaqillik kuni`.
2. Shanba va yakshanba: `Dam olish kuni`. Bayram shu kunga tushsa, bayram nomi chiqadi.
3. Qolgan kunlar: `Ish kuni`.
4. Sanani shunday o'qing: `DateTime.TryParse(Console.ReadLine(), out DateTime sana)`.
5. Kunlarni property pattern bilan tekshiring: `{ Month: ..., Day: ... }`.

**Test nimani tekshiradi:** natijani 8 xil sanada; kodda property pattern borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa64
dotnet test --filter Vazifa64
```
