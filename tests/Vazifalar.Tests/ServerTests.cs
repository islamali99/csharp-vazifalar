using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vazifalar.Tests;

/// <summary>Gives every test its own temporary folder and stops the servers it started.</summary>
public abstract class ServerTest
{
    private readonly List<ServerRunner> servers = [];

    private protected string Papka { get; } = ServerRunner.NewFolder();

    [TestCleanup]
    public void Yop()
    {
        servers.ForEach(s => s.Dispose());
        ServerRunner.DeleteFolder(Papka);
    }

    private protected async Task<ServerRunner> Yoq(string project, params (string Nom, string? Qiymat)[] settings)
    {
        var server = await ServerRunner.Start(project, Papka, settings);
        servers.Add(server);
        return server;
    }

    private protected static void Kod(HttpStatusCode kutilgan, Javob javob, string nima)
        => Assert.AreEqual((int)kutilgan, (int)javob.Kod, $"{nima}: status kod boshqa. Javob: `{javob.Tana}`");

    private protected static void Matn(string kutilgan, Javob javob, string nima)
    {
        Kod(HttpStatusCode.OK, javob, nima);
        Assert.AreEqual(kutilgan, javob.Matn, nima);
    }

    /// <summary>Compares JSON by value: spaces and the order of fields do not matter.</summary>
    private protected static void Json(string kutilgan, Javob javob, string nima)
        => Assert.IsTrue(
            JsonElement.DeepEquals(JsonSerializer.Deserialize<JsonElement>(kutilgan), javob.Json),
            $"{nima}\nKutilgan natija: {kutilgan}\nSizning natijangiz: {javob.Tana}");

    private protected static void Manzil(string kutilgan, Javob javob)
        => Assert.IsTrue(
            javob.Xabar.Headers.Location?.OriginalString.EndsWith(kutilgan, StringComparison.OrdinalIgnoreCase) ?? false,
            $"`Location` `{kutilgan}` bo'lsin, sizda `{javob.Xabar.Headers.Location}`.");
}

[TestClass]
public sealed class Vazifa144Tests : ServerTest
{
    [TestMethod]
    public async Task Javoblar()
    {
        var server = await Yoq("Vazifa144");
        foreach(var (yol, javob) in new[]
        {
            ("/", "Kalkulyator"), ("/qoshish/2/3", "5"), ("/qoshish/-10/4", "-6"), ("/kopaytirish/4/-3", "-12"),
            ("/juftmi/8", "juft"), ("/juftmi/7", "toq"), ("/juftmi/0", "juft"), ("/juftmi/-3", "toq"), ("/juftmi/-4", "juft"),
        })
        {
            Matn(javob, await server.Get(yol), $"GET {yol}");
        }
    }

    [TestMethod]
    public async Task SonEmas()
    {
        var server = await Yoq("Vazifa144");
        foreach(var yol in new[] { "/juftmi/olma", "/qoshish/2/uch", "/kopaytirish/2.5/2" })
        {
            Kod(HttpStatusCode.NotFound, await server.Get(yol), $"GET {yol}");
        }
    }
}

[TestClass]
public sealed class Vazifa145Tests : ServerTest
{
    [TestMethod]
    public async Task Cheklar()
    {
        var server = await Yoq("Vazifa145");
        Matn("0", await server.Get("/jami"), "Hali chek yo'q");
        Matn("olma: 3 x 12000 = 36000", await server.Post("/chek", """{ "nom": "olma", "narx": 12000, "soni": 3 }"""), "POST /chek");
        Matn("non: 2 x 4000 = 8000", await server.Post("/chek", """{ "nom": "non", "narx": 4000, "soni": 2 }"""), "POST /chek");
        Matn("44000", await server.Get("/jami"), "GET /jami");
    }

    [TestMethod]
    public async Task KopKassa()
    {
        var server = await Yoq("Vazifa145");
        await Task.WhenAll(Enumerable.Range(0, 300).Select(_ => server.Post("/chek", """{ "nom": "suv", "narx": 1000, "soni": 2 }""")));
        Matn("600000", await server.Get("/jami"), "300 ta chek birdan keldi");
    }
}

[TestClass]
public sealed class Vazifa146Tests : ServerTest
{
    [TestMethod]
    public async Task QoshishVaOqish()
    {
        var server = await Yoq("Vazifa146");
        Json("[]", await server.Get("/kitoblar"), "Bo'sh javon");

        var birinchi = await server.Post("/kitoblar", """{ "nomi": "Sariq devni minib", "sahifa": 240 }""");
        Kod(HttpStatusCode.Created, birinchi, "POST /kitoblar");
        Manzil("/kitoblar/1", birinchi);
        Json("""{"id":1,"nomi":"Sariq devni minib","sahifa":240}""", birinchi, "POST /kitoblar");

        await server.Post("/kitoblar", """{ "nomi": "Alifbo", "sahifa": 1 }""");
        Json("""{"id":2,"nomi":"Alifbo","sahifa":1}""", await server.Get("/kitoblar/2"), "GET /kitoblar/2");
        Json("""[{"id":1,"nomi":"Sariq devni minib","sahifa":240},{"id":2,"nomi":"Alifbo","sahifa":1}]""",
            await server.Get("/kitoblar"), "GET /kitoblar");
        Kod(HttpStatusCode.NotFound, await server.Get("/kitoblar/3"), "GET /kitoblar/3");
    }

    [TestMethod]
    public async Task RadEtish()
    {
        var server = await Yoq("Vazifa146");
        foreach(var (tana, sabab) in new[]
        {
            ("""{ "nomi": "", "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "nomi": "   ", "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "nomi": "Alifbo", "sahifa": 0 }""", "Sahifa 1 dan kam bo'lmasin"),
            ("""{ "nomi": "Alifbo", "sahifa": -5 }""", "Sahifa 1 dan kam bo'lmasin"),
        })
        {
            var javob = await server.Post("/kitoblar", tana);
            Kod(HttpStatusCode.BadRequest, javob, tana);
            Assert.AreEqual(sabab, javob.Matn, tana);
        }

        var yaxshi = await server.Post("/kitoblar", """{ "nomi": "Alifbo", "sahifa": 90 }""");
        Json("""{"id":1,"nomi":"Alifbo","sahifa":90}""", yaxshi, "Rad etilgan kitob raqam olmasin.");
    }
}

[TestClass]
public sealed class Vazifa147Tests : ServerTest
{
    private static string Tolov(string id, string ism, int summa)
        => $$"""{ "eventId": "{{id}}", "vaqt": "2026-12-27", "data": { "ism": "{{ism}}", "summa": {{summa}} } }""";

    [TestMethod]
    public async Task Balans()
    {
        var server = await Yoq("Vazifa147");
        Matn("0", await server.Get("/balans/Ali"), "To'lov yo'q");
        foreach(var tolov in new[] { Tolov("t-1", "Ali", 50000), Tolov("t-2", "Vali", 7000), Tolov("t-1", "Ali", 50000), Tolov("t-3", "Ali", 50000) })
        {
            Kod(HttpStatusCode.OK, await server.Post("/webhook", tolov), tolov);
        }

        Matn("100000", await server.Get("/balans/Ali"), "t-1 ikki marta keldi, t-3 esa yangi to'lov");
        Matn("7000", await server.Get("/balans/Vali"), "GET /balans/Vali");
    }

    [TestMethod]
    public async Task BirPaytda()
    {
        var server = await Yoq("Vazifa147");
        var bir_xil = Enumerable.Repeat(Tolov("t-1", "Ali", 1000), 40);
        var har_xil = Enumerable.Range(100, 100).Select(n => Tolov($"t-{n}", "Vali", 10));
        var javoblar = await Task.WhenAll(bir_xil.Concat(har_xil).Select(t => server.Post("/webhook", t)));
        Assert.IsTrue(javoblar.All(j => j.Kod == HttpStatusCode.OK), "Har bir xabarga `200` qaytsin.");
        Matn("1000", await server.Get("/balans/Ali"), "40 ta bir xil xabar birdan keldi");
        Matn("1000", await server.Get("/balans/Vali"), "100 ta har xil xabar birdan keldi");
    }
}

[TestClass]
public sealed class Vazifa148Tests
{
    [TestMethod]
    [DataRow("""[{"label":"Ism","value":"Ali"},{"label":"Soat","value":2.5},{"label":"Mavzular","value":["Massiv","Sikl"]},{"label":"Vazifa","value":true},{"label":"Izoh","value":null}]""",
        "Ism: Ali|Soat: 2.5|Mavzular: Massiv, Sikl|Vazifa: ha|Izoh: javob yo'q", DisplayName = "README misoli")]
    [DataRow("""[{"label":"Keldi","value":false},{"label":"Baholar","value":[5,4.5]},{"label":"Kun","value":-3}]""",
        "Keldi: yo'q|Baholar: 5, 4.5|Kun: -3", DisplayName = "Ro'yxat ichida sonlar")]
    [DataRow("""[{"label":"Ism","value":"Ali"}""", "JSON buzuq", DisplayName = "Yopilmagan qavs")]
    [DataRow("salom", "JSON buzuq", DisplayName = "JSON emas")]
    public void Javoblar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa148", kirish));

    [TestMethod]
    public void Converter()
    {
        TaskRunner.Run("Vazifa148", "[]");
        var tur = TaskRunner.Type("Vazifa148", "QiymatConverter", "class");
        Assert.IsTrue(typeof(JsonConverter<string>).IsAssignableFrom(tur), "`QiymatConverter` `JsonConverter<string>` dan meros olsin.");
    }
}

[TestClass]
public sealed class Vazifa149Tests : ServerTest
{
    [TestMethod]
    public async Task KalitsizToxtaydi()
    {
        var ekran = await ServerRunner.StartAndFail("Vazifa149", Papka, ("Ob__Kalit", null));
        StringAssert.Contains(ekran, "InvalidOperationException", "Kalit bo'lmasa, `InvalidOperationException` tashlang.");
        StringAssert.Contains(ekran, "Ob:Kalit topilmadi", "Xato matnida `Ob:Kalit topilmadi` bo'lsin.");
    }

    [TestMethod]
    public async Task KalitBilan()
    {
        var kalit = $"k-{Guid.NewGuid():N}";
        var server = await Yoq("Vazifa149", ("Ob__Kalit", kalit));
        Matn("Kalit bor", await server.Get("/holat"), "GET /holat");

        var togri = await server.Post("/tekshir", $$"""{ "kalit": "{{kalit}}" }""");
        Kod(HttpStatusCode.OK, togri, "To'g'ri kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", """{ "kalit": "boshqa" }"""), "Noto'g'ri kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", """{ "kalit": "" }"""), "Bo'sh kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", "{}"), "Kalit yuborilmadi");

        Assert.DoesNotContain(kalit, togri.Tana, "Kalit javobda ko'rinmasin.");
        Assert.DoesNotContain(kalit, server.Ekran, "Kalit terminalda ko'rinmasin.");
    }
}

[TestClass]
public sealed class Vazifa150Tests
{
    [TestMethod]
    [DataRow("Ali|5|if(a < b) ni tushundi", "<b>Ali</b>: 5|<i>if(a &lt; b) ni tushundi</i>", DisplayName = "README misoli")]
    [DataRow("A&B <guruh>|4|zo'r", "<b>A&amp;B &lt;guruh&gt;</b>: 4|<i>zo&#39;r</i>", DisplayName = "Ismda maxsus belgi")]
    [DataRow("Vali|3|", "<b>Vali</b>: 3", DisplayName = "Izoh bo'sh")]
    [DataRow("Vali|3|   ", "<b>Vali</b>: 3", DisplayName = "Izohda faqat probel")]
    public void Suhbat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa150", kirish.Split('|')));

    [TestMethod]
    public void Yasa()
    {
        TaskRunner.Run("Vazifa150", "Ali", "5", "");
        var metod = TaskRunner.Type("Vazifa150", "XabarMatni", "static class").GetMethod("Yasa", [typeof(string), typeof(int), typeof(string)]);
        Assert.IsNotNull(metod, "`public static string Yasa(string ism, int baho, string? izoh)` topilmadi.");
        string Yasa(string? izoh) => (string)metod.Invoke(null, ["Ali", 5, izoh])!;

        Assert.AreEqual("<b>Ali</b>: 5", Yasa(null), "Izoh `null`.");
        Assert.AreEqual($"<b>Ali</b>: 5\n<i>{new string('a', 100)}</i>", Yasa(new string('a', 100)), "Roppa-rosa 100 belgi kesilmaydi.");
        Assert.AreEqual($"<b>Ali</b>: 5\n<i>{new string('a', 100)}...</i>", Yasa(new string('a', 101)), "101 belgi kesiladi.");
        Assert.AreEqual(
            $"<b>Ali</b>: 5\n<i>{string.Concat(Enumerable.Repeat("&lt;", 100))}...</i>",
            Yasa(new string('<', 150)),
            "Avval kesing, keyin `HtmlEncode`: aks holda `&lt;` o'rtasidan bo'linadi.");
    }
}

[TestClass]
public sealed class Vazifa151Tests : ServerTest
{
    [TestMethod]
    public async Task Production()
    {
        var server = await Yoq("Vazifa151");
        Matn("Baraka", await server.Get("/nomi"), "GET /nomi");
        Matn("18000", await server.Get("/narx/20000"), "Production: chegirma 10");
        Kodda();
    }

    [TestMethod]
    public async Task Development()
    {
        var server = await Yoq("Vazifa151", ("ASPNETCORE_ENVIRONMENT", "Development"));
        Matn("Baraka", await server.Get("/nomi"), "Development: nomi `appsettings.json` dan");
        Matn("10000", await server.Get("/narx/20000"), "Development: chegirma 50");
    }

    [TestMethod]
    public async Task MuhitOzgaruvchisi()
    {
        var server = await Yoq("Vazifa151", ("Dokon__Chegirma", "25"), ("Dokon__Nomi", "Navbahor"));
        Matn("Navbahor", await server.Get("/nomi"), "Dokon__Nomi=Navbahor");
        Matn("15000", await server.Get("/narx/20000"), "Dokon__Chegirma=25");
    }

    private static void Kodda()
    {
        var kod = TaskRunner.Source("Vazifa151");
        Assert.DoesNotContain("Baraka", kod, "Do'kon nomi kodda turmasin.");
        Assert.DoesNotMatchRegex(@"\b(10|50)\b", kod, "Chegirma kodda turmasin.");
    }
}

[TestClass]
public sealed class Vazifa152Tests : ServerTest
{
    [TestMethod]
    public async Task Sonlar()
    {
        var server = await Yoq("Vazifa152");
        for(var i = 1; i <= 3; i++)
        {
            var javob = (await server.Get("/son")).Json;
            Assert.AreEqual(i, javob.GetProperty("nechanchi").GetInt32(), "`nechanchi` har so'rovda bittaga oshsin.");
        }

        var javoblar = await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => server.Get("/son")));
        var sanoqlar = javoblar.Select(j => j.Json.GetProperty("nechanchi").GetInt32()).Order().ToArray();
        CollectionAssert.AreEqual(Enumerable.Range(4, 200).ToArray(), sanoqlar, "200 ta so'rov birdan keldi: sanoq adashdi.");

        var sonlar = javoblar.Select(j => j.Json.GetProperty("son").GetInt32()).ToArray();
        Assert.IsTrue(sonlar.All(s => s is >= 1 and <= 100), "`son` 1 dan 100 gacha bo'lsin.");
        Assert.IsGreaterThan(1, sonlar.Distinct().Count(), "`son` tasodifiy bo'lsin.");
    }

    [TestMethod]
    public async Task DiOrqali()
    {
        await Yoq("Vazifa152");
        var interfeys = TaskRunner.Type("Vazifa152", "ITasodif", "interface");
        Assert.IsTrue(interfeys.IsInterface, "`ITasodif` `interface` bo'lsin.");
        Assert.IsTrue(interfeys.IsAssignableFrom(TaskRunner.Type("Vazifa152", "Tasodif", "class")), "`Tasodif` `ITasodif` ni bajarsin.");
        Assert.IsNotNull(TaskRunner.Type("Vazifa152", "Hisoblagich", "class").GetMethod("Oshir", []), "`public int Oshir()` topilmadi.");

        var kod = TaskRunner.Source("Vazifa152");
        TaskRunner.Has(kod, @"\bAdd\w+\s*<\s*ITasodif\s*,\s*Tasodif\s*>", "`ITasodif` ni `builder.Services` ga qo'shing.");
        TaskRunner.Has(kod, @"\bAdd\w+\s*<\s*Hisoblagich\s*>", "`Hisoblagich` ni `builder.Services` ga qo'shing.");
        Assert.DoesNotMatchRegex(@"\bnew\s+(Tasodif|Hisoblagich)\b", kod, "`new` yozmang, DI o'zi yaratadi.");
    }
}

[TestClass]
public sealed class Vazifa153Tests : ServerTest
{
    [TestMethod]
    public async Task Ishlar()
    {
        var server = await Yoq("Vazifa153");
        Json("[]", await server.Get("/ishlar"), "Hali ish yo'q");
        Json("""{"jami":0,"bajarilgan":0}""", await server.Get("/hisobot"), "Hali ish yo'q");

        var birinchi = await server.Post("/ishlar", """{ "matn": "Non olish" }""");
        Kod(HttpStatusCode.Created, birinchi, "POST /ishlar");
        Manzil("/ishlar/1", birinchi);
        Json("""{"id":1,"matn":"Non olish","bajarildi":false}""", birinchi, "POST /ishlar");
        foreach(var tana in new[] { """{ "matn": "" }""", """{ "matn": "  " }""", "{}" })
        {
            var javob = await server.Post("/ishlar", tana);
            Kod(HttpStatusCode.BadRequest, javob, tana);
            Assert.AreEqual("Matn kerak", javob.Matn, tana);
        }

        await server.Post("/ishlar", """{ "matn": "Kitob o'qish" }""");
        await server.Post("/ishlar", """{ "matn": "Yugurish" }""");
        Kod(HttpStatusCode.OK, await server.Post("/ishlar/2/bajar"), "POST /ishlar/2/bajar");
        Kod(HttpStatusCode.NotFound, await server.Post("/ishlar/99/bajar"), "POST /ishlar/99/bajar");
        Json("""[{"id":1,"matn":"Non olish","bajarildi":false},{"id":3,"matn":"Yugurish","bajarildi":false}]""",
            await server.Get("/ishlar"), "Bajarilgan ish ro'yxatda turmasin.");
        Json("""{"jami":3,"bajarilgan":1}""", await server.Get("/hisobot"), "GET /hisobot");
    }

    [TestMethod]
    public async Task OchibYonsaHamQoladi()
    {
        using(var server = await ServerRunner.Start("Vazifa153", Papka))
        {
            await server.Post("/ishlar", """{ "matn": "Non olish" }""");
            await server.Post("/ishlar", """{ "matn": "Yugurish" }""");
            await server.Post("/ishlar/1/bajar");
        }

        Assert.IsTrue(File.Exists(Path.Combine(Papka, "ishlar.db")), "Baza fayli `ishlar.db` bo'lsin.");
        var qayta = await Yoq("Vazifa153");
        Json("""{"jami":2,"bajarilgan":1}""", await qayta.Get("/hisobot"), "Server o'chib yondi: ishlar yo'qoldi.");
        Json("""[{"id":2,"matn":"Yugurish","bajarildi":false}]""", await qayta.Get("/ishlar"), "Server o'chib yondi.");
    }
}

[TestClass]
public sealed class Vazifa154Tests : ServerTest
{
    [TestMethod]
    [DataRow(null, "http://localhost:5200", DisplayName = "Sozlama yo'q: 5200")]
    [DataRow("http://localhost:7300", "http://localhost:7300", DisplayName = "Sayt=http://localhost:7300")]
    public async Task Ruxsat(string? sozlama, string sayt)
    {
        var server = await Yoq("Vazifa154", ("Sayt", sozlama));
        Matn("Salom, sayt!", await server.Get("/salom"), "GET /salom");
        Matn("Qabul qilindi: Yaxshi", await server.Post("/xabar", """{ "matn": "Yaxshi" }"""), "POST /xabar");

        Assert.AreEqual(sayt, Ruxsat(await Brauzer(server, HttpMethod.Get, "/salom", sayt)), "Ruxsat berilgan sayt, GET");
        var oldindan = await Brauzer(server, HttpMethod.Options, "/xabar", sayt);
        Assert.AreEqual(sayt, Ruxsat(oldindan), "Ruxsat berilgan sayt, POST dan oldingi OPTIONS");
        StringAssert.Contains(Sarlavha(oldindan, "Access-Control-Allow-Headers").ToLowerInvariant(), "content-type",
            "JSON yuborish uchun `AllowAnyHeader()` kerak.");

        foreach(var begona in new[] { "http://yomon-sayt.uz", "http://localhost:5201" })
        {
            Assert.AreEqual("", Ruxsat(await Brauzer(server, HttpMethod.Get, "/salom", begona)), $"{begona} ga ruxsat yo'q.");
            Assert.AreEqual("", Ruxsat(await Brauzer(server, HttpMethod.Options, "/xabar", begona)), $"{begona} ga ruxsat yo'q.");
        }
    }

    /// <summary>The request a browser sends for a page opened from another site.</summary>
    private static Task<Javob> Brauzer(ServerRunner server, HttpMethod metod, string yol, string sayt)
    {
        HttpRequestMessage sorov = new(metod, yol);
        sorov.Headers.Add("Origin", sayt);
        if(metod == HttpMethod.Options)
        {
            sorov.Headers.Add("Access-Control-Request-Method", "POST");
            sorov.Headers.Add("Access-Control-Request-Headers", "content-type");
        }

        return server.Send(sorov);
    }

    private static string Ruxsat(Javob javob) => Sarlavha(javob, "Access-Control-Allow-Origin");

    private static string Sarlavha(Javob javob, string nom)
        => javob.Xabar.Headers.TryGetValues(nom, out var qiymatlar) ? string.Join(",", qiymatlar) : "";
}

[TestClass]
public sealed class Vazifa171Tests : ServerTest
{
    [TestMethod]
    public async Task QisqartirVaOch()
    {
        var server = await Yoq("Vazifa171");
        var yangi = await Yangi(server, "https://github.com/dotnet?tab=repositories", HttpStatusCode.Created);
        var kod = yangi.GetProperty("kod").GetString()!;
        Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(kod, "^[A-Za-z0-9_-]{6,}$"), $"Kod boshqacha: `{kod}`");
        Assert.AreEqual(0, yangi.GetProperty("ochilgan").GetInt32());
        var bor = await Yangi(server, "https://github.com/dotnet?tab=repositories", HttpStatusCode.OK);
        Assert.AreEqual(kod, bor.GetProperty("kod").GetString(), "Bitta havolaga bitta kod.");

        var ochish = await server.Get($"/{kod}");
        Assert.AreEqual(HttpStatusCode.Redirect, ochish.Kod, $"GET /{kod}");
        Assert.AreEqual("https://github.com/dotnet?tab=repositories", ochish.Xabar.Headers.Location?.OriginalString);
        Assert.AreEqual(HttpStatusCode.NotFound, (await server.Get("/yoqyoqyoq")).Kod, "Yo'q kod");
    }

    [TestMethod]
    [DataRow("javascript:alert(1)")]
    [DataRow("file:///etc/passwd")]
    [DataRow("github.com")]
    [DataRow("")]
    public async Task YomonManzil(string asl)
    {
        var server = await Yoq("Vazifa171");
        var javob = await server.Post("/havolalar", JsonSerializer.Serialize(new { asl }));
        Assert.AreEqual(HttpStatusCode.BadRequest, javob.Kod, $"`{asl}` qabul qilinmasin.");
    }

    [TestMethod]
    public async Task Royxat()
    {
        var server = await Yoq("Vazifa171");
        List<string> kodlar = [];
        for(var i = 0; i < 3; i++) kodlar.Add((await Yangi(server, $"https://sayt.uz/{i}", HttpStatusCode.Created)).GetProperty("kod").GetString()!);
        await server.Get($"/{kodlar[2]}");
        await server.Get($"/{kodlar[2]}");
        await server.Get($"/{kodlar[1]}");

        Assert.AreEqual($"3: {kodlar[2]} 2, {kodlar[1]} 1, {kodlar[0]} 0", await Sahifa(server, "/havolalar"));
        Assert.AreEqual($"3: {kodlar[0]} 0", await Sahifa(server, "/havolalar?sahifa=2&olcham=2"));
        Assert.AreEqual("3: ", await Sahifa(server, "/havolalar?sahifa=9"));
        foreach(var xato in new[] { "?sahifa=0", "?olcham=0" })
        {
            Assert.AreEqual(HttpStatusCode.BadRequest, (await server.Get("/havolalar" + xato)).Kod, xato);
        }
    }

    [TestMethod]
    public async Task BirVaqtda()
    {
        var server = await Yoq("Vazifa171");
        var kod = (await Yangi(server, "https://sayt.uz", HttpStatusCode.Created)).GetProperty("kod").GetString();
        await Task.WhenAll(Enumerable.Range(0, 6000).Select(i => i % 10 != 0
            ? server.Get($"/{kod}")
            : server.Post("/havolalar", $$"""{ "asl": "https://sayt.uz/{{i}}" }""")));
        Assert.AreEqual($"601: {kod} 5400", await Sahifa(server, "/havolalar?olcham=1"), "601 ta havola, birinchisi 5400 marta ochilgan.");
    }

    private static async Task<JsonElement> Yangi(ServerRunner server, string asl, HttpStatusCode kutilgan)
    {
        var javob = await server.Post("/havolalar", JsonSerializer.Serialize(new { asl }));
        Assert.AreEqual(kutilgan, javob.Kod, $"POST /havolalar: {asl}\n{javob.Tana}");
        Assert.AreEqual(asl, javob.Json.GetProperty("asl").GetString());
        return javob.Json;
    }

    private static async Task<string> Sahifa(ServerRunner server, string yol)
    {
        var javob = await server.Get(yol);
        Assert.AreEqual(HttpStatusCode.OK, javob.Kod, $"GET {yol}");
        var qatorlar = javob.Json.GetProperty("havolalar").EnumerateArray().Select(h => $"{h.GetProperty("kod").GetString()} {h.GetProperty("ochilgan").GetInt32()}");
        return $"{javob.Json.GetProperty("jami").GetInt32()}: {string.Join(", ", qatorlar)}";
    }
}

[TestClass]
public sealed class Vazifa174Tests : ServerTest
{
    private const string Daftar = """{ "id": 1, "nom": "Daftar", "narx": 5000 }""";
    private const string Ruchka = """{ "id": 2, "nom": "Ruchka", "narx": 3000 }""";
    private const string Atlas = """{ "id": 3, "nom": "Atlas", "narx": 12000 }""";

    [TestMethod]
    public async Task Topish()
    {
        var server = await Yoq("Vazifa174");
        foreach(var (yol, json) in new[]
        {
            ("", $"[{Daftar},{Ruchka},{Atlas}]"), ("/2", Ruchka), ("/3", Atlas),
            ("/nom/ruchka", Ruchka), ("/nom/ATLAS", Atlas), ("/nom/Daftar", Daftar),
            ("/arzon/5000", $"[{Daftar},{Ruchka}]"), ("/arzon/2999", "[]"), ("/arzon/12000", $"[{Daftar},{Ruchka},{Atlas}]"),
        })
        {
            var javob = await server.Get("/api/tovarlar" + yol);
            Kod(HttpStatusCode.OK, javob, "GET /api/tovarlar" + yol);
            Json(json, javob, "GET /api/tovarlar" + yol);
        }
    }

    [TestMethod]
    [DataRow("/4")]
    [DataRow("/0")]
    [DataRow("/salom")]
    [DataRow("/nom/qalam")]
    [DataRow("/arzon/qimmat")]
    public async Task Yoqlari(string yol)
    {
        var server = await Yoq("Vazifa174");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/tovarlar" + yol), "GET /api/tovarlar" + yol);
    }

    [TestMethod]
    public async Task Ochirish()
    {
        var server = await Yoq("Vazifa174");
        Kod(HttpStatusCode.NoContent, await Ochir("2"), "Birinchi DELETE /api/tovarlar/2");
        Kod(HttpStatusCode.NotFound, await Ochir("2"), "Ikkinchi DELETE /api/tovarlar/2");
        Kod(HttpStatusCode.NotFound, await Ochir("salom"), "DELETE /api/tovarlar/salom");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/tovarlar/2"), "O'chirilgandan keyin GET /api/tovarlar/2");
        Json($"[{Daftar},{Atlas}]", await server.Get("/api/tovarlar"), "O'chirilgandan keyin GET /api/tovarlar");
        Task<Javob> Ochir(string id) => server.Send(new HttpRequestMessage(HttpMethod.Delete, "/api/tovarlar/" + id));
    }

    [TestMethod]
    public async Task ControllerBor()
    {
        await Yoq("Vazifa174");
        var turlar = System.Reflection.Assembly.Load("Vazifa174").GetTypes();
        Assert.IsTrue(turlar.Any(t => OtaNomlari(t).Contains("ControllerBase")), "`ControllerBase` dan meros olgan class topilmadi.");
    }

    private static IEnumerable<string> OtaNomlari(Type? tur)
    {
        for(tur = tur?.BaseType; tur is not null; tur = tur.BaseType)
        {
            yield return tur.Name;
        }
    }
}

[TestClass]
public sealed class Vazifa175Tests : ServerTest
{
    [TestMethod]
    public async Task Viktorina()
    {
        var server = await Yoq("Vazifa175");
        Json("[]", await server.Get("/api/savollar"), "Boshida bo'sh ro'yxat");
        Json("""{ "id": 1, "matn": "2 + 2 nechchi?" }""", await server.Post("/api/savollar", """{ "matn": "2 + 2 nechchi?", "javob": "4" }"""), "Birinchi savol");
        Json("""{ "id": 2, "matn": "O'zbekiston poytaxti?" }""", await server.Post("/api/savollar", """{ "id": 77, "matn": "O'zbekiston poytaxti?", "javob": "Toshkent" }"""), "Tanadagi `id` ga qaralmasin");
        Json("""[{ "id": 1, "matn": "2 + 2 nechchi?" }, { "id": 2, "matn": "O'zbekiston poytaxti?" }]""", await server.Get("/api/savollar"), "Ro'yxat");
        foreach(var (id, javob, togri) in new[] { (1, "4", true), (1, "5", false), (2, " toshkent ", true), (2, "TOSHKENT", true), (2, "Samarqand", false), (2, "4", false) })
        {
            var natija = await server.Post($"/api/savollar/{id}/tekshir", JsonSerializer.Serialize(new { javob }));
            Json(togri ? """{ "togri": true }""" : """{ "togri": false }""", natija, $"{id}-savolga `{javob}`");
        }

        Kod(HttpStatusCode.NotFound, await server.Post("/api/savollar/3/tekshir", """{ "javob": "4" }"""), "Yo'q savol");
    }

    [TestMethod]
    [DataRow("""{ "matn": "2+2?", "javob": "4" }""", "matn")]
    [DataRow("""{ "matn": "2 + 2 nechchi?" }""", "javob")]
    [DataRow("""{ "matn": "2 + 2 nechchi?", "javob": "" }""", "javob")]
    [DataRow("""{ "javob": "4" }""", "matn")]
    public async Task Xatolar(string tana, string maydon)
    {
        var server = await Yoq("Vazifa175");
        var javob = await server.Post("/api/savollar", tana);
        Kod(HttpStatusCode.BadRequest, javob, tana);
        Assert.IsTrue(javob.Json.TryGetProperty("errors", out var xatolar), $"`errors` yo'q: {javob.Tana}");
        Assert.IsTrue(
            xatolar.EnumerateObject().Any(x => x.Name.TrimStart('$', '.').Equals(maydon, StringComparison.OrdinalIgnoreCase) || x.Value.ToString().Contains(maydon, StringComparison.OrdinalIgnoreCase)),
            $"`errors` ichida `{maydon}` yo'q: {xatolar}");
        Json("[]", await server.Get("/api/savollar"), "Xato savol saqlanmasin");
    }

    [TestMethod]
    public async Task UzunMatn()
    {
        var server = await Yoq("Vazifa175");
        Kod(HttpStatusCode.OK, await server.Post("/api/savollar", Tana(200, 50)), "200 va 50 belgi");
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/savollar", Tana(201, 50)), "201 belgili matn");
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/savollar", Tana(200, 51)), "51 belgili javob");
        static string Tana(int matn, int javob) => JsonSerializer.Serialize(new { matn = new string('a', matn), javob = new string('b', javob) });
    }
}

[TestClass]
public sealed class Vazifa176Tests : ServerTest
{
    [TestMethod]
    public async Task Ishlar()
    {
        var server = await Yoq("Vazifa176");
        Json("""{ "id": 1, "nom": "Non olish", "holat": "Yangi" }""", await server.Post("/api/ishlar", """{ "nom": "Non olish" }"""), "Holatsiz ish");
        Json("""{ "id": 2, "nom": "Dars", "holat": "Jarayonda" }""", await server.Post("/api/ishlar", """{ "nom": "Dars", "holat": "Jarayonda" }"""), "Holatli ish");
        Json("""{ "id": 1, "nom": "Non", "holat": "Tayyor" }""", await Ozgartir(server, 1, """{ "nom": "Non", "holat": "Tayyor" }"""), "PUT");
        Json("""[{ "id": 1, "nom": "Non", "holat": "Tayyor" }, { "id": 2, "nom": "Dars", "holat": "Jarayonda" }]""", await server.Get("/api/ishlar"), "Ro'yxat");
        Json("""[{ "id": 1, "nom": "Non", "holat": "Tayyor" }]""", await server.Get("/api/ishlar?holat=Tayyor"), "?holat=Tayyor");
        Json("[]", await server.Get("/api/ishlar?holat=Yangi"), "?holat=Yangi");
        Kod(HttpStatusCode.NotFound, await Ozgartir(server, 3, """{ "nom": "Non", "holat": "Tayyor" }"""), "Yo'q ish");
    }

    [TestMethod]
    [DataRow("\"Uxlayapti\"")]
    [DataRow("1")]
    [DataRow("9")]
    [DataRow("\"\"")]
    public async Task YomonHolat(string holat)
    {
        var server = await Yoq("Vazifa176");
        await server.Post("/api/ishlar", """{ "nom": "Dars" }""");
        var tana = $$"""{ "nom": "Dars", "holat": {{holat}} }""";
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/ishlar", tana), "POST " + tana);
        Kod(HttpStatusCode.BadRequest, await Ozgartir(server, 1, tana), "PUT " + tana);
        Json("""[{ "id": 1, "nom": "Dars", "holat": "Yangi" }]""", await server.Get("/api/ishlar"), "Xato so'rov hech narsani o'zgartirmasin");
    }

    [TestMethod]
    public async Task HolatEnum()
    {
        var server = await Yoq("Vazifa176");
        Kod(HttpStatusCode.BadRequest, await server.Get("/api/ishlar?holat=Uxlayapti"), "?holat=Uxlayapti");
        var holat = System.Reflection.Assembly.Load("Vazifa176").GetTypes().FirstOrDefault(t => t.IsEnum && t.Name == "Holat");
        Assert.IsNotNull(holat, "`public enum Holat` topilmadi.");
        CollectionAssert.AreEqual(new[] { "Yangi", "Jarayonda", "Tayyor" }, Enum.GetNames(holat));
    }

    private static Task<Javob> Ozgartir(ServerRunner server, int id, string tana)
        => server.Send(new HttpRequestMessage(HttpMethod.Put, $"/api/ishlar/{id}") { Content = new StringContent(tana, System.Text.Encoding.UTF8, "application/json") });
}

[TestClass]
public sealed class Vazifa177Tests : ServerTest
{
    private const string Ali = """{ "tur": "olib-ketish", "id": 1, "mijoz": "Ali", "summa": 40000, "daqiqa": 20, "jami": 40000 }""";
    private const string Vali = """{ "tur": "yetkazish", "id": 2, "mijoz": "Vali", "summa": 40000, "manzil": "Navoiy ko'chasi 5", "jami": 55000 }""";

    [TestMethod]
    public async Task IkkiTur()
    {
        var server = await Yoq("Vazifa177");
        Json(Ali, await server.Post("/api/buyurtmalar", """{ "tur": "olib-ketish", "mijoz": "Ali", "summa": 40000, "daqiqa": 20 }"""), "Olib ketish");
        Json(Vali, await server.Post("/api/buyurtmalar", """{ "mijoz": "Vali", "summa": 40000, "manzil": "Navoiy ko'chasi 5", "tur": "yetkazish" }"""), "Yetkazish, `tur` oxirida");
        Json($"[{Ali},{Vali}]", await server.Get("/api/buyurtmalar"), "Ro'yxat");
        Json(Ali, await server.Get("/api/buyurtmalar/1"), "Bittasi");
        Json(Vali, await server.Get("/api/buyurtmalar/2"), "Bittasi");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/buyurtmalar/3"), "Yo'q buyurtma");
    }

    [TestMethod]
    [DataRow("""{ "tur": "dron", "mijoz": "Ali", "summa": 40000 }""")]
    [DataRow("""{ "tur": "olib-ketish", "mijoz": "A", "summa": 40000, "daqiqa": 20 }""")]
    [DataRow("""{ "tur": "olib-ketish", "mijoz": "Ali", "summa": 999, "daqiqa": 20 }""")]
    [DataRow("""{ "tur": "olib-ketish", "mijoz": "Ali", "summa": 40000, "daqiqa": 121 }""")]
    [DataRow("""{ "tur": "olib-ketish", "mijoz": "Ali", "summa": 40000 }""")]
    [DataRow("""{ "tur": "yetkazish", "mijoz": "Ali", "summa": 40000 }""")]
    [DataRow("""{ "tur": "yetkazish", "mijoz": "Ali", "summa": 40000, "manzil": "uy" }""")]
    public async Task Xatolar(string tana)
    {
        var server = await Yoq("Vazifa177");
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/buyurtmalar", tana), tana);
        Json("[]", await server.Get("/api/buyurtmalar"), "Xato buyurtma saqlanmasin");
    }
}

[TestClass]
public sealed class Vazifa178Tests : ServerTest
{
    [TestMethod]
    public async Task Postlar()
    {
        var server = await Yoq("Vazifa178");
        // The runner itself asked something while it waited for the start.
        var (boshi, boshiXato) = await Hisob(server);

        Matn("Kalkulyator", await server.Get("/"), "GET / kalitsiz");
        Matn("3", await Sora(server, "/bolish/7/2"), "7/2");
        var nol = await Sora(server, "/bolish/7/0");
        Kod(HttpStatusCode.BadRequest, nol, "7/0");
        Assert.AreEqual("Nolga bo'lib bo'lmaydi", nol.Matn);
        var sir = await Sora(server, "/sir");
        Kod(HttpStatusCode.InternalServerError, sir, "GET /sir");
        Assert.AreEqual("Serverda xato", sir.Matn, "Xatoning o'z matni chiqmasin.");
        foreach(var (yol, kalit) in new[] { ("/bolish/7/2", null), ("/bolish/7/2", "Sinov"), ("/hisob", null), ("/yoq", null) })
        {
            Kod(HttpStatusCode.Unauthorized, await Sora(server, yol, kalit), $"GET {yol}, kalit: {kalit ?? "yo'q"}");
        }

        // 1 for the first /hisob, then 4 requests and 4 refused ones.
        Assert.AreEqual((boshi + 9, boshiXato + 6), await Hisob(server), "`jami` va `xato`");
    }

    [TestMethod]
    public async Task BirVaqtda()
    {
        var server = await Yoq("Vazifa178");
        var (boshi, boshiXato) = await Hisob(server);
        await Task.WhenAll(Enumerable.Range(0, 600).Select(i => Sora(server, i % 3 == 0 ? "/bolish/1/0" : "/bolish/8/2")));
        Assert.AreEqual((boshi + 601, boshiXato + 200), await Hisob(server), "600 ta so'rov, 200 tasi nolga bo'lish.");
    }

    [TestMethod]
    public async Task TrySiz()
    {
        await Yoq("Vazifa178");
        var papka = Path.Combine(TaskRunner.Repo(), "vazifalar", "Vazifa178");
        var kod = string.Concat(Directory.GetFiles(papka, "*.cs").Select(File.ReadAllText));
        var soni = System.Text.RegularExpressions.Regex.Matches(kod, @"\btry\b").Count;
        Assert.IsLessThanOrEqualTo(2, soni, "Xato bitta joyda, middleware da tutilsin.");
    }

    private static Task<Javob> Sora(ServerRunner server, string yol, string? kalit = "sinov")
    {
        HttpRequestMessage sorov = new(HttpMethod.Get, yol);
        if(kalit is not null) sorov.Headers.Add("X-Kalit", kalit);
        return server.Send(sorov);
    }

    private static async Task<(int Jami, int Xato)> Hisob(ServerRunner server)
    {
        var javob = await Sora(server, "/hisob");
        Kod(HttpStatusCode.OK, javob, "GET /hisob");
        return (javob.Json.GetProperty("jami").GetInt32(), javob.Json.GetProperty("xato").GetInt32());
    }
}

[TestClass]
public sealed class Vazifa179Tests : ServerTest
{
    [TestMethod]
    public async Task Yaratish()
    {
        var server = await Yoq("Vazifa179");
        for(var id = 1; id <= 2; id++)
        {
            var json = $$"""{ "id": {{id}}, "matn": "Kitob {{id}}" }""";
            var javob = await server.Post("/api/eslatmalar", $$"""{ "matn": "Kitob {{id}}" }""");
            Kod(HttpStatusCode.Created, javob, "POST /api/eslatmalar");
            Json(json, javob, "Yangi eslatma");
            Manzil($"/api/eslatmalar/{id}", javob);
            Json(json, await server.Get(new Uri(new Uri("http://x"), javob.Xabar.Headers.Location!).PathAndQuery), "`Location` dagi manzil");
        }
    }

    [TestMethod]
    public async Task TakrorVaOchirish()
    {
        var server = await Yoq("Vazifa179");
        const string tana = """{ "matn": "Kitob olish" }""";
        Kod(HttpStatusCode.Created, await server.Post("/api/eslatmalar", tana), "Birinchi POST");
        Kod(HttpStatusCode.Conflict, await server.Post("/api/eslatmalar", tana), "Takror POST");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/eslatmalar/2"), "Takrori saqlanmasin");
        Kod(HttpStatusCode.NoContent, await Ochir(1), "DELETE");
        Kod(HttpStatusCode.NotFound, await Ochir(1), "Ikkinchi DELETE");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/eslatmalar/1"), "O'chirilgan eslatma");
        Json("""{ "id": 2, "matn": "Kitob olish" }""", await server.Post("/api/eslatmalar", tana), "O'chirilgandan keyin: yangi `id`");
        Task<Javob> Ochir(int id) => server.Send(new HttpRequestMessage(HttpMethod.Delete, $"/api/eslatmalar/{id}"));
    }

    [TestMethod]
    [DataRow("""{ "matn": "ab" }""")]
    [DataRow("""{ }""")]
    public async Task Xatolar(string tana)
    {
        var server = await Yoq("Vazifa179");
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/eslatmalar", tana), tana);
        Kod(HttpStatusCode.BadRequest, await server.Post("/api/eslatmalar", JsonSerializer.Serialize(new { matn = new string('a', 101) })), "101 belgi");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/eslatmalar/1"), "Xato eslatma saqlanmasin");
        Assert.IsTrue(System.Reflection.Assembly.Load("Vazifa179").GetTypes().Any(t => t.Name == "EslatmaXizmati"), "`EslatmaXizmati` classi topilmadi.");
    }
}

[TestClass]
public sealed class Vazifa180Tests : ServerTest
{
    [TestMethod]
    public async Task Qidiruv()
    {
        var server = await Yoq("Vazifa180");
        (string Nom, string Muallif, int Yil, int Narx)[] kitoblar =
        [
            ("Shum bola", "G'afur G'ulom", 1936, 40000), ("O'tkan kunlar", "Abdulla Qodiriy", 1925, 60000), ("Mehrobdan chayon", "Abdulla Qodiriy", 1928, 55000),
            ("Navoiy", "Oybek", 1944, 60000), ("Qutlug' qon", "Oybek", 1940, 45000), ("Yodgor", "G'afur G'ulom", 1936, 30000),
        ];
        foreach(var k in kitoblar)
        {
            Kod(HttpStatusCode.Created, await server.Post("/api/kitoblar", JsonSerializer.Serialize(new { nom = k.Nom, muallif = k.Muallif, yil = k.Yil, narx = k.Narx })), "POST /api/kitoblar");
        }

        Json("""{ "jami": 6, "kitoblar": [{ "id": 1, "nom": "Shum bola", "muallif": "G'afur G'ulom", "yil": 1936, "narx": 40000 }] }""", await server.Get("/api/kitoblar?olcham=1"), "?olcham=1");
        foreach(var (yol, kutilgan) in new[]
        {
            ("", "6: 1 2 3 4 5 6"), ("?muallif=Oybek", "2: 4 5"), ("?muallif=Cholpon", "0: "), ("?yildan=1936", "4: 1 4 5 6"), ("?narxgacha=45000", "3: 1 5 6"),
            ("?tartib=yil", "6: 2 3 1 6 5 4"), ("?tartib=-yil", "6: 4 5 1 6 3 2"), ("?tartib=narx", "6: 6 1 5 3 2 4"), ("?tartib=-narx", "6: 2 4 3 5 1 6"),
            ("?olcham=4", "6: 1 2 3 4"), ("?sahifa=2&olcham=4", "6: 5 6"), ("?sahifa=3&olcham=4", "6: "),
            ("?yildan=1930&narxgacha=50000&tartib=-narx&sahifa=1&olcham=2", "3: 5 1"), ("?yildan=1930&narxgacha=50000&tartib=-narx&sahifa=2&olcham=2", "3: 6"),
            ("?muallif=Abdulla%20Qodiriy&tartib=-yil&olcham=50", "2: 3 2"),
        })
        {
            var javob = await server.Get("/api/kitoblar" + yol);
            Kod(HttpStatusCode.OK, javob, "GET /api/kitoblar" + yol);
            var idlar = javob.Json.GetProperty("kitoblar").EnumerateArray().Select(k => k.GetProperty("id").GetInt32());
            Assert.AreEqual(kutilgan, $"{javob.Json.GetProperty("jami").GetInt32()}: {string.Join(' ', idlar)}", $"GET /api/kitoblar{yol}: `jami: id lar`");
        }
    }

    [TestMethod]
    [DataRow("?sahifa=0")]
    [DataRow("?sahifa=-1")]
    [DataRow("?olcham=0")]
    [DataRow("?olcham=51")]
    [DataRow("?tartib=nom")]
    [DataRow("?tartib=narx-")]
    [DataRow("?sahifa=bir")]
    public async Task Xatolar(string yol)
    {
        var server = await Yoq("Vazifa180");
        Kod(HttpStatusCode.BadRequest, await server.Get("/api/kitoblar" + yol), "GET /api/kitoblar" + yol);
    }
}

[TestClass]
public sealed class Vazifa182Tests : ServerTest
{
    private static readonly byte[] Kalit = System.Text.Encoding.UTF8.GetBytes("test-kaliti-kamida-32-belgi-bolsin!!");

    [TestMethod]
    public async Task Tokensiz()
    {
        var server = await Yangi();
        Json("[]", await server.Get("/api/kitoblar"), "Ro'yxat hammaga ochiq");
        foreach(var (usul, yol) in new[] { ("POST", ""), ("POST", "/1/olish"), ("POST", "/1/qaytarish"), ("GET", "/meniki") })
        {
            Kod(HttpStatusCode.Unauthorized, await Sora(server, usul, yol, null), $"Tokensiz {usul} /api/kitoblar{yol}");
            Kod(HttpStatusCode.Unauthorized, await Sora(server, usul, yol, Token("ali", "kutubxonachi")[..^4] + "AAAA"), $"Buzilgan token bilan {usul} /api/kitoblar{yol}");
        }
    }

    [TestMethod]
    public async Task KitobQoshish()
    {
        var server = await Yangi();
        Kod(HttpStatusCode.Forbidden, await Sora(server, "POST", "", Token("ali")), "Oddiy odam kitob qo'shmasin");
        Json("[]", await server.Get("/api/kitoblar"), "Kitob qo'shilmasin");
        var javob = await Sora(server, "POST", "", Token("zuhra", "kutubxonachi"));
        Kod(HttpStatusCode.Created, javob, "Kutubxonachi kitob qo'shadi");
        Json("""{ "id": 1, "nom": "Shum bola", "band": false }""", javob, "Yangi kitob");
    }

    [TestMethod]
    public async Task OlishVaQaytarish()
    {
        var server = await Yangi();
        // Two people with the same name: only `sub` tells them apart.
        string ali = Token("1", ism: "Ali"), boshqaAli = Token("2", ism: "Ali"), zuhra = Token("3", "kutubxonachi");
        await Sora(server, "POST", "", zuhra);
        await Sora(server, "POST", "", zuhra);

        Kod(HttpStatusCode.NotFound, await Sora(server, "POST", "/3/olish", ali), "Yo'q kitobni olish");
        Kod(HttpStatusCode.NotFound, await Sora(server, "POST", "/3/qaytarish", ali), "Yo'q kitobni qaytarish");
        Kod(HttpStatusCode.Conflict, await Sora(server, "POST", "/1/qaytarish", zuhra), "Band bo'lmagan kitobni qaytarish");
        Kod(HttpStatusCode.NoContent, await Sora(server, "POST", "/1/olish", ali), "Olish");
        Kod(HttpStatusCode.Conflict, await Sora(server, "POST", "/1/olish", boshqaAli), "Band kitobni olish");
        Json("""[{ "id": 1, "nom": "Shum bola", "band": true }, { "id": 2, "nom": "Shum bola", "band": false }]""", await server.Get("/api/kitoblar"), "Kim olgani ko'rinmasin");

        Json("""[{ "id": 1, "nom": "Shum bola", "band": true }]""", await Sora(server, "GET", "/meniki", ali), "Alining kitoblari");
        Json("[]", await Sora(server, "GET", "/meniki", boshqaAli), "Ismi bir xil, lekin boshqa odam");
        Kod(HttpStatusCode.Forbidden, await Sora(server, "POST", "/1/qaytarish", boshqaAli), "Birovning kitobini qaytarish");
        Kod(HttpStatusCode.NoContent, await Sora(server, "POST", "/1/qaytarish", ali), "O'zinikini qaytarish");
        Json("[]", await Sora(server, "GET", "/meniki", ali), "Qaytarilgandan keyin");

        Kod(HttpStatusCode.NoContent, await Sora(server, "POST", "/2/olish", boshqaAli), "Ikkinchi kitob");
        Kod(HttpStatusCode.NoContent, await Sora(server, "POST", "/2/qaytarish", zuhra), "Kutubxonachi istalgan kitobni qaytaradi");
        Kod(HttpStatusCode.NoContent, await Sora(server, "POST", "/2/olish", ali), "Bo'shagan kitobni boshqa odam oladi");
    }

    // The same settings that `dotnet user-jwts` writes, but with the test's own key.
    private Task<ServerRunner> Yangi() => Yoq("Vazifa182",
        ("Authentication__Schemes__Bearer__ValidIssuer", "test"),
        ("Authentication__Schemes__Bearer__ValidAudiences__0", "kutubxona"),
        ("Authentication__Schemes__Bearer__SigningKeys__0__Issuer", "test"),
        ("Authentication__Schemes__Bearer__SigningKeys__0__Value", Convert.ToBase64String(Kalit)));

    private static Task<Javob> Sora(ServerRunner server, string usul, string yol, string? token)
    {
        HttpRequestMessage sorov = new(new HttpMethod(usul), "/api/kitoblar" + yol);
        if(token is not null) sorov.Headers.Authorization = new("Bearer", token);
        if(yol == "") sorov.Content = new StringContent("""{ "nom": "Shum bola" }""", System.Text.Encoding.UTF8, "application/json");
        return server.Send(sorov);
    }

    private static string Token(string sub, string? rol = null, string? ism = null)
    {
        var hozir = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Dictionary<string, object> malumot = new() { ["sub"] = sub, ["unique_name"] = ism ?? sub, ["iss"] = "test", ["aud"] = "kutubxona", ["nbf"] = hozir - 60, ["exp"] = hozir + 600 };
        if(rol is not null) malumot["role"] = rol;
        var matn = Yoz("""{"alg":"HS256","typ":"JWT"}""") + "." + Yoz(JsonSerializer.Serialize(malumot));
        return matn + "." + System.Buffers.Text.Base64Url.EncodeToString(System.Security.Cryptography.HMACSHA256.HashData(Kalit, System.Text.Encoding.UTF8.GetBytes(matn)));
        static string Yoz(string m) => System.Buffers.Text.Base64Url.EncodeToString(System.Text.Encoding.UTF8.GetBytes(m));
    }
}

[TestClass]
public sealed class Vazifa183Tests : ServerTest
{
    private const string Yol = "/api/eslatmalar";

    [TestMethod]
    public async Task Yaratish()
    {
        var server = await Yoq("Vazifa183");
        var oldin = DateTimeOffset.UtcNow.AddSeconds(-1);
        var e = Oqi(await server.Post(Yol, """{ "sarlavha": "Non", "matn": "2 ta", "yaratildi": "2001-01-01T00:00:00Z" }"""), HttpStatusCode.Created, "POST");
        Assert.AreEqual((1, "Non", "2 ta"), (e.Id, e.Sarlavha, e.Matn));
        Assert.AreEqual(e.Yaratildi, e.Ozgardi, "Yangi eslatmada ikki sana teng.");
        Assert.IsTrue(e.Yaratildi >= oldin && e.Yaratildi <= DateTimeOffset.UtcNow.AddSeconds(1), $"`yaratildi` hozirgi vaqt (UTC) bo'lsin, sizda `{e.Yaratildi:O}`.");
        Assert.IsNull(Oqi(await server.Post(Yol, """{ "sarlavha": "Sut" }"""), HttpStatusCode.Created, "Matnsiz POST").Matn);
        Assert.AreEqual(e, Oqi(await server.Get(Yol + "/1"), HttpStatusCode.OK, "GET"));

        foreach(var tana in new[] { "{}", """{ "sarlavha": "" }""", """{ "matn": "2 ta" }""" })
        {
            Kod(HttpStatusCode.BadRequest, await server.Post(Yol, tana), $"POST {tana}");
            Kod(HttpStatusCode.BadRequest, await Sora(server, HttpMethod.Put, "/1", tana), $"PUT {tana}");
        }
        Kod(HttpStatusCode.BadRequest, await Sora(server, HttpMethod.Patch, "/1", """{ "sarlavha": "" }"""), "PATCH bo'sh sarlavha bilan");
        Assert.AreEqual(e, Oqi(await server.Get(Yol + "/1"), HttpStatusCode.OK, "Noto'g'ri so'rovlardan keyin"));
    }

    [TestMethod]
    public async Task Almashtirish()
    {
        var server = await Yoq("Vazifa183");
        var asl = Oqi(await server.Post(Yol, """{ "sarlavha": "Non", "matn": "2 ta" }"""), HttpStatusCode.Created, "POST");
        await Task.Delay(30);
        Tekshir(await Sora(server, HttpMethod.Put, "/1", """{ "sarlavha": "Non", "matn": "2 ta" }"""), "PUT, xuddi shu qiymatlar bilan");
        Assert.AreEqual(asl, Oqi(await server.Get(Yol + "/1"), HttpStatusCode.OK, "GET"), "Hech narsa o'zgarmadi: `ozgardi` ham eskisi bo'lsin.");

        var javob = Oqi(await Sora(server, HttpMethod.Put, "/1", """{ "id": 7, "sarlavha": "Sut", "yaratildi": "2001-01-01T00:00:00Z" }"""), HttpStatusCode.OK, "PUT");
        var yangi = Oqi(await server.Get(Yol + "/1"), HttpStatusCode.OK, "GET");
        Assert.AreEqual(yangi, javob, "PUT javobi bazadagi bilan bir xil bo'lsin.");
        Assert.AreEqual((1, "Sut", null), (yangi.Id, yangi.Sarlavha, yangi.Matn), "PUT to'liq almashtiradi.");
        Assert.AreEqual(asl.Yaratildi, yangi.Yaratildi, "`yaratildi` o'zgarmasin.");
        Assert.IsGreaterThan(asl.Ozgardi, yangi.Ozgardi, "`ozgardi` yangilansin.");
    }

    [TestMethod]
    public async Task QisminiOzgartirish()
    {
        var server = await Yoq("Vazifa183");
        var asl = Oqi(await server.Post(Yol, """{ "sarlavha": "Non", "matn": "2 ta" }"""), HttpStatusCode.Created, "POST");
        await Task.Delay(30);
        foreach(var tana in new[] { "{}", """{ "matn": null }""", """{ "matn": "2 ta" }""" })
        {
            Assert.AreEqual(asl, Oqi(await Sora(server, HttpMethod.Patch, "/1", tana), HttpStatusCode.OK, $"PATCH {tana}"), $"PATCH {tana}: hech narsa o'zgarmasin.");
        }
        var javob = Oqi(await Sora(server, HttpMethod.Patch, "/1", """{ "matn": "3 ta" }"""), HttpStatusCode.OK, "PATCH");
        Assert.AreEqual(("Non", "3 ta", asl.Yaratildi), (javob.Sarlavha, javob.Matn, javob.Yaratildi));
        Assert.IsGreaterThan(asl.Ozgardi, javob.Ozgardi, "`ozgardi` yangilansin.");
        Assert.AreEqual(javob, Oqi(await server.Get(Yol + "/1"), HttpStatusCode.OK, "GET"));
        Assert.AreEqual(("Sut", "3 ta"), Oqi(await Sora(server, HttpMethod.Patch, "/1", """{ "sarlavha": "Sut" }"""), HttpStatusCode.OK, "PATCH") is var s ? (s.Sarlavha, s.Matn) : default);
    }

    [TestMethod]
    public async Task YoqVaQaytaIshgaTushish()
    {
        Eslatma e;
        using(var server = await ServerRunner.Start("Vazifa183", Papka))
        {
            Kod(HttpStatusCode.NotFound, await server.Get(Yol + "/1"), "GET");
            Kod(HttpStatusCode.NotFound, await Sora(server, HttpMethod.Put, "/1", """{ "sarlavha": "Non" }"""), "PUT");
            Kod(HttpStatusCode.NotFound, await Sora(server, HttpMethod.Patch, "/1", """{ "sarlavha": "Non" }"""), "PATCH");
            e = Oqi(await server.Post(Yol, """{ "sarlavha": "Non" }"""), HttpStatusCode.Created, "POST");
        }

        Assert.IsTrue(File.Exists(Path.Combine(Papka, "eslatma.db")), "Baza fayli `eslatma.db` bo'lsin.");
        Assert.AreEqual(e, Oqi(await (await Yoq("Vazifa183")).Get(Yol + "/1"), HttpStatusCode.OK, "Qayta ishga tushgandan keyin"));
    }

    private static Task<Javob> Sora(ServerRunner server, HttpMethod usul, string yol, string tana)
        => server.Send(new(usul, Yol + yol) { Content = new StringContent(tana, System.Text.Encoding.UTF8, "application/json") });

    private static void Tekshir(Javob javob, string nima) => Oqi(javob, HttpStatusCode.OK, nima);

    private static Eslatma Oqi(Javob javob, HttpStatusCode kod, string nima)
    {
        Kod(kod, javob, nima);
        var e = JsonSerializer.Deserialize<Eslatma>(javob.Tana, JsonSerializerOptions.Web)!;
        Assert.AreEqual(TimeSpan.Zero, e.Ozgardi.Offset, $"{nima}: sana UTC da bo'lsin.");
        return e;
    }

    private sealed record Eslatma(int Id, string Sarlavha, string? Matn, DateTimeOffset Yaratildi, DateTimeOffset Ozgardi);
}

[TestClass]
public sealed class Vazifa184Tests : ServerTest
{
    [TestMethod]
    public async Task SinfVaOquvchilar()
    {
        var server = await Yoq("Vazifa184");
        Json("[]", await server.Get("/api/sinflar"), "Boshida bo'sh");
        await Toldir(server);
        Json("""[{ "id": 1, "nom": "5-A", "soni": 2 }, { "id": 2, "nom": "5-B", "soni": 1 }, { "id": 3, "nom": "6-A", "soni": 0 }]""", await server.Get("/api/sinflar"), "Ro'yxat");
        Json("""{ "id": 1, "nom": "5-A", "oquvchilar": [{ "id": 1, "ism": "Ali" }, { "id": 3, "ism": "Guli" }] }""", await server.Get("/api/sinflar/1"), "Bitta sinf");
        Json("""{ "id": 3, "nom": "6-A", "oquvchilar": [] }""", await server.Get("/api/sinflar/3"), "Bo'sh sinf");
    }

    [TestMethod]
    public async Task Kochirish()
    {
        var server = await Yoq("Vazifa184");
        await Toldir(server);
        Kod(HttpStatusCode.NoContent, await Otkaz(server, 1, 2), "Ali 5-B ga");
        Json("""{ "id": 2, "nom": "5-B", "oquvchilar": [{ "id": 1, "ism": "Ali" }, { "id": 2, "ism": "Vali" }] }""", await server.Get("/api/sinflar/2"), "Yangi sinfi");
        Json("""{ "id": 1, "nom": "5-A", "oquvchilar": [{ "id": 3, "ism": "Guli" }] }""", await server.Get("/api/sinflar/1"), "Eski sinfi");
        Kod(HttpStatusCode.NotFound, await Otkaz(server, 3, 99), "Yo'q sinfga o'tkazish");
        Kod(HttpStatusCode.NotFound, await Otkaz(server, 99, 1), "Yo'q o'quvchini o'tkazish");
        Json("""{ "id": 1, "nom": "5-A", "oquvchilar": [{ "id": 3, "ism": "Guli" }] }""", await server.Get("/api/sinflar/1"), "Guli joyida qolsin");
    }

    [TestMethod]
    public async Task Ochirish()
    {
        var server = await Yoq("Vazifa184");
        await Toldir(server);
        Kod(HttpStatusCode.Conflict, await Ochir(server, "/api/sinflar/1"), "O'quvchisi bor sinf");
        Json("""{ "id": 1, "nom": "5-A", "oquvchilar": [{ "id": 1, "ism": "Ali" }, { "id": 3, "ism": "Guli" }] }""", await server.Get("/api/sinflar/1"), "Hech kim yo'qolmasin");
        Kod(HttpStatusCode.NoContent, await Ochir(server, "/api/sinflar/3"), "Bo'sh sinf");
        Kod(HttpStatusCode.NoContent, await Ochir(server, "/api/oquvchilar/2"), "O'quvchi");
        Kod(HttpStatusCode.NoContent, await Ochir(server, "/api/sinflar/2"), "Bo'shab qolgan sinf");
        Json("""[{ "id": 1, "nom": "5-A", "soni": 2 }]""", await server.Get("/api/sinflar"), "Oxirida");
    }

    [TestMethod]
    public async Task YoqVaQaytaIshgaTushish()
    {
        using(var server = await ServerRunner.Start("Vazifa184", Papka))
        {
            Kod(HttpStatusCode.NotFound, await server.Get("/api/sinflar/1"), "GET");
            Kod(HttpStatusCode.NotFound, await server.Post("/api/sinflar/1/oquvchilar", """{ "ism": "Ali" }"""), "Yo'q sinfga o'quvchi");
            Kod(HttpStatusCode.NotFound, await Ochir(server, "/api/sinflar/1"), "DELETE sinf");
            Kod(HttpStatusCode.NotFound, await Ochir(server, "/api/oquvchilar/1"), "DELETE o'quvchi");
            await Toldir(server);
        }

        Assert.IsTrue(File.Exists(Path.Combine(Papka, "maktab.db")), "Baza fayli `maktab.db` bo'lsin.");
        var qayta = await Yoq("Vazifa184");
        Json("""{ "id": 2, "nom": "5-B", "oquvchilar": [{ "id": 2, "ism": "Vali" }] }""", await qayta.Get("/api/sinflar/2"), "Qayta ishga tushgandan keyin");
    }

    private static async Task Toldir(ServerRunner server)
    {
        foreach(var (id, nom) in new[] { (1, "5-A"), (2, "5-B"), (3, "6-A") })
        {
            var javob = await server.Post("/api/sinflar", $$"""{ "nom": "{{nom}}" }""");
            Kod(HttpStatusCode.Created, javob, "Yangi sinf");
            Json($$"""{ "id": {{id}}, "nom": "{{nom}}" }""", javob, "Yangi sinf");
        }
        foreach(var (id, ism, sinf) in new[] { (1, "Ali", 1), (2, "Vali", 2), (3, "Guli", 1) })
        {
            var javob = await server.Post($"/api/sinflar/{sinf}/oquvchilar", $$"""{ "ism": "{{ism}}" }""");
            Kod(HttpStatusCode.Created, javob, "Yangi o'quvchi");
            Json($$"""{ "id": {{id}}, "ism": "{{ism}}" }""", javob, "Yangi o'quvchi");
        }
    }

    private static Task<Javob> Otkaz(ServerRunner server, int oquvchi, int sinf)
        => server.Send(new(HttpMethod.Put, $"/api/oquvchilar/{oquvchi}/sinf") { Content = new StringContent($$"""{ "sinfId": {{sinf}} }""", System.Text.Encoding.UTF8, "application/json") });

    private static Task<Javob> Ochir(ServerRunner server, string yol) => server.Send(new(HttpMethod.Delete, yol));
}

[TestClass]
public sealed class Vazifa185Tests : ServerTest
{
    [TestMethod]
    public async Task Yozilish()
    {
        var server = await Yoq("Vazifa185");
        Json("[]", await server.Get("/api/togaraklar"), "Boshida bo'sh");
        await Toldir(server);
        Json("""[{ "id": 1, "nom": "Shaxmat", "soni": 2 }, { "id": 2, "nom": "Futbol", "soni": 1 }, { "id": 3, "nom": "Rasm", "soni": 0 }]""", await server.Get("/api/togaraklar"), "Ro'yxat");
        Json("""{ "id": 2, "ism": "Vali", "togaraklar": ["Futbol", "Shaxmat"] }""", await server.Get("/api/oquvchilar/2"), "Valining to'garaklari, nomi bo'yicha");
        Json("""{ "id": 3, "ism": "Guli", "togaraklar": [] }""", await server.Get("/api/oquvchilar/3"), "To'garagi yo'q o'quvchi");

        Kod(HttpStatusCode.NoContent, await Azo(server, HttpMethod.Put, 1, 2), "Ikkinchi marta yozilish");
        Json("""{ "id": 2, "ism": "Vali", "togaraklar": ["Futbol", "Shaxmat"] }""", await server.Get("/api/oquvchilar/2"), "Takror yozilgandan keyin");
    }

    [TestMethod]
    public async Task Chiqish()
    {
        var server = await Yoq("Vazifa185");
        await Toldir(server);
        Kod(HttpStatusCode.NoContent, await Azo(server, HttpMethod.Delete, 1, 2), "Vali shaxmatdan chiqdi");
        Kod(HttpStatusCode.NotFound, await Azo(server, HttpMethod.Delete, 1, 2), "A'zo bo'lmagan o'quvchini chiqarish");
        Json("""{ "id": 2, "ism": "Vali", "togaraklar": ["Futbol"] }""", await server.Get("/api/oquvchilar/2"), "Vali o'chmasin, futbolda qolsin");
        Kod(HttpStatusCode.NoContent, await server.Send(new(HttpMethod.Delete, "/api/oquvchilar/2")), "O'quvchini o'chirish");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/oquvchilar/2"), "O'chirilgan o'quvchi");
        Json("""[{ "id": 1, "nom": "Shaxmat", "soni": 1 }, { "id": 2, "nom": "Futbol", "soni": 0 }, { "id": 3, "nom": "Rasm", "soni": 0 }]""", await server.Get("/api/togaraklar"), "To'garaklar joyida");
    }

    [TestMethod]
    public async Task YoqVaQaytaIshgaTushish()
    {
        using(var server = await ServerRunner.Start("Vazifa185", Papka))
        {
            await Toldir(server);
            foreach(var usul in new[] { HttpMethod.Put, HttpMethod.Delete })
            {
                Kod(HttpStatusCode.NotFound, await Azo(server, usul, 99, 1), $"{usul}: yo'q to'garak");
                Kod(HttpStatusCode.NotFound, await Azo(server, usul, 1, 99), $"{usul}: yo'q o'quvchi");
            }
            Kod(HttpStatusCode.NotFound, await server.Get("/api/oquvchilar/99"), "GET yo'q o'quvchi");
            Kod(HttpStatusCode.NotFound, await server.Send(new(HttpMethod.Delete, "/api/oquvchilar/99")), "DELETE yo'q o'quvchi");
        }

        Assert.IsTrue(File.Exists(Path.Combine(Papka, "togarak.db")), "Baza fayli `togarak.db` bo'lsin.");
        var qayta = await Yoq("Vazifa185");
        Json("""{ "id": 2, "ism": "Vali", "togaraklar": ["Futbol", "Shaxmat"] }""", await qayta.Get("/api/oquvchilar/2"), "Qayta ishga tushgandan keyin");
    }

    private static async Task Toldir(ServerRunner server)
    {
        foreach(var (id, nom) in new[] { (1, "Shaxmat"), (2, "Futbol"), (3, "Rasm") })
        {
            var javob = await server.Post("/api/togaraklar", $$"""{ "nom": "{{nom}}" }""");
            Kod(HttpStatusCode.Created, javob, "Yangi to'garak");
            Json($$"""{ "id": {{id}}, "nom": "{{nom}}" }""", javob, "Yangi to'garak");
        }
        foreach(var (id, ism) in new[] { (1, "Ali"), (2, "Vali"), (3, "Guli") })
        {
            var javob = await server.Post("/api/oquvchilar", $$"""{ "ism": "{{ism}}" }""");
            Kod(HttpStatusCode.Created, javob, "Yangi o'quvchi");
            Json($$"""{ "id": {{id}}, "ism": "{{ism}}" }""", javob, "Yangi o'quvchi");
        }
        foreach(var (togarak, oquvchi) in new[] { (1, 1), (1, 2), (2, 2) })
        {
            Kod(HttpStatusCode.NoContent, await Azo(server, HttpMethod.Put, togarak, oquvchi), "Yozilish");
        }
    }

    private static Task<Javob> Azo(ServerRunner server, HttpMethod usul, int togarak, int oquvchi) => server.Send(new(usul, $"/api/togaraklar/{togarak}/azolar/{oquvchi}"));
}

[TestClass]
public sealed class Vazifa189Tests : ServerTest
{
    private const string Oraliq = "08:00 dan 20:00 gacha bo'lsin", Yarim = "Butun soatda yoki yarimda boshlanadi";

    [TestMethod]
    public async Task Togri()
    {
        var server = await Yoq("Vazifa189");
        foreach(var vaqt in new[] { "08:00:00", "14:30:00", "19:30:00", "20:00:00" })
        {
            Json($$"""{ "nom": "C#", "boshlanadi": "{{vaqt}}", "zaxira": null }""", await Sora(server, $"\"{vaqt}\""), vaqt);
        }
        Json("""{ "nom": "C#", "boshlanadi": "09:00:00", "zaxira": "10:30:00" }""", await Sora(server, "\"09:00:00\"", "\"10:30:00\""), "Zaxira vaqti bilan");
    }

    [TestMethod]
    [DataRow("07:30:00", Oraliq)]
    [DataRow("07:59:00", Oraliq)]
    [DataRow("20:00:01", Oraliq)]
    [DataRow("20:30:00", Oraliq)]
    [DataRow("00:00:00", Oraliq)]
    [DataRow("08:01:00", Yarim)]
    [DataRow("14:15:00", Yarim)]
    [DataRow("14:30:15", Yarim)]
    [DataRow("19:59:00", Yarim)]
    public async Task Xato(string vaqt, string xabar) => Tekshir([("boshlanadi", xabar)], await Sora(await Yoq("Vazifa189"), $"\"{vaqt}\""), vaqt);

    [TestMethod]
    public async Task IkkiMaydonVaYoq()
    {
        var server = await Yoq("Vazifa189");
        Tekshir([("boshlanadi", Oraliq), ("zaxira", Yarim)], await Sora(server, "\"07:00:00\"", "\"14:10:00\""), "Ikkala maydon xato");
        Tekshir([("zaxira", Oraliq)], await Sora(server, "\"09:00:00\"", "\"21:00:00\""), "Faqat zaxira xato");
        Tekshir([("boshlanadi", "Vaqt kerak")], await Sora(server, "null"), "`boshlanadi: null`");
        Tekshir([("boshlanadi", "Vaqt kerak")], await server.Post("/api/darslar", """{ "nom": "C#" }"""), "`boshlanadi` yuborilmagan");
    }

    [TestMethod]
    public async Task BirdanKop()
    {
        var server = await Yoq("Vazifa189");
        await Task.WhenAll(Enumerable.Range(0, 2000).Select(async i =>
        {
            var (vaqt, xabar) = i % 2 == 0 ? ("07:00:00", Oraliq) : ("14:10:00", Yarim);
            Tekshir([("boshlanadi", xabar)], await Sora(server, $"\"{vaqt}\""), $"Bir vaqtda kelgan so'rovlardan biri ({vaqt}) boshqaning xabarini oldi");
        }));
    }

    private static Task<Javob> Sora(ServerRunner server, string boshlanadi, string zaxira = "null")
        => server.Post("/api/darslar", $$"""{ "nom": "C#", "boshlanadi": {{boshlanadi}}, "zaxira": {{zaxira}} }""");

    private static void Tekshir((string Maydon, string Xabar)[] kutilgan, Javob javob, string nima) => Xatolar.Tekshir(kutilgan, javob, nima);
}

/// <summary>Compares the `errors` part of a 400 answer; the case of field names does not matter.</summary>
internal static class Xatolar
{
    public static void Tekshir((string Maydon, string Xabar)[] kutilgan, Javob javob, string nima)
    {
        Assert.AreEqual(HttpStatusCode.BadRequest, javob.Kod, $"{nima}: status kod boshqa. Javob: `{javob.Tana}`");
        Assert.IsTrue(javob.Json.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object, $"{nima}: javobda `errors` yo'q: `{javob.Tana}`");
        var bor = errors.EnumerateObject().SelectMany(m => m.Value.EnumerateArray().Select(x => $"{m.Name}: {x}"));
        CollectionAssert.AreEquivalent(
            kutilgan.Select(k => $"{k.Maydon}: {k.Xabar}".ToLowerInvariant()).ToArray(),
            bor.Select(b => b.ToLowerInvariant()).ToArray(),
            $"{nima}. Kutilgan xatolar: {string.Join("; ", kutilgan)}. Javob: `{javob.Tana}`");
    }
}

[TestClass]
public sealed class Vazifa190Tests : ServerTest
{
    private const string Choy = """[{ "nom": "Choy", "narx": 30000, "soni": 2 }]""";

    [TestMethod]
    public async Task Togri()
    {
        var server = await Yoq("Vazifa190");
        Json("""{ "jami": 60000 }""", await Sora(server, true, "\"Chilonzor 5\"", Choy), "Yetkazish bilan");
        Json("""{ "jami": 60000 }""", await Sora(server, false, "null", Choy), "Olib ketish");
        Json("""{ "jami": 100 }""", await Sora(server, false, "\"\"", """[{ "nom": "Gugurt", "narx": 1, "soni": 100 }]"""), "Olib ketishda 50000 sharti yo'q, 100 dona mumkin");
        Json("""{ "jami": 50000 }""", await Sora(server, true, "\"A\"", """[{ "nom": "Non", "narx": 5000, "soni": 4 }, { "nom": "Choy", "narx": 30000, "soni": 1 }]"""), "Roppa-rosa 50000");
    }

    [TestMethod]
    public async Task Manzil()
    {
        var server = await Yoq("Vazifa190");
        foreach(var manzil in new[] { "null", "\"\"" })
        {
            Xatolar.Tekshir([("Manzil", "Manzil kerak")], await Sora(server, true, manzil, Choy), $"Yetkazish bor, manzil {manzil}");
        }
        Xatolar.Tekshir([("Manzil", "Manzil ortiqcha")], await Sora(server, false, "\"Chilonzor 5\"", Choy), "Yetkazish yo'q, manzil bor");
    }

    [TestMethod]
    public async Task Savat()
    {
        var server = await Yoq("Vazifa190");
        Xatolar.Tekshir([("Mahsulotlar", "Savat bo'sh")], await Sora(server, true, "\"A\"", "[]"), "Bo'sh savat");
        Xatolar.Tekshir([("Mahsulotlar", "Yetkazish 50000 so'mdan")], await Sora(server, true, "\"A\"", """[{ "nom": "Non", "narx": 49999, "soni": 1 }]"""), "49999");
        Xatolar.Tekshir(
            [("Mahsulotlar[1].Soni", "Soni 1 dan 100 gacha"), ("Mahsulotlar[2].Soni", "Soni 1 dan 100 gacha"), ("Mahsulotlar[2].Narx", "Narx musbat bo'lsin")],
            await Sora(server, true, "\"A\"", """[{ "nom": "Non", "narx": 1000, "soni": 1 }, { "nom": "Tuz", "narx": 100, "soni": 101 }, { "nom": "Suv", "narx": 0, "soni": 0 }]"""), "Ikkinchi va uchinchi mahsulot xato");
    }

    [TestMethod]
    public async Task HammasiBirdan()
    {
        var server = await Yoq("Vazifa190");
        Xatolar.Tekshir([("Mijoz", "Ism kerak"), ("Manzil", "Manzil kerak"), ("Mahsulotlar", "Savat bo'sh")], await server.Post("/api/buyurtmalar", """{ "yetkazish": true }"""), "Maydonlar yuborilmagan");
        Xatolar.Tekshir([("Mijoz", "Ism kerak"), ("Manzil", "Manzil ortiqcha"), ("Mahsulotlar[0].Soni", "Soni 1 dan 100 gacha")],
            await server.Post("/api/buyurtmalar", """{ "mijoz": " ", "yetkazish": false, "manzil": "A", "mahsulotlar": [{ "nom": "Non", "narx": 1, "soni": -1 }] }"""), "Uchta xato");
    }

    private static Task<Javob> Sora(ServerRunner server, bool yetkazish, string manzil, string mahsulotlar)
        => server.Post("/api/buyurtmalar", $$"""{ "mijoz": "Ali", "yetkazish": {{(yetkazish ? "true" : "false")}}, "manzil": {{manzil}}, "mahsulotlar": {{mahsulotlar}} }""");
}

[TestClass]
public sealed class Vazifa191Tests : ServerTest
{
    [TestMethod]
    public async Task KirimVaChiqim()
    {
        var server = await Yoq("Vazifa191");
        Json("[]", await server.Get("/api/jurnal"), "Boshida jurnal bo'sh");
        Json("""{ "qoldiq": 5000 }""", await Sora(server, "kirim", 5000, "Ali"), "Kirim");
        Json("""{ "qoldiq": 3000 }""", await Sora(server, "chiqim", 2000, "Guli"), "Chiqim");
        Json("""{ "qoldiq": 3000 }""", await server.Get("/api/kassa"), "Qoldiq");
        Json("""[{ "kim": "Ali", "ish": "kirim", "kod": 200 }, { "kim": "Guli", "ish": "chiqim", "kod": 200 }]""", await server.Get("/api/jurnal"), "Jurnal: `GET` lar yozilmaydi");
    }

    [TestMethod]
    public async Task RadEtilganlar()
    {
        var server = await Yoq("Vazifa191");
        await Sora(server, "kirim", 1000, "Ali");
        Kod(HttpStatusCode.Conflict, await Sora(server, "chiqim", 1001, "Vali"), "Qoldiqdan ko'p");
        Kod(HttpStatusCode.BadRequest, await Sora(server, "kirim", 0, "Vali"), "Nol so'm");
        Kod(HttpStatusCode.BadRequest, await Sora(server, "chiqim", -500, "Vali"), "Manfiy chiqim");
        Kod(HttpStatusCode.Unauthorized, await Sora(server, "chiqim", 100, null), "`X-Kim` yo'q");
        Kod(HttpStatusCode.Unauthorized, await Sora(server, "kirim", 100, " "), "`X-Kim` bo'sh");
        Kod(HttpStatusCode.NotFound, await server.Get("/api/kassa/yoq"), "Yo'q manzil");
        Json("""{ "qoldiq": 1000 }""", await server.Get("/api/kassa"), "Pul o'zgarmasin");
        Json("""
            [{ "kim": "Ali", "ish": "kirim", "kod": 200 }, { "kim": "Vali", "ish": "chiqim", "kod": 409 }, { "kim": "Vali", "ish": "kirim", "kod": 400 },
             { "kim": "Vali", "ish": "chiqim", "kod": 400 }, { "kim": "noma'lum", "ish": "chiqim", "kod": 401 }, { "kim": "noma'lum", "ish": "kirim", "kod": 401 }]
            """, await server.Get("/api/jurnal"), "Rad etilganlar ham jurnalda");
    }

    [TestMethod]
    public async Task BirdanKop()
    {
        var server = await Yoq("Vazifa191");
        await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Sora(server, "kirim", 10, "Ali")));
        Json("""{ "qoldiq": 1000 }""", await server.Get("/api/kassa"), "100 ta kirim birdan");
        var chiqimlar = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Sora(server, "chiqim", 20, "Vali")));
        Assert.AreEqual(50, chiqimlar.Count(j => j.Kod == HttpStatusCode.OK), "1000 so'mdan 20 tadan faqat 50 marta olish mumkin.");
        Json("""{ "qoldiq": 0 }""", await server.Get("/api/kassa"), "Kassa bo'shadi");
        Assert.AreEqual(200, (await server.Get("/api/jurnal")).Json.GetArrayLength(), "Jurnalda hamma so'rov bo'lsin.");
    }

    private static Task<Javob> Sora(ServerRunner server, string ish, long summa, string? kim)
    {
        HttpRequestMessage sorov = new(HttpMethod.Post, $"/api/kassa/{ish}") { Content = new StringContent($$"""{ "summa": {{summa}} }""", System.Text.Encoding.UTF8, "application/json") };
        if(kim is not null) sorov.Headers.TryAddWithoutValidation("X-Kim", kim);
        return server.Send(sorov);
    }
}
