# Vazifa 73. Bank hisoblari

**Video:** 8.24

`Hisob` turini yarating. Dastur `Ali 500` kabi qatorlarni o'qiydi, `tamom` da to'xtaydi. Har bir hisobga navbatdagi raqamni o'zi beradi. Savol chiqarmaydi.

Kiritilsa:

```
Ali 500
Vali 300
tamom
```

Natija:

```
1-hisob: Ali, 500 so'm
2-hisob: Vali, 300 so'm
Hisoblar: 2
Jami: 800 so'm
```

Shartlar:

1. Yangi `Hisob.cs` fayl, ichida `public class Hisob`: `Raqam`, `Egasi`, `Pul`.
2. `public static int Soni` va `public static int Jami`: hamma hisoblar uchun bitta. Konstruktorda oshadi.
3. `public static Hisob Parse(string matn)`: `Ali 500` dan hisob yaratadi.
4. `ToString`: `1-hisob: Ali, 500 so'm`.
5. `Program.cs` da alohida hisoblagich yo'q, `Hisob.Soni` va `Hisob.Jami` ishlatiladi.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `static` a'zolarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa73
dotnet test --filter Vazifa73
```
