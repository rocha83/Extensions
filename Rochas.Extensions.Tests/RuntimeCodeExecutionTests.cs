using System;
using System.Threading.Tasks;
using FluentAssertions;
using Rochas.Extensions;

namespace Rochas.Extensions.Tests;

public class RuntimeCodeExecutionTests
{
    [Fact]
    public async Task ExecuteAsSourceCode_SimpleExpression_ReturnsResult()
    {
        var result = await "1 + 1".ExecuteAsSourceCode(new object(), new[] { typeof(object) });

        result.Should().Be(2);
    }

    [Fact]
    public async Task ExecuteAsSourceCode_WithGlobals_CanAccessGlobals()
    {
        var globals = new ScriptGlobals { Value = 10 };

        var result = await "Value * 2".ExecuteAsSourceCode(globals, new[] { typeof(ScriptGlobals) });

        result.Should().Be(20);
    }

    [Fact]
    public async Task ExecuteAsSourceCode_AllowsDateTime_ReturnsComputedResult()
    {
        var result = await "DateTime.Now.Year > 2000".ExecuteAsSourceCode(new object(), new[] { typeof(DateTime) }, 10000);

        result.Should().Be(true);
    }

    [Fact]
    public async Task ExecuteAsSourceCode_NullAllowedTypes_ThrowsArgumentException()
    {
        var act = () => "1".ExecuteAsSourceCode(new object(), null);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ExecuteAsSourceCode_EmptyAllowedTypes_ThrowsArgumentException()
    {
        var act = () => "1".ExecuteAsSourceCode(new object(), Array.Empty<Type>());

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task ExecuteAsSourceCode_InvalidSourceCode_ThrowsCompilationError()
    {
        var act = () => "this is not valid c# ###".ExecuteAsSourceCode(new object(), new[] { typeof(object) });

        await act.Should().ThrowAsync<Exception>()
                 .WithMessage("Script compilation error:*");
    }

    [Fact]
    public async Task ExecuteAsSourceCode_ExceedsTimeout_ThrowsTimeoutException()
    {
        var act = () => "while (true) { }".ExecuteAsSourceCode(new object(), new[] { typeof(object) }, timeoutMs: 200);

        await act.Should().ThrowAsync<TimeoutException>()
                 .WithMessage("Execution time exceeded 200ms.");
    }

    public class ScriptGlobals
    {
        public int Value { get; set; }
    }
}
