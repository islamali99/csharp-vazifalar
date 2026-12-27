using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.RegularExpressions;

namespace Vazifalar.Tests;

/// <summary>
/// Runs a student's console program in-process and returns what it printed.
/// Lines in <c>input</c> are what the user types; without them the input is empty.
/// </summary>
internal static class TaskRunner
{
    public static string[] Run(string project, params string[] input)
        => Run(Assembly.Load(project), project, input);

    /// <summary>Loads the program again, so that its static members start from zero.</summary>
    public static string[] RunFresh(string project, params string[] input)
        => Run(new AssemblyLoadContext(project).LoadFromAssemblyPath(Assembly.Load(project).Location), project, input);

    private static string[] Run(Assembly assembly, string project, string[] input)
    {
        var entry = assembly.EntryPoint
            ?? throw new AssertFailedException($"{project}: dastur topilmadi.");

        var originalOut = Console.Out;
        var originalIn = Console.In;
        var output = new LimitedWriter();
        Exception? error = null;
        // On its own thread: an endless loop must fail the test, not hang it.
        var thread = new Thread(() =>
        {
            try
            {
                // Same number format on every computer (1,234 not 1 234).
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                var args = entry.GetParameters().Length == 0 ? null : new object[] { Array.Empty<string>() };
                entry.Invoke(null, args);
            }
            catch(Exception e)
            {
                error = e is TargetInvocationException { InnerException: { } inner } ? inner : e;
            }
        })
        {
            IsBackground = true
        };

        try
        {
            Console.SetOut(output);
            Console.SetIn(new LimitedReader(string.Join("\n", input)));
            thread.Start();
            if(!thread.Join(TimeSpan.FromSeconds(5)))
            {
                throw new AssertFailedException(Endless(project));
            }
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetIn(originalIn);
        }

        if(error is EndlessLoopException)
        {
            throw new AssertFailedException(Endless(project));
        }

        if(error is not null)
        {
            throw new AssertFailedException(
                $"{project}: dastur xato bilan to'xtadi: {error.GetType().Name}: {error.Message}");
        }

        var text = output.ToString().Replace("\r\n", "\n").TrimEnd('\n');
        if(text.Trim() == "TODO")
        {
            Assert.Inconclusive($"{project}: vazifa hali boshlanmagan (TODO).");
        }

        return text.Length == 0 ? [] : text.Split('\n');
    }

    private static string Endless(string project)
        => $"{project}: sikl to'xtamayapti (cheksiz sikl). Shartni va qadamni tekshiring.";

    private sealed class EndlessLoopException : Exception;

    /// <summary>Stops a program that prints without end.</summary>
    private sealed class LimitedWriter : StringWriter
    {
        private const int MaxLength = 1_000_000;

        public override void Write(char value)
        {
            Check();
            base.Write(value);
        }

        public override void Write(char[] buffer, int index, int count)
        {
            Check();
            base.Write(buffer, index, count);
        }

        public override void Write(string? value)
        {
            Check();
            base.Write(value);
        }

        private void Check()
        {
            if(GetStringBuilder().Length > MaxLength)
            {
                throw new EndlessLoopException();
            }
        }
    }

    /// <summary>Stops a program that keeps asking for input after it has ended.</summary>
    private sealed class LimitedReader(string text) : StringReader(text)
    {
        private const int MaxEmptyReads = 1_000;
        private int emptyReads;

        public override string? ReadLine()
        {
            var line = base.ReadLine();
            if(line is null && ++emptyReads > MaxEmptyReads)
            {
                throw new EndlessLoopException();
            }

            return line;
        }
    }

    /// <summary>The root folder of the repo.</summary>
    public static string Repo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null && !File.Exists(Path.Combine(dir.FullName, "CSharpVazifalar.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new AssertFailedException("Repo papkasi topilmadi.");
    }

    public static string Source(string project, string file = "Program.cs")
    {
        var code = File.ReadAllText(Path.Combine(Repo(), "vazifalar", project, file));
        // Drop comments so that words inside them are not counted as code.
        return Regex.Replace(code, @"//.*?$|/\*.*?\*/", "", RegexOptions.Multiline | RegexOptions.Singleline);
    }

    /// <summary>The student's own struct, declared without a namespace.</summary>
    public static Type Struct(string project, string name)
    {
        var type = Type(project, name, "struct");
        Assert.IsTrue(type.IsValueType, $"`{name}` `class` emas, `struct` bo'lsin.");
        return type;
    }

    /// <summary>Any type of the student's project, declared without a namespace.</summary>
    public static Type Type(string project, string name, string kind)
        => Assembly.Load(project).GetType(name)
            ?? throw new AssertFailedException($"`{name}` topilmadi: `{name}.cs` faylida `public {kind} {name}` bo'lsin, `namespace` yozmang.");

    /// <summary>Checks the names of the student's enum and, when written as Name=1, their numbers.</summary>
    public static Type Variants(string project, string name, string expected)
    {
        var type = Type(project, name, "enum");
        Assert.IsTrue(type.IsEnum, $"`{name}` `enum` bo'lsin.");
        var numbers = expected.Contains('=');
        var actual = Enum.GetValues(type).Cast<object>().Select(v => numbers ? $"{v}={Convert.ToInt32(v)}" : $"{v}");
        Assert.AreEqual(expected, string.Join(", ", actual), $"`{name}` variantlari boshqacha.");
        return type;
    }

    /// <summary>The student's own linked list: a class whose node type points to the next node.</summary>
    public static Type Chain(string project, string name)
    {
        const BindingFlags all = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = Type(project, name, "class");
        var fields = type.GetFields(all).Select(f => f.FieldType).ToArray();
        Assert.IsFalse(fields.Any(f => f != typeof(string) && typeof(System.Collections.IEnumerable).IsAssignableFrom(f)),
            $"`{name}` ichida massiv yoki tayyor to'plam ishlatmang, tugunlar zanjirini yozing.");
        Assert.IsTrue(fields.Any(f => f.GetFields(all).Any(next => next.FieldType == f)),
            $"`{name}` ichida zanjir topilmadi: tugun turi va keyingi tugunga havola bo'lsin.");
        return type;
    }

    public static void Has(string code, string pattern, string hint)
        => Assert.IsTrue(Regex.IsMatch(code, pattern), hint);

    public static void Lines(string[] expected, string[] actual)
    {
        var expectedText = string.Join("\n", expected);
        var actualText = string.Join("\n", actual);
        Assert.AreEqual(expectedText, actualText,
            $"\nKutilgan natija:\n{expectedText}\n\nSizning natijangiz:\n{actualText}\n");
    }

    public static void NotHardcoded(string code, string number, string hint)
    {
        Assert.IsFalse(Regex.IsMatch(code, $@"(?<![\w.]){Regex.Escape(number)}(?![\w.])"),
            $"Kodda {number} soni qo'lda yozilgan. {hint}");
    }
}
