# Vazifa 167. Omadli o'yin

**Video:** 18.11

Qur'a: ro'yxatdan bir nechta g'olib tanlanadi. Tasodifni sinab bo'lmaydi, shuning uchun uni ham tashqaridan olamiz.

Birinchi qator: nechta g'olib. Keyin ismlar, oxirida `tamom`.

Kiritilsa:

```
2
Ali
Vali
Soli
tamom
```

Natija:

```
1. Soli
2. Ali
```

Natija har safar har xil, bu bitta misol. G'olib takrorlanmaydi. So'ralgani ismlardan ko'p bo'lsa: `Ismlar yetmaydi`.

Shartlar:

1. `ITasodif.cs`: `public interface ITasodif`, ichida `int Son(int chegara)`: 0 dan boshlab, `chegara` ning o'zi kirmaydi.
2. `HaqiqiyTasodif.cs`: uni `Random.Shared` bilan bajaradi.
3. `Qura.cs`: `public class Qura(ITasodif tasodif)`, ichida `List<string> Goliblar(IEnumerable<string> ismlar, int nechta)`. Har safar `Son(qolganlar soni)` so'raladi, shu o'rindagi ism olinadi va ro'yxatdan chiqariladi, qolganlarning tartibi buzilmaydi. Yetmasa, `ArgumentException`.
4. `Qura.cs` da `Random` yo'q. Berilgan ro'yxat o'zgarmaydi.

**Test nimani tekshiradi:** dastur natijasini; `Qura` ga soxta tasodif berib, aniq kim yutishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa167
dotnet test --filter Vazifa167
```
