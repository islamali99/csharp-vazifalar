# Vazifa 188. Xona band

**Video:** 22.6

Jadval tuzildi. Bir xonaga bir vaqtda ikki guruh tushib qolmaganmi? Dastur topsin.

Har qator: guruh, xona, kunlar, boshlanishi, davomiyligi (daqiqa).

Kiritilsa:

```
C# 1 | 101 | Du Cho Ju | 14:00 | 90
Ingliz tili | 101 | Se Ju | 15:00 | 60
Robototexnika | 101 | Du Ju | 15:30 | 90
Matematika | 102 | Du Cho Ju | 14:00 | 90
```

Natija:

```
101-xona: C# 1 va Ingliz tili (Ju)
101-xona: Ingliz tili va Robototexnika (Ju)
```

Shartlar:

1. Bir dars tugagan daqiqada ikkinchisi boshlansa, urishmaydi.
2. Urishish uchun xona ham, vaqt ham, kamida bitta kun ham umumiy bo'lsin.
3. Qavsda umumiy kunlar hafta tartibida: `Du Se Cho Pay Ju Sha Yak`.
4. Juftliklar kiritilgan tartibda: avval birinchi guruhning hamma urishishlari, keyin ikkinchisiniki. Har juftlik bir marta.
5. Urishish bo'lmasa: `Hammasi joyida`.
6. Dars yarim tunda (24:00) tugashi mumkin, undan o'tmaydi.
7. Kiritish bo'sh qator bilan yoki matn tugashi bilan tugaydi.

**Test nimani tekshiradi:** ketma-ket darslarni, biri ikkinchisining ichida turganini, uchta guruhni, yarim tunda tugaydigan darsni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa188
dotnet test --filter Vazifa188
```
