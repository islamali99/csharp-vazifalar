# Vazifa 50. Vaqt turi

**Video:** 8.1

Yangi tur yarating: `Vaqt`. Dastur ikki qator o'qiydi: soat va daqiqa. Vaqtni ekranga chiqaradi, nusxasini oladi, nusxaning soatini `0` qiladi va ikkalasini ham chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
8
5
```

Natija:

```
08:05
08:05
00:05
```

Shartlar:

1. Yangi `Vaqt.cs` fayl yarating, ichida `public struct Vaqt`.
2. Ichida `public int Soat`, `public int Daqiqa` (ikkalasi `{ get; set; }`) va `public void ChopEtish()`.
3. Chiqish: ikki xonali, `08:05`. Maslahat: `{Soat:D2}`.
4. Tartib: asl vaqt, keyin yana asl vaqt (nusxa o'zgargandan so'ng), keyin nusxa.

**Test nimani tekshiradi:** natijani 3 xil vaqtda; `Vaqt` rostdan `struct` ekanini va a'zolarini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa50
dotnet test --filter Vazifa50
```
