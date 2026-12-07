# Kuker – защита от измами в съобщенията

**Kuker** е Android приложение, което проверява SMS, Viber и Gmail съобщения и предупреждава, когато някое прилича на измама (фалшиви куриери, „блокирана карта“, печалби, скъсени линкове и др.).

Името идва от кукерите, които гонят злите духове. Kuker гони измамниците.

Проект за НОИТ 2026/27, направление „Софтуерни приложения“.

## Как работи

1. **Rules engine** (на телефона): бързи правила за спешност, подозрителни линкове, искане на пари или данни.
2. **BgGPT** (на сървъра): български езиков модел през Ollama / LM Studio дава второ мнение за трудните случаи.
3. Резултат: 🟢 безопасно, 🟡 съмнително или 🔴 измама, с обяснение защо.

## Структура

| Проект | Какво е |
|---|---|
| `src/Kuker.Core` | Логиката: правила и оценка на риска (без UI) |
| `src/Kuker.App` | Android приложението (.NET MAUI, Android 16 / API 36) |
| `src/Kuker.Server` | ASP.NET Core сървър, който говори с BgGPT и пази история в SQLite |
| `tests/Kuker.Tests` | Тестове (xUnit) |

## Стартиране

Нужни са: [.NET 10 SDK](https://dotnet.microsoft.com/download) и Visual Studio 2026 (или VS Code) с MAUI за Android.

```bash
dotnet workload install maui-android   # само веднъж
dotnet test tests/Kuker.Tests          # пуска тестовете
dotnet run --project src/Kuker.Server  # пуска сървъра
```

Приложението се пуска от Visual Studio с избран Android емулатор или телефон.

## Технологии

C#, .NET 10, .NET MAUI, ASP.NET Core, SQLite, BgGPT (Ollama / LM Studio).

---

## English

**Kuker** is an Android app that checks SMS, Viber and Gmail messages and warns you when one looks like a scam. It combines an on-device rules engine with the Bulgarian LLM BgGPT running on a small ASP.NET Core server. Built in C# / .NET MAUI for the Bulgarian National Olympiad in IT (НОИТ) 2026/27.
