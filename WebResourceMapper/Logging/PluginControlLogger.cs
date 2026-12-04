using System;

namespace Ronin.XrmToolbox.WebResourceMapper.Logging
{
    public class PluginControlLogger : ILogger
    {
        private readonly Action<string, object[]> _info;
        private readonly Action<string, object[]> _warning;
        private readonly Action<string, object[]> _error;

        public PluginControlLogger(Action<string, object[]> info, Action<string, object[]> warning, Action<string, object[]> error)
        {
            _info = info;
            _warning = warning;
            _error = error;
        }

        public void Log(string message, params object[] args)
            => _info?.Invoke(message, args);

        public void LogWarning(string message, params object[] args)
            => _warning?.Invoke(message, args);

        public void LogError(string message, params object[] args)
            => _error?.Invoke(message, args);
    }
}
