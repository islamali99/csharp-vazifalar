# Vazifa 69. Navbat

**Video:** 8.20

O'zingizning bog'langan ro'yxatingizni yozing: `Navbat`. Dastur ismlarni o'qiydi, `tamom` so'zida to'xtaydi. Navbatni va undagi odamlar sonini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
Ali
Vali
Sora
tamom
```

Natija:

```
Ali -> Vali -> Sora
Navbatda: 3
```

`tamom` yozilsa:

```
Navbat bo'sh
Navbatda: 0
```

Shartlar:

1. Yangi `Navbat.cs` fayl, ichida `public class Navbat`.
2. Metodlari: `public void Qosh(string ism)`, `public int Soni` (faqat o'qiladi) va `ToString`.
3. Ichida tugunlar zanjiri bo'lsin: har bir tugun keyingisini biladi.
4. Massiv, `List`, `Queue` va boshqa tayyor to'plamlar ishlatilmaydi.

**Test nimani tekshiradi:** natijani 3 xil navbatda; ichida zanjir borligini va 1000 ta ism bilan ishlashini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa69
dotnet test --filter Vazifa69
```
