# Vazifa 138. So'z sanagich

**Video:** 16.5

Birinchi qatorda matnlar soni, keyin har qatorda bitta matn. Har matnni alohida ishchi sanaydi, natija esa bitta umumiy lug'atda. Katta-kichik harf farqlanmaydi. Ko'p uchragani birinchi, teng bo'lsa alifbo bo'yicha. Savol chiqarmaydi.

Kiritilsa:

```
2
Olma nok olma
nok OLMA uzum
```

Natija:

```
olma: 3
nok: 2
uzum: 1
```

Shartlar:

1. `Sanagich.cs`: `public static class Sanagich`.
2. `public static async Task<ConcurrentDictionary<string, int>> Sana(string[] matnlar)`: har matn uchun alohida `Task.Run`.
3. So'zlar bo'sh joy bilan ajratilgan, lug'atda kichik harf bilan (`ToLowerInvariant`).
4. Bitta ham so'z yo'qolmaydi: yuz minglab so'zda ham son aniq.

**Test nimani tekshiradi:** natijani 3 xil matnda; 8 ta matn, jami 800 000 so'zni sanab, birortasi yo'qolmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa138
dotnet test --filter Vazifa138
```
