# Vazifa 181. Token tekshiruvchi

**Video:** 20.3

Token haqiqiymi? Buni qo'lda tekshirasiz: imzo, keyin muddat. Tayyor JWT kutubxonasi kerak emas.

Birinchi qator: kalit. Ikkinchisi: hozirgi vaqt, 1970-yildan beri soniyalarda. Qolganlari: tokenlar.

Kiritilsa:

```
sinov-kaliti-juda-uzun-bolsin-32-belgi
1750000000
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhbGkiLCJyb2xlIjoib3F1dmNoaSIsImV4cCI6MTgwMDAwMDAwMH0.uEEmNP_FUGaoEjCjPpJmZm3wnk_GpEHOzJIvrN-M-J0
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJ2YWxpIiwicm9sZSI6ImFkbWluIiwiZXhwIjoxNzAwMDAwMDAwfQ.SNzRIn894eLlqC4kZoS4IZ6XvFFzGtvaeh78OE1Lgcc
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhbGkiLCJyb2xlIjoib3F1dmNoaSIsImV4cCI6MTgwMDAwMDAwMH0.uEEmNP_FUGaoEjCjPpJmZm3wnk_GpEHOzJIvrNAAAAA
salom
```

Natija:

```
ali, oquvchi
muddati o'tgan
imzo noto'g'ri
token emas
```

Shartlar:

1. `TokenTekshiruvchi.cs`: `public class TokenTekshiruvchi(string kalit)`, unda `public string Tekshir(string token, long hozir)`.
2. Tartib: avval tuzilishi (uch bo'lak va o'rtadagisi JSON), keyin imzo, oxirida muddat. Bo'laklari uchta bo'lmasa yoki ochib bo'lmasa, `token emas`.
3. Imzo doim HS256 bilan tekshiriladi. Sarlavhada `"alg":"none"` deb yozilgan bo'lsa ham: aks holda har kim imzosiz token yasaydi.
4. `exp` hozirgi vaqtga teng yoki undan kichik bo'lsa, `muddati o'tgan`.
5. Yaroqli token uchun `sub` va `role` chiqadi.
6. Dastur hech qanday matnda yiqilmasin.

**Test nimani tekshiradi:** o'zi yasagan tokenlarni: boshqa kalit bilan, o'zgartirilgan, imzosiz, eskirgan; tasodifiy matnlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa181
dotnet test --filter Vazifa181
```
