# Vazifa 136. Ob-havo

**Video:** 16.3

Bir qatorda bo'sh joy bilan ajratilgan shahar nomlari kiritiladi. Hamma shaharning haroratini birga so'rang va kiritilgan tartibda chiqaring. Oxirida eng issiq shahar. Teng bo'lsa, birinchi kelgani. Savol chiqarmaydi.

Haqiqiy internet yo'q: `Olish` metodi nomdagi har harf uchun 50 millisekund kutadi va nom uzunligi + 10 ni qaytaradi.

Kiritilsa:

```
Toshkent Buxoro Namangan
```

Natija:

```
Toshkent: 18
Buxoro: 16
Namangan: 18
Eng issiq: Toshkent
```

Shartlar:

1. `ObHavo.cs`: `public static class ObHavo`.
2. `public static async Task<int> Olish(string shahar)`: `await Task.Delay(...)` bilan kutadi.
3. `public static async Task<int[]> Hammasi(string[] shaharlar)`: hammasini birga boshlaydi, javoblar berilgan tartibda.
4. Umumiy vaqt eng uzun nomnikicha bo'lsin, yig'indisicha emas.

**Test nimani tekshiradi:** natijani 3 xil qatorda; 8 ta uzun nom birga so'ralganini vaqtidan; `Olish` qotirmasligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa136
dotnet test --filter Vazifa136
```
