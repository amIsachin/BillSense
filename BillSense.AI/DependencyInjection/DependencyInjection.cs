using BillSense.AI.Chat;
using BillSense.AI.Invoices;
using BillSense.Application.Chat;
using BillSense.Application.Invoices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace BillSense.AI.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddAI(this IServiceCollection services, IConfiguration configuration)
    {
        var key = configuration["Groq:ApiKey"] ?? throw new InvalidOperationException("Groq:ApiKey is not set in configuration.");

        services.AddKernel();

#pragma warning disable SKEXP0010 // custom endpoint is experimental
        services.AddOpenAIChatCompletion(modelId: "openai/gpt-oss-20b", endpoint: new Uri("https://api.groq.com/openai/v1"), apiKey: key);
#pragma warning restore SKEXP0010

#pragma warning disable SKEXP0010
        services.AddOpenAIChatCompletion(modelId: configuration["Groq:VisionModel"] ?? "qwen/qwen3.8-27b", endpoint: new Uri("https://api.groq.com/openai/v1"), apiKey: key, serviceId: "vision");
#pragma warning restore SKEXP0010

        services.AddScoped<IAssistantService, AssistantService>();
        services.AddScoped<IInvoiceExtractor, InvoiceExtractor>();

        return services;
    }
}
