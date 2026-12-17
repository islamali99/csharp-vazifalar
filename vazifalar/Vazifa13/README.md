# Vazifa 13. Bo'lish va birlashtirish

**Video:** 4.9

Kodingizni shu 3 qator bilan boshlang:

```csharp
string sana = "17.12.2026";
string xarid = "olma, anor,  nok ,uzum";
string gap = "Bugun  havo   juda yaxshi";
```

Keyin `Split` va `string.Join` ni ishlatib, ekranga aynan shu 7 qatorni chiqaring:

```
Kun: 17
Yil: 2026
Yangi format: 2026-12-17
Mevalar soni: 4
Oxirgi meva: uzum
Ro'yxat: olma | anor | nok | uzum
So'zlar soni: 4
```

Shartlar:

1. Natijalarni qo'lda yozmang: ularni metodlar va indekslar bersin. Interpolation (`$"..."`, 4.3-video) qulay.
2. 1-3-qator: `sana` ni nuqtadan `Split` qiling. 3-qator: `string.Join` bilan, orasiga chiziqcha.
3. 4-6-qator: `xarid` ni vergul belgisidan `Split` qiling, `StringSplitOptions.TrimEntries` bilan (mevalar atrofida bo'sh joylar bor). Soni: `Length`. Oxirgisi: `^1` (4.1-video). Ro'yxat: `string.Join`, orasiga `" | "`.
4. 7-qator: `gap` ni bo'sh joydan `Split` qiling, `StringSplitOptions.RemoveEmptyEntries` bilan (so'zlar orasida bir nechta bo'sh joy bor).

**Test nimani tekshiradi:** natijani harfma-harf; kodda `Split`, `Join`, `Length`, `TrimEntries`, `RemoveEmptyEntries` borligini; `17`, `2026`, `4`, `2026-12-17`, `uzum`, `olma | anor` qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa13
dotnet test --filter Vazifa13
```
