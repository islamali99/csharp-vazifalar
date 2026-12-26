# Vazifa 105. To'lov turlari

**Video:** 12.8

Do'konda uch xil to'lov bor, har birining qo'shimcha haqi (komissiyasi) har xil:

| Buyruq | Class | Komissiya |
|---|---|---|
| `naqd 5000` | `Naqd` | yo'q, 0 |
| `karta 5000` | `Karta` | summaning 1 foizi: `summa / 100` |
| `chet 5000` | `ChetKarta` | summaning 3 foizi va yana 500 |

Dastur `tamom` gacha o'qiydi, har to'lovda xaridor jami qancha berishini, oxirida hamma komissiya yig'indisini chiqaradi. Savol chiqarmaydi. Hamma son butun.

Kiritilsa:

```
naqd 5000
karta 5000
chet 10000
tamom
```

Natija:

```
Naqd: 5000
Karta: 5050
Chet karta: 10800
Komissiya: 850
```

Shartlar:

1. `ITolov.cs`: `public interface ITolov`, ichida `string Nom { get; }` va `int Komissiya(int summa)`.
2. `Naqd`, `Karta`, `ChetKarta`: har biri o'z faylida, `ITolov` ni bajaradi, konstruktorida parametr yo'q. Bir-biridan yasalmaydi.
3. 3 foiz: `summa * 3 / 100`.
4. Hisoblash bitta joyda, `ITolov` turidagi o'zgaruvchi orqali yoziladi.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; `ITolov` interface ekanini; uchala class uni bajarishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa105
dotnet test --filter Vazifa105
```
