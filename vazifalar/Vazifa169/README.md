# Vazifa 169. Yurak urishi

**Video:** 18.17

Fonda uradigan yurak. Kerakli songa yetganda dasturning o'zini to'xtatadi.

Birinchi va yagona qator: necha marta urishi.

Kiritilsa:

```
3
```

Natija:

```
Urish 1
Urish 2
Urish 3
To'xtadi
```

Shartlar:

1. `Yurak.cs`: `public class Yurak(TimeSpan oraliq, Action<int> urish) : BackgroundService`.
2. Birinchi urish darrov, keyingilari har `oraliq` da. `urish` ga nechanchi urish ekani beriladi: 1, 2, 3...
3. `urish` ichida xato chiqsa, yurak to'xtamaydi, keyingisiga o'tadi. Xatolar soni: `public int Xatolar { get; }`.
4. Dastur to'xtatilsa, yurak ham darrov to'xtaydi.
5. `Program.cs`: `Host.CreateApplicationBuilder()`, oraliq 100 millisekund. Songa yetganda `IHostApplicationLifetime` ning `StopApplication()` metodi chaqiriladi, `To'xtadi` esa `Run` dan keyin yoziladi. Ekranda host yozuvlari ko'rinmasin: `builder.Logging.ClearProviders()`.

Paket loyihaga oldindan ulangan. Konstruktorida oddiy qiymatlar bor class shunday qo'shiladi: `builder.Services.AddHostedService(x => new Yurak(...))`, `x.GetRequiredService<...>()` ham shu yerda ishlaydi.

**Test nimani tekshiradi:** natijani 2 xil sonda; `Yurak` ni hostsiz: birinchi urish, xatodan keyin davom etishi, to'xtashi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa169
dotnet test --filter Vazifa169
```
