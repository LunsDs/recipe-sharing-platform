using RecipeSharingPlatform.Exceptions;

namespace RecipeSharingPlatform.Middleware;

public class ExceptionHandlingMiddleware
{
    // Nastepny krok w kolecje middleware'ów - next()
    private readonly RequestDelegate _next;

    // Wbudowany logger do wypisywania błedów w konsoli serwera
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    // Przy starcie aplikacji są wstrzykiwane zależności związane z next i loggerem do konstruktora, po czym przepisujemy je na własne zmienne prywatne. 
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // Metoda pomocnicza która ustawia w odpowiedzi serwera (response) kod błedu HTTP oraz treść JSON-a 
    private static async Task WriteErrorResponseAsync(HttpContext context, int status, string message, Dictionary<string, string>? errors = null)
    {
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new
        {
            status = status,
            message = message,
            errors = errors

        });
    }

    // Metoda głowną uruchamiana przy każdym żądaniu HTTP (context posiada Request i Response)
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Przepuszczamy żądanie dalej (do kolejnych middleware'ów, kontrolerów i serwisów)
            await _next(context);
        }
        catch(ApiException ex)
        {
            // Łapiemy wyrzucane przewidziane przez nas błedy (zawierają status, wiadomosć i ewentualnie dodatkowe błedy) i zamieniamy je na odpowiedź serwera (odpowiedź na żądanie HTTP) zawierającą JSON-a, którą odsyłamy na frontend
            await WriteErrorResponseAsync(context, ex.Status, ex.Message, ex.Errors);
        }
        catch (Exception ex)
        {
            // Łapiemy również wyrzucane nieprzewidzanie błedy (zwykły Exception) które są faktycznymi awariami serwera

            // Wypisujemy w konsoli serwera dokładną ścieżke gdzie wystąpił błąd
            _logger.LogError(ex, "Nieoczekiwany błąd podczas obsługi żądania.");

            // Na frontend odsyłamy odpowiedź serwera (odpowiedź na żądanie HTTP) z statusem 500 i ogólnikową wiadomością bez szczegółów technicznych
            await WriteErrorResponseAsync(context, 500, "Nieoczekiwany błąd podczas obsługi żądania.");
        }
    }
}
