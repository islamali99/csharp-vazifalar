# Vazifa 192. Bitta ombor, ikki xil narsa

**Video:** 15.13

Maktab kutubxonasida kitoblar ham, o'quvchilar ham bor. Kitobning kaliti ISBN, o'quvchiniki telefon raqami. Saqlash va o'chirish metodlari esa bitta bo'lsin.

Buyruqlar, har qatorda bittadan:

| Buyruq | Nima qiladi |
|---|---|
| `kitob \| ISBN \| nomi \| narxi` | saqlaydi. Shu ISBN bor bo'lsa, eskisining **o'rniga** qo'yadi |
| `oquvchi \| telefon \| ismi` | saqlaydi. Shu telefon bor bo'lsa, eskisining o'rniga qo'yadi |
| `ochir \| kitob \| ISBN` yoki `ochir \| oquvchi \| telefon` | o'chiradi: `O'chirildi` yoki `Topilmadi` |

Kiritilsa:

```
kitob | 978-1 | Alpomish | 45000
kitob | 978-2 | Shum bola | 30000
oquvchi | 901234567 | Ali
kitob | 978-1 | Alpomish | 50000
ochir | oquvchi | 911111111
```

Natija:

```
Topilmadi
Kitoblar: 2
978-1 Alpomish 50000
978-2 Shum bola 30000
O'quvchilar: 1
901234567 Ali
```

Shartlar:

1. `RoyxatKengaytmasi.cs`: `public static class RoyxatKengaytmasi`, ichida ikkita metod:
   - `public static void Saqla<T, TKey>(this List<T> royxat, T yangi, Func<T, TKey> kalit)`
   - `public static bool Ochir<T, TKey>(this List<T> royxat, TKey k, Func<T, TKey> kalit)`
2. Yangilangan narsa ro'yxatdagi o'z joyida qoladi.
3. `Ochir` ro'yxatning o'zini o'zgartiradi. Hech narsa topilmasa, `false`.
4. Kalit `null` bo'lsa ham metodlar yiqilmaydi.
5. Kiritish bo'sh qator bilan yoki matn tugashi bilan tugaydi.

**Test nimani tekshiradi:** dasturni va ikkala metodni alohida, `null` kalit bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa192
dotnet test --filter Vazifa192
```
