# Vazifa 98. Ikki jangchi

**Video:** 12.1

Ikki jangchi navbat bilan emas, buyruq bilan uradi. Birinchi ikki qatorda jangchilar: ismi va kuchi. Keyingi har qatorda kim urgani yoziladi. Har zarbadan keyin raqibning ismi va qolgan joni chiqadi. Boshida har birining joni 100. Savol chiqarmaydi.

Kiritilsa:

```
Ali 40
Vali 30
Ali
Vali
Ali
Ali
```

Natija:

```
Vali: 60
Ali: 70
Vali: 20
Vali: 0
Ali yutdi
```

Shartlar:

1. `Jangchi.cs`: `public class Jangchi`, konstruktori `(string ism, int kuch)`.
2. `Ism`, `Kuch` va `Jon` propertylari. `Jon` ni tashqaridan o'zgartirib bo'lmaydi.
3. `public void Ur(Jangchi raqib)`: raqibning jonini o'z kuchicha kamaytiradi. Jon 0 dan pastga tushmaydi.
4. Raqibning joni 0 bo'lsa, `<ism> yutdi` chiqadi va dastur tugaydi.
5. Hech kim yutmasdan `tamom` kelsa, `Durang` chiqadi.

Ismlar har xil va bitta so'zdan iborat, kuch musbat son.

**Test nimani tekshiradi:** natijani 4 xil jangda; `Jon` yopiqligini; `Ur` faqat raqibga ta'sir qilishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa98
dotnet test --filter Vazifa98
```
