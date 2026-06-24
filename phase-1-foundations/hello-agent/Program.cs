using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.ComponentModel;

// ============================================================================
// HELLO AGENT - Week 1: Your First AI Agent with Tool Calling
// ============================================================================
// This demonstrates the core agent loop (ReAct pattern):
//   1. User asks a question
//   2. LLM decides which tool to call (Action)
//   3. Tool executes and returns result (Observation)
//   4. LLM reasons about the result and responds (Thought → Answer)
//
// Two tools are registered:
//   - FileReader: reads files from disk
//   - Calculator: evaluates math expressions
//
// Watch the console output to see the full ReAct loop in action!
// ============================================================================

// --- Configuration ---
// Set your API key: dotnet user-secrets set "OpenAI:ApiKey" "sk-..."
// Or set environment variable: OPENAI_API_KEY
// For AWS Bedrock: see Phase 2, Week 9 (provider swap with abstraction layer)
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException(
        "Set OPENAI_API_KEY environment variable or use: dotnet user-secrets set \"OpenAI:ApiKey\" \"your-key\"");

var modelId = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o-mini";

// --- Build the Kernel with Tools ---
var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion(modelId, apiKey);
var kernel = builder.Build();

// Register our tool plugins
kernel.Plugins.AddFromObject(new FileReaderPlugin(), "FileReader");
kernel.Plugins.AddFromObject(new CalculatorPlugin(), "Calculator");

// --- Configure automatic tool calling (the "agent" behavior) ---
var executionSettings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

// --- Agent Loop ---
var chatHistory = new ChatHistory();
chatHistory.AddSystemMessage("""
    You are a helpful assistant that can read files and perform calculations.
    When the user asks about file contents, use the FileReader tool.
    When the user asks for math, use the Calculator tool.
    Always explain your reasoning step by step.
    """);

var chatService = kernel.GetRequiredService<IChatCompletionService>();

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║          🤖 Hello Agent - Week 1 ReAct Demo                 ║");
Console.WriteLine("║  Tools: FileReader, Calculator                              ║");
Console.WriteLine("║  Type 'quit' to exit | Watch the ReAct loop in action!      ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// Create a sample file for the agent to read
var sampleFile = Path.Combine(AppContext.BaseDirectory, "sample.txt");
await File.WriteAllTextAsync(sampleFile, """
    Project: Autonomous Engineering Platform
    Status: Phase 1 - Learning Foundations
    Tech Stack: C#, Semantic Kernel, AWS Bedrock, Kafka, React
    Current Week: Week 1 - How Agents Think
    Goal: Understand ReAct pattern, tool-calling, and agent loops
    """);
Console.WriteLine($"📄 Sample file created at: {sampleFile}");
Console.WriteLine();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("You > ");
    Console.ResetColor();

    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
        break;

    chatHistory.AddUserMessage(input);

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("┌─── ReAct Loop Starting ───────────────────────────────────────");
    Console.ResetColor();

    // Enable function call logging via a filter
    var result = await chatService.GetChatMessageContentAsync(
        chatHistory,
        executionSettings,
        kernel);

    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("└─── ReAct Loop Complete ───────────────────────────────────────");
    Console.ResetColor();
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Agent > ");
    Console.ResetColor();
    Console.WriteLine(result.Content);
    Console.WriteLine();

    chatHistory.AddAssistantMessage(result.Content ?? "");
}

Console.WriteLine("\n👋 Goodbye! Review the ReAct loop patterns above.");

// ============================================================================
// TOOLS (Plugins) - These are what make it an "agent" vs just a chatbot
// ============================================================================

/// <summary>
/// Tool 1: Reads files from disk. The agent decides WHEN to use this
/// based on the user's question (this is the "Action" in ReAct).
/// </summary>
public class FileReaderPlugin
{
    [KernelFunction("read_file")]
    [Description("Reads the contents of a file from the given file path. Use this when the user asks about file contents.")]
    public async Task<string> ReadFileAsync(
        [Description("The full path to the file to read")] string filePath)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"│  🔧 Tool Call: FileReader.read_file(\"{filePath}\")");
        Console.ResetColor();

        if (!File.Exists(filePath))
        {
            var result = $"Error: File not found at '{filePath}'";
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"│  📤 Result: {result}");
            Console.ResetColor();
            return result;
        }

        var content = await File.ReadAllTextAsync(filePath);
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"│  📤 Result: [{content.Length} chars] {content[..Math.Min(100, content.Length)]}...");
        Console.ResetColor();
        return content;
    }

    [KernelFunction("list_files")]
    [Description("Lists files in a directory. Use this when the user wants to know what files are available.")]
    public string ListFiles(
        [Description("The directory path to list files from")] string directoryPath)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"│  🔧 Tool Call: FileReader.list_files(\"{directoryPath}\")");
        Console.ResetColor();

        if (!Directory.Exists(directoryPath))
            return $"Error: Directory not found at '{directoryPath}'";

        var files = Directory.GetFiles(directoryPath)
            .Select(Path.GetFileName)
            .ToArray();

        var result = string.Join("\n", files);
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"│  📤 Result: {files.Length} files found");
        Console.ResetColor();
        return result;
    }
}

/// <summary>
/// Tool 2: Performs calculations. Demonstrates that the agent can choose
/// between multiple tools based on the user's intent.
/// </summary>
public class CalculatorPlugin
{
    [KernelFunction("calculate")]
    [Description("Evaluates a mathematical expression and returns the result. Supports: +, -, *, /, ^, sqrt, %, parentheses.")]
    public string Calculate(
        [Description("The mathematical expression to evaluate, e.g. '(42 * 3) + 17' or 'sqrt(144)'")] string expression)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"│  🔧 Tool Call: Calculator.calculate(\"{expression}\")");
        Console.ResetColor();

        try
        {
            // Simple expression evaluator using DataTable.Compute
            var sanitized = expression
                .Replace("sqrt", "")
                .Replace("^", "**");

            // Handle sqrt specially
            if (expression.Contains("sqrt", StringComparison.OrdinalIgnoreCase))
            {
                var match = System.Text.RegularExpressions.Regex.Match(expression, @"sqrt\((\d+\.?\d*)\)");
                if (match.Success && double.TryParse(match.Groups[1].Value, out var num))
                {
                    var sqrtResult = Math.Sqrt(num).ToString("F4");
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"│  📤 Result: {sqrtResult}");
                    Console.ResetColor();
                    return sqrtResult;
                }
            }

            // Use DataTable for basic arithmetic
            var table = new System.Data.DataTable();
            var result = table.Compute(expression, null)?.ToString() ?? "Error";

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"│  📤 Result: {result}");
            Console.ResetColor();
            return result;
        }
        catch (Exception ex)
        {
            var error = $"Error evaluating '{expression}': {ex.Message}";
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"│  📤 {error}");
            Console.ResetColor();
            return error;
        }
    }

    [KernelFunction("unit_convert")]
    [Description("Converts between common units. Supports: km/miles, kg/lbs, celsius/fahrenheit")]
    public string ConvertUnits(
        [Description("The numeric value to convert")] double value,
        [Description("Source unit (km, miles, kg, lbs, celsius, fahrenheit)")] string fromUnit,
        [Description("Target unit (km, miles, kg, lbs, celsius, fahrenheit)")] string toUnit)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"│  🔧 Tool Call: Calculator.unit_convert({value}, \"{fromUnit}\", \"{toUnit}\")");
        Console.ResetColor();

        var result = (fromUnit.ToLower(), toUnit.ToLower()) switch
        {
            ("km", "miles") => $"{value * 0.621371:F2} miles",
            ("miles", "km") => $"{value * 1.60934:F2} km",
            ("kg", "lbs") => $"{value * 2.20462:F2} lbs",
            ("lbs", "kg") => $"{value * 0.453592:F2} kg",
            ("celsius", "fahrenheit") => $"{(value * 9 / 5) + 32:F2} °F",
            ("fahrenheit", "celsius") => $"{(value - 32) * 5 / 9:F2} °C",
            _ => $"Unsupported conversion: {fromUnit} → {toUnit}"
        };

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"│  📤 Result: {result}");
        Console.ResetColor();
        return result;
    }
}
