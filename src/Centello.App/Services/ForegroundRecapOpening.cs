namespace Centello.App;

internal sealed class ForegroundRecapOpening
{
    private bool _handled;
    private bool _externalEntryPending;

    public bool IsResumed { get; private set; }
    public bool IsRequestingNotifications { get; set; }

    public void Resume(bool hasWaitingEntry)
    {
        IsResumed = true;
        if (_externalEntryPending || hasWaitingEntry)
            _handled = true;

        _externalEntryPending = false;
    }

    public void Pause() => IsResumed = false;

    public void Stop() => _handled = IsRequestingNotifications;

    public void ReceiveExternalEntry()
    {
        if (IsResumed)
            _handled = true;
        else
            _externalEntryPending = true;
    }

    public bool TryTake()
    {
        if (!IsResumed || _handled || IsRequestingNotifications)
            return false;

        _handled = true;
        return true;
    }
}
