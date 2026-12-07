using Sharo.Core;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ScamAnalyzer>();

var app = builder.Build();

app.MapGet("/", () => "Sharo server работи.");

// POST /api/check  { "text": "..." }  ->  оценка от rules engine-а
// TODO: добави BgGPT (Ollama / LM Studio) и SQLite история.
app.MapPost("/api/check", (CheckRequest req, ScamAnalyzer analyzer) =>
    Results.Ok(analyzer.Analyze(req.Text)));

app.Run();

public sealed record CheckRequest(string Text);
