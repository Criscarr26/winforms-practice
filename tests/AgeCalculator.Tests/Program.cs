using FDPSS06;

var cases = new (string Input, DateTime Today, int Expected)[]
{
    ("18061990", new DateTime(2026, 6, 17), 35),
    ("18061990", new DateTime(2026, 6, 18), 36),
    ("29022000", new DateTime(2025, 2, 28), 24),
    ("31122000", new DateTime(2026, 1, 1), 25)
};

foreach (var testCase in cases)
{
    var actual = AgeCalculator.Calculate(testCase.Input, testCase.Today);
    if (actual != testCase.Expected)
        throw new Exception($"{testCase.Input}: expected {testCase.Expected}, got {actual}");
    Console.WriteLine($"PASS {testCase.Input} => {actual}");
}

AssertThrows<FormatException>(() => AgeCalculator.Calculate("32132000", new DateTime(2026, 1, 1)));
AssertThrows<FormatException>(() => AgeCalculator.Calculate("1/1/2000", new DateTime(2026, 1, 1)));
AssertThrows<ArgumentOutOfRangeException>(() => AgeCalculator.Calculate("01012027", new DateTime(2026, 1, 1)));
Console.WriteLine("PASS invalid and future dates rejected");

static void AssertThrows<TException>(Action action) where TException : Exception
{
    try { action(); }
    catch (TException) { return; }
    throw new Exception($"Expected {typeof(TException).Name}");
}
