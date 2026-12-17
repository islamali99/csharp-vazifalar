# Vazifa 10. Maxsus belgilar: escape va verbatim

**Video:** 4.6

Ekranga aynan shu 4 qatorni chiqaring:

```
Papka: C:\Darslar\Vazifa10
Ustoz: "Kodni o'qing!" dedi.
Ism	Yosh
Ali	16
```

Shartlar:

1. 1-qatordagi yo'lni **verbatim string** (`@"..."`) bilan yozing.
2. 2-qatordagi qo'shtirnoqlarni **escape** (`\"`) bilan yozing.
3. 3- va 4-qatorni **bitta** `Console.WriteLine` bilan chiqaring: qatorlar orasida `\n`, so'zlar orasida `\t` (tab).

**Test nimani tekshiradi:** natijani harfma-harf, kodda `@"`, `\"`, `\n` va `\t` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa10
dotnet test --filter Vazifa10
```
