# Vazifa 62. Foydalanuvchi ruxsatlari

**Video:** 8.13

`Ruxsat` enumini yarating. Dastur uch qator o'qiydi: o'qish, yozish va o'chirish ruxsati bormi (`ha` yoki `yo'q`). Hammasini bitta o'zgaruvchiga yig'adi. Savol chiqarmaydi.

Kiritilsa:

```
ha
yo'q
ha
```

Natija:

```
Ruxsatlar: Oqish, Ochirish
Son: 5
Yozish bormi: False
Oqishsiz: Ochirish
```

Shartlar:

1. Yangi `Ruxsat.cs` fayl, ichida `[Flags] public enum Ruxsat`: `Yoq`, `Oqish`, `Yozish`, `Ochirish`. Boshqa variant qo'shmang.
2. Sonlarini o'zingiz tanlang: har biriga bitta bit, `Yoq` esa nol.
3. Ikkinchi qator: o'zgaruvchining son qiymati.
4. Oxirgi qator: `Oqish` olib tashlangandan keyin nima qoldi.

**Test nimani tekshiradi:** natijani 4 xil kiritishda; `[Flags]` va sonlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa62
dotnet test --filter Vazifa62
```
