using System;
using System.Globalization;
using System.IO;

namespace MSFS_AutoFPS
{
    public class SessionLogger : IDisposable
    {
        private StreamWriter _writer;
        private bool _disposed = false;
        public string FilePath { get; private set; }

        public SessionLogger()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MSFS_AutoFPS", "Sessions");
            Directory.CreateDirectory(dir);
            FilePath = Path.Combine(dir, $"session_{DateTime.Now:yyyy-MM-dd_HH-mm}.csv");
            _writer = new StreamWriter(FilePath, false);
            _writer.WriteLine("Timestamp,AGL_ft,FPS,TargetFPS,TLOD,OLOD,CloudQ,GPU_pct,VRAM_MB,Streaming,Screenshot");
            _writer.Flush();
        }

        public void LogTick(float agl, float fps, int targetFps, float tlod, float olod, int cloudQ, float gpuPct, float vramMB, bool streaming = false, bool screenshot = false)
        {
            if (_writer == null || _disposed) return;
            try
            {
                _writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                    "{0},{1:F0},{2:F1},{3},{4:F0},{5:F0},{6},{7},{8},{9},{10}",
                    DateTime.Now.ToString("HH:mm:ss"),
                    agl, fps, targetFps, tlod, olod, cloudQ,
                    gpuPct >= 0 ? gpuPct.ToString("F0", CultureInfo.InvariantCulture) : "",
                    vramMB >= 0 ? vramMB.ToString("F0", CultureInfo.InvariantCulture) : "",
                    streaming ? 1 : 0,
                    screenshot ? 1 : 0));
                _writer.Flush();
            }
            catch { }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _writer?.Close();
                _writer = null;
                _disposed = true;
            }
        }
    }
}
