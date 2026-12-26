using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Vazifalar.Tests;

/// <summary>
/// Runs a student's console program in-process and returns what it printed.
/// Lines in <c>input</c> are what the user types; without them the input is empty.
/// </summary>
internal static class TaskRunner
{
    public static string[] Run(string project, params string[] input)
    {
        var assembly = Assembly.Load(project);
        var entry = assembly.EntryPoint
            ?? throw new AssertFailedException($"{project}: dastur topilmadi.");

        var originalOut = Console.Out;
        var originalIn = Console.In;
        var originalCulture = CultureInfo.CurrentCulture;
        var output = new StringWriter();
        try
        {
            // Same number format on every computer (1,234 not 1 234).
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.SetOut(output);
            Console.SetIn(new StringReader(string.Join("\n", input)));
            var args = entry.GetParameters().Length == 0 ? null : new object[] { Array.Empty<string>() };
            entry.Invoke(null, args);
        }
        catch(TargetInvocationException e) when(e.InnerException is not null)
        {
            throw new AssertFailedException(
                $"{project}: dastur xato bilan to'xtadi: {e.InnerException.GetType().Name}: {e.InnerException.Message}");
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetIn(originalIn);
            CultureInfo.CurrentCulture = originalCulture;
        }

        var text = output.ToString().Replace("\r\n", "\n").TrimEnd('\n');
        if(text.Trim() == "TODO")
        {
            Assert.Inconclusive($"{project}: vazifa hali boshlanmagan (TODO).");
        }

        return text.Length == 0 ? [] : text.Split('\n');
    }

    public static string Source(string project)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while(dir is not null && !File.Exists(Path.Combine(dir.FullName, "CSharpVazifalar.slnx")))
        {
            dir = dir.Parent;
        }

        if(dir is null)
        {
            throw new AssertFailedException("Repo papkasi topilmadi.");
        }

        var code = File.ReadAllText(Path.Combine(dir.FullName, "vazifalar", project, "Program.cs"));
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
