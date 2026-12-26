# Vazifa 65. Buyruqlar

**Video:** 8.16

Dastur buyruqlarni birma-bir o'qiydi va har biriga bitta qator javob beradi. `chiq` kelganda to'xtaydi. Savol chiqarmaydi.

Kiritilsa:

```
qosh 5 7
ayir 5 7
salom Ali
qosh 5 x
raqs
chiq
```

Natija:

```
12
-2
Salom, Ali!
Son kerak
Bunday buyruq yo'q
Xayr!
```

Shartlar:

1. `qosh a b` va `ayir a b`: ikkita butun son. Ikkita so'z bor, lekin son bo'lmasa: `Son kerak`.
2. `salom ism`: `Salom, Ali!`.
3. `chiq`: `Xayr!`, keyin dastur tugaydi.
4. Boshqa hamma narsa, bo'sh qator va `qosh 5` ham: `Bunday buyruq yo'q`.
5. So'zlar orasida ortiqcha bo'sh joy bo'lishi mumkin.
6. Buyruqlarni list pattern bilan ajrating: `["qosh", var a, var b]`.

**Test nimani tekshiradi:** natijani 3 xil suhbatda; kodda list pattern borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa65
dotnet test --filter Vazifa65
```
