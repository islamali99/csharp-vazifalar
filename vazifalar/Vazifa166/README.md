# Vazifa 166. Hayvonot bog'i

**Video:** 18.10

Hamma qush ham uchmaydi. `Uch()` ni otaga yozsangiz, pingvin xato tashlaydi.

Har qatorda hayvon turi va ismi, keyin `uch` yoki `suz` buyruqlari, oxirida `tamom`. Buyruq shu paytgacha qo'shilganlarning hammasiga tegishli.

Kiritilsa:

```
burgut Qiron
pingvin Pinga
ordak Donald
uch
suz
tamom
```

Natija:

```
Qiron uchdi
Donald uchdi
Pinga suzdi
Donald suzdi
```

Hech kim topilmasa: `Hech kim`.

Shartlar:

1. `Hayvon.cs`: `public abstract class Hayvon`, ichida `Ismi`. Unda `Uch` ham, `Suz` ham yo'q.
2. `IUchadi`: `string Uch()`. `ISuzadi`: `string Suz()`.
3. `Burgut` faqat uchadi, `Pingvin` faqat suzadi, `Ordak` ikkalasini ham qila oladi. Uchalasi `Hayvon` dan meros oladi.
4. Hech qayerda `NotSupportedException` va `NotImplementedException` yo'q.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; kim qaysi interfeysni bajarishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa166
dotnet test --filter Vazifa166
```
