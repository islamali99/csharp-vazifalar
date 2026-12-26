# Vazifa 59. Shajara

**Video:** 8.10

`Odam` turini yarating, uning otasi ham `Odam`. Dastur avval sonni, keyin shuncha ismni o'qiydi: eng kattasidan boshlab, har keyingisi oldingisining farzandi. Oxirgi odamdan boshlab hamma otalarini bitta qatorda chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
3
Olim
Karim
Aziz
```

Natija:

```
Aziz -> Karim -> Olim
```

Shartlar:

1. Yangi `Odam.cs` fayl, ichida `public class Odam`: `Ism` va `public Odam? Ota`.
2. Natijani `Ota` orqali yurib yig'ing. Massiv, ro'yxat va `Reverse` ishlatmang.
3. Son kamida 1.

**Test nimani tekshiradi:** natijani 3 xil shajarada; `Ota` ning turi `Odam` ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa59
dotnet test --filter Vazifa59
```
