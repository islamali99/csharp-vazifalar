# Vazifa 04. Reference type: Talaba

**Video:** 3.5

`Program.cs` da bo'sh `Talaba` class'i bor. Unga maydon qo'shing:

```csharp
public int Vazn;
```

Keyin:
1. `birinchi` degan talaba yarating (`new` bilan) va uning vaznini `50` qiling.
2. `ikkinchi` degan o'zgaruvchi yarating va unga `birinchi` ni bering: `Talaba ikkinchi = birinchi;`
3. `ikkinchi` ning vaznini `55` qiling.
4. Ekranga **`birinchi`** ning vaznini chiqaring.

Natija nima chiqadi va nega? (3.5-videoni eslang.)

**Test nimani tekshiradi:** `Vazn` maydoni borligini, `new Talaba()` faqat bir marta yozilganini va natijani.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa04
dotnet test --filter Vazifa04
```
