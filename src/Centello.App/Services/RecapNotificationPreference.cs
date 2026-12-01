using Centello.Application;

namespace Centello.App;

public sealed class RecapNotificationPreference(RecapNoticeAutomation notices, IRecapNoticeBoard board,
    INotificationPermission permission)
{
    public async Task SetEnabled(bool enabled)
    {
        if (enabled && !board.CanPost)
            await permission.Request();

        await notices.Choose(enabled ? RecapNoticeState.On : RecapNoticeState.Off);
    }
}
