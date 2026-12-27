# Vazifa 170. Qatlamli sozlama

**Video:** 18.19

`Configuration` ning kichkina nusxasi: qatlamlar ustma-ust tushadi, qiymat qayerdan kelgani ham ma'lum.

Avval qatlamlar: `[nomi]` qatori, keyin uning `kalit=qiymat` qatorlari. `tamom` dan keyin kalitlar so'raladi, oxirida yana `tamom`.

Kiritilsa:

```
[fayl]
Dokon:Nomi=Guliston
Dokon:Chegirma=5
[muhit]
Dokon__Chegirma=10
[buyruq]
--dokon:chegirma=15
tamom
Dokon:Chegirma
DOKON:NOMI
Dokon:Manzil
tamom
```

Natija:

```
15 (buyruq)
Guliston (fayl)
topilmadi
```

Shartlar:

1. `Sozlama.cs`: `public class Sozlama`. `void Qatlam(string nomi, IEnumerable<string> qatorlar)`: keyin qo'shilgan qatlam oldingisidan ustun.
2. `string? Ol(string kalit)` va `string? Manba(string kalit)`: yo'q bo'lsa `null`.
3. Kalitning uch xil yozilishi bitta kalit: `Dokon:Nomi`, `Dokon__Nomi`, `--Dokon:Nomi`. Katta-kichik harfning farqi yo'q.
4. Qiymatning ichida `=` bo'lishi mumkin: `Havola=https://a.uz?x=1`. Bo'sh qiymat ham qiymat: `Nomi=` oldingisini bosib ketadi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; `Sozlama` ni alohida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa170
dotnet test --filter Vazifa170
```
