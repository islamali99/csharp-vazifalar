# Vazifa 104. Xodimlar maoshi

**Video:** 12.7

Korxonada uch xil xodim bor, maoshi har xil hisoblanadi:

| Buyruq | Xodim | Maosh |
|---|---|---|
| `oylik Ali 5000` | `Oylikchi` | aytilgan summa |
| `soat Vali 40 30` | `Soatbay` | soat * bir soat narxi |
| `sotuv Guli 2000 10000` | `Sotuvchi` | oylik + savdoning 10 foizi |

Dastur `tamom` gacha o'qiydi, har xodimning maoshini va oxirida jamini chiqaradi. Savol chiqarmaydi. Hamma son butun.

Kiritilsa:

```
oylik Ali 5000
soat Vali 40 30
sotuv Guli 2000 10000
tamom
```

Natija:

```
Ali: 5000
Vali: 1200
Guli: 3000
Jami: 9200
```

Shartlar:

1. `Xodim.cs`: `public abstract class Xodim`, konstruktori `(string ism)`, propertysi `Ism`.
2. `Xodim` ichida `public abstract int Maosh()` va oddiy `public string Hisobot()`. `Hisobot` matnni qaytaradi (`Ali: 5000`) va faqat shu yerda yoziladi.
3. `Oylikchi(string ism, int oylik)`, `Soatbay(string ism, int soat, int narx)`, `Sotuvchi(string ism, int oylik, int savdo)`: har biri `Maosh` ni `override` qiladi.
4. 10 foiz: `savdo / 10`.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; `Xodim` va `Maosh` abstract ekanini; `Hisobot` takrorlanmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa104
dotnet test --filter Vazifa104
```
