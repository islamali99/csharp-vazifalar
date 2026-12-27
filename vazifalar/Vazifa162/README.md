# Vazifa 162. Garderob

**Video:** 18.3

Teatr garderobi. Kiyim topshirasiz, raqam olasiz. Raqamni berasiz, kiyimni qaytarib olasiz.

Har qatorda buyruq, oxirida `tamom`: `topshir <kiyim>`, `ol <raqam>`.

Kiritilsa:

```
topshir qora palto
topshir sariq kurtka
ol 1
ol 1
topshir shlyapa
tamom
```

Natija:

```
Raqam: 1
Raqam: 2
qora palto
Bunday raqam yo'q: 1
Raqam: 1
```

Shartlar:

1. `Garderob.cs`: `public class Garderob`.
2. `int Topshir(string kiyim)`: bo'sh raqamlarning eng kichigini beradi. Raqamlar 1 dan boshlanadi.
3. `string? OlYokiNull(int raqam)`: kiyimni qaytaradi va raqamni bo'shatadi. Yo'q bo'lsa `null`.
4. `string Ol(int raqam)`: xuddi shu ish, lekin yo'q bo'lsa `KeyNotFoundException`. Qidirishni qayta yozmang, `OlYokiNull` ni chaqiring.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; ikkala `Ol` ni alohida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa162
dotnet test --filter Vazifa162
```
