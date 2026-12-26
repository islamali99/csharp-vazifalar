# Vazifa 101. Maxfiy hujjat

**Video:** 12.4

Bu vazifada yashirishning xavfini ko'rasiz. Oddiy hujjat matnini ko'rsatadi, maxfiy hujjat esa yulduzcha ko'rsatishi kerak. Dastur bitta qator o'qiydi, undan bitta maxfiy hujjat yaratadi va uni ikki xil havola orqali chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
Kod 4512
```

Natija:

```
********
Kod 4512
```

Birinchi qator `MaxfiyHujjat` havolasidan, ikkinchisi `Hujjat` havolasidan. Ko'rdingizmi, sir ochilib qoldi. Keyingi videoda buni `override` bilan tuzatamiz.

Shartlar:

1. `Hujjat.cs`: `public class Hujjat`, konstruktori `(string matn)`, metodi `public string Korsat()`, u matnni qaytaradi.
2. `MaxfiyHujjat.cs`: `Hujjat` dan yasaladi, konstruktori `(string matn)`. Unda ham `Korsat` bor, u matn uzunligicha `*` qaytaradi.
3. Yashirish ataylab: `new` so'zi yozilgan, ogohlantirish chiqmaydi. `virtual` va `override` ishlatilmaydi.
4. Obyekt bitta, unga ikkita o'zgaruvchi qaraydi.

**Test nimani tekshiradi:** natijani 3 xil matnda; `new` yozilganini; obyekt bitta ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa101
dotnet test --filter Vazifa101
```
