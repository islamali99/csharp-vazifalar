# Vazifa 159. Harorat o'zgarsa

**Video:** 13.11

Ikkita xona bor: `Oshxona` va `Sinf`. Harorat o'zgarsa, xona xabar beradi. Ikkalasiga bitta metod obuna bo'ladi.

Har qatorda xona va harorat, oxirida `tamom`.

Kiritilsa:

```
Oshxona 20
Sinf 22
Oshxona 25
Sinf 22
Oshxona 24
tamom
```

Natija:

```
Oshxona: 20 -> 25
Oshxona: 25 -> 24
```

Shartlar:

1. `HaroratArgs.cs`: `public class HaroratArgs(int eski, int yangi) : EventArgs`, `Eski` va `Yangi` faqat o'qiladi.
2. `Xona.cs`: `public class Xona(string nom)`, `Nom` faqat o'qiladi.
3. `public event EventHandler<HaroratArgs>? Ozgardi`.
4. `public void Olchov(int daraja)`: birinchi o'lchov faqat eslab qolinadi. Keyin harorat oldingisidan farq qilsa, xabar beradi. Bir xil bo'lsa, jim turadi. `0` ham oddiy harorat.
5. Xona nomini obunachi `sender` dan oladi.

**Test nimani tekshiradi:** natijani 4 xil o'lchovda; `sender` va args to'g'ri kelganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa159
dotnet test --filter Vazifa159
```
