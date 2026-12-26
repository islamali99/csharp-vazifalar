# Vazifa 67. Kutubxona

**Video:** 8.18

`Kitob` recordini yarating. Dastur avval sonni, keyin shuncha kitobni o'qiydi: `nomi;muallifi;yili`. Bir xil kitob ikkinchi marta kelsa, uni qayta qo'shmaydi. Savol chiqarmaydi.

Kiritilsa:

```
3
Alpomish;Xalq;1998
Sariq devni minib;X. To'xtaboyev;1968
Alpomish;Xalq;1998
```

Natija:

```
Qo'shildi: Alpomish
Qo'shildi: Sariq devni minib
Bor edi: Alpomish
Jami: 2
Kitob { Nomi = Alpomish, Muallif = Xalq, Yil = 2027 }
```

Shartlar:

1. Yangi `Kitob.cs` fayl: `public record Kitob(string Nomi, string Muallif, int Yil);`
2. Hamma qiymati teng bo'lsa, bu o'sha kitob. Nomi bir xil, yili boshqa bo'lsa, yangi kitob.
3. Kitoblarni `==` bilan solishtiring, qiymatlarini bittalab emas.
4. Oxirgi qator: birinchi kitobning 2027-yilgi nashri. Uni `with` bilan yarating, matnini `record` ning o'zi beradi.
5. Son kamida 1.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `Kitob` rostdan `record` ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa67
dotnet test --filter Vazifa67
```
