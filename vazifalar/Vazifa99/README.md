# Vazifa 99. Maktabdagi odamlar

**Video:** 12.2

Maktabda o'quvchi ham, o'qituvchi ham bor. Ikkalasi ham odam. Dastur `tamom` gacha qatorlarni o'qiydi va har birini tanishtiradi. Savol chiqarmaydi.

Kiritilsa:

```
oquvchi Ali 15
oqituvchi Nodira 34
tamom
```

Natija:

```
O'quvchi: Ali, 15 yosh
O'qituvchi: Nodira, 34 yosh
```

Shartlar:

1. `Odam.cs`: `public class Odam`, konstruktori `(string kim, string ism, int yosh)`, propertylari `Kim`, `Ism`, `Yosh`.
2. `public string Tanishtir()` faqat `Odam` ichida yoziladi. U matnni qaytaradi, ekranga `Program.cs` chiqaradi.
3. `Oquvchi.cs` va `Oqituvchi.cs`: ikkalasi ham `Odam` dan yasaladi, konstruktori `(string ism, int yosh)`.
4. `Oquvchi` va `Oqituvchi` ichida `Ism` ham, `Tanishtir` ham qaytadan yozilmaydi.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; meros borligini; takror kod yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa99
dotnet test --filter Vazifa99
```
