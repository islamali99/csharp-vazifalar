# Vazifa 23. Funksiya yozish

**Video:** 5.1

Uchta funksiya yozing:

| Funksiya | Nima qiladi |
|---|---|
| `void Salomlash(string ism)` | ekranga `Salom, <ism>!` chiqaradi |
| `int Kvadrat(int son)` | sonning kvadratini qaytaradi |
| `int Katta(int a, int b)` | ikki sonning kattasini qaytaradi |

Dastur uchta qator o'qiydi: ism, birinchi son, ikkinchi son. Savol chiqarmaydi. Keyin funksiyalarni chaqiradi.

Foydalanuvchi `Ali`, `7`, `12` deb yozsa, dasturingiz shuni chiqaradi:

```
Salom, Ali!
Kvadrat: 49
Kattasi: 12
```

Shartlar:

1. Kvadrat birinchi sondan hisoblanadi.
2. Kamida bitta funksiyani `=>` bilan yozing.
3. `Math.Max` ishlatmang, `Katta` ni o'zingiz yozing.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; kodda uchala funksiya va `=>` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa23
dotnet test --filter Vazifa23
```
