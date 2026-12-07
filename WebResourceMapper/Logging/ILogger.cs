namespace Ronin.XrmToolbox.WebResourceMapper.Logging
{
    public interface ILogger
    {
        void Log(string message, params object[] args);
        void LogWarning(string message, params object[] args);
        void LogError(string message, params object[] args);
    }
}
