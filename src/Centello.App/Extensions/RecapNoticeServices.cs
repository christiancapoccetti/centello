using Centello.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Centello.App;

public static class RecapNoticeServices
{
    public static IServiceCollection AddRecapNotices(this IServiceCollection services)
    {
        services.AddSingleton<IRecapNoticeSettings, PreferencesRecapNoticeSettings>();
        services.AddSingleton<RecapNoticeAutomation>();
        services.AddSingleton<IForegroundRecapSettings, PreferencesForegroundRecapSettings>();
        services.AddSingleton<RecapNotificationPreference>();
#if ANDROID
        services.AddSingleton<IRecapNoticeBoard, AndroidRecapNoticeBoard>();
#else
        services.AddSingleton<IRecapNoticeBoard, NoOpRecapNoticeBoard>();
#endif
        return services;
    }
}
