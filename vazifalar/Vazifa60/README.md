# Vazifa 60. Svetofor

**Video:** 8.11

`Chiroq` enumini yarating. Dastur bitta butun son o'qiydi va shu chiroqda nima qilishni aytadi. Savol chiqarmaydi.

`0` yozilsa:

```
Qizil: to'xtang
```

`7` yozilsa:

```
Bunday chiroq yo'q
```

Shartlar:

1. Yangi `Chiroq.cs` fayl, ichida `public enum Chiroq`: `Qizil`, `Sariq`, `Yashil`, shu tartibda.
2. Javoblar: `Qizil: to'xtang`, `Sariq: tayyorlaning`, `Yashil: yuring`.
3. Boshqa son kelsa: `Bunday chiroq yo'q`.
4. Shartlarda son emas, `Chiroq.Qizil` kabi nomlar tursin.

**Test nimani tekshiradi:** natijani 5 xil sonda, manfiyda ham; enumning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa60
dotnet test --filter Vazifa60
```
