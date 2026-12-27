# Vazifa 165. To'lov usullari

**Video:** 18.8

Kassa har xil to'lovni qabul qiladi. Ertaga yangisi qo'shiladi, kassaning kodi esa o'zgarmaydi.

Har qatorda usul va summa, oxirida `tamom`.

Kiritilsa:

```
naqd 50000
karta 50000
nasiya 50000
kripto 50000
tamom
```

Natija:

```
naqd: 50000
karta: 50500
nasiya: 56000
Bunday usul yo'q: kripto
```

Naqd: o'zi. Karta: 1 foiz ustama, tiyini tashlab yuboriladi. Nasiya: 10 foiz va 1000 so'm.

Shartlar:

1. `ITolov.cs`: `public interface ITolov`, ichida `string Nomi { get; }` va `int Jami(int summa)`.
2. Har usul alohida class: `Naqd`, `Karta`, `Nasiya`.
3. `Kassa.cs`: `public class Kassa(IEnumerable<ITolov> usullar)`, ichida `string Hisobla(string nomi, int summa)`: natija qatorini qaytaradi.
4. `Kassa.cs` da birorta usulning nomi ham, `switch` ham yo'q.

**Test nimani tekshiradi:** natijani 2 xil kiritishda; kassaga siz ko'rmagan yangi to'lov usulini berib ko'radi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa165
dotnet test --filter Vazifa165
```
