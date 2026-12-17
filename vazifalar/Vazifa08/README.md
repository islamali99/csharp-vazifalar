# Vazifa 08. Formatlash: chek

**Video:** 4.4

Uchta mahsulot bor:

| Nomi | Soni | Narxi |
|---|---|---|
| Olma | 2 | 12000 |
| Non | 3 | 4000 |
| Sut | 1 | 15500 |

Har bir mahsulot uchun summa = soni × narxi. Jami summani ham **dastur hisoblasin**.

Interpolation bilan chek chiqaring. Ustunlar formati:
- nomi: `,-10` (chapga, 10 joy)
- soni: `,5` (o'ngga, 5 joy)
- summa: `,12:N0` (o'ngga, 12 joy, minglik bilan)

Kutilgan natija:

```
Mahsulot   Soni       Summa
Olma          2      24,000
Non           3      12,000
Sut           1      15,500
Jami                 51,500
Sana: 17.12.2026
```

- Sarlavha qatori: `{"Mahsulot",-10}{"Soni",5}{"Summa",12}`
- Jami qatori: `{"Jami",-10}{"",5}{jami,12:N0}`
- Oxirgi qator: bugungi sana, `dd.MM.yyyy` formatida (`DateTime.Now`).

> Sizning kompyuteringizda minglik ajratgich bo'sh joy bo'lib chiqishi mumkin (`24 000`). Bu xato emas: test o'zi bir xil sozlamada tekshiradi.

**Test nimani tekshiradi:** har bir qatorni harfma-harf, sana formatini va jami summa qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa08
dotnet test --filter Vazifa08
```
