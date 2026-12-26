# Vazifa 95. Ishlar ro'yxati

**Video:** 9.8

Dastur buyruqlarni birma-bir o'qiydi, `tamom` kelganda to'xtaydi. Boshida ro'yxat bo'sh. Savol chiqarmaydi.

| Buyruq | Nima qiladi |
|---|---|
| `qosh non` | oxiriga qo'shadi |
| `joyla 0 sut` | shu indeksga joylaydi |
| `ochir non` | birinchi uchraganini o'chiradi |
| `qisqa 3` | uzunligi 3 va undan kam hamma nomni o'chiradi |
| `chiqar` | ro'yxatni vergul bilan chiqaradi |

Kiritilsa:

```
qosh non
qosh olma
joyla 0 sut
chiqar
ochir guruch
qisqa 3
chiqar
tamom
```

Natija:

```
sut, non, olma
Topilmadi: guruch
2 ta o'chdi
olma
```

Shartlar:

1. `qosh`, `joyla` va `ochir` muvaffaqiyatli bo'lsa, hech narsa chiqarmaydi.
2. `ochir` topolmasa, `Topilmadi: nom` chiqadi.
3. `joyla` da bunday joy bo'lmasa, `Noto'g'ri joy` chiqadi va ro'yxat o'zgarmaydi. Oxirgi elementdan keyingi joy mumkin: 2 ta element bo'lsa, `joyla 2 un` ishlaydi.
4. `qisqa` doim nechta o'chganini aytadi, `0 ta o'chdi` ham bo'ladi.
5. `chiqar` bo'sh ro'yxatda `Bo'sh` deb chiqaradi.
6. Buyruqlar doim to'g'ri yoziladi, nomlar bitta so'zdan iborat.

**Test nimani tekshiradi:** natijani 6 xil buyruqlar ketma-ketligida; kodda `List<string>` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa95
dotnet test --filter Vazifa95
```
