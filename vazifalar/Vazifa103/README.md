# Vazifa 103. Seyf

**Video:** 12.6

Seyf parol bilan ochiladi. Ketma-ket uch marta xato kiritilsa, bloklanadi va endi to'g'ri parol ham yordam bermaydi. Birinchi qator seyfning paroli, keyingilari urinishlar, `tamom` da to'xtaydi. Har urinishga bitta qator javob chiqadi. Savol chiqarmaydi.

Kiritilsa:

```
olma
nok
olma
anor
uzum
behi
olma
tamom
```

Natija:

```
Xato parol
Ochildi
Xato parol
Xato parol
Bloklandi
Bloklandi
```

To'g'ri parol xatolar sanog'ini nolga qaytaradi. Uchinchi xatoning javobi darrov `Bloklandi`.

Shartlar:

1. `Seyf.cs`: `public class Seyf`, konstruktori `(string parol)`.
2. `public string Och(string urinish)`: `Ochildi`, `Xato parol` yoki `Bloklandi` qaytaradi.
3. Tashqariga faqat `Och` ochiq. Parol ham, sanoq ham `private`, ularni ko'rsatadigan property yo'q.
4. Qoidani `Program.cs` emas, `Seyf` ning o'zi biladi.

**Test nimani tekshiradi:** natijani 4 xil suhbatda; tashqaridan `Och` dan boshqa hech narsa ko'rinmasligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa103
dotnet test --filter Vazifa103
```
