using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

internal sealed class SpeakingPractice : IDisposable
{
    private const string Model = "ggml-small-q5_1.bin";
    internal static readonly string InstallPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kanabi", "whisper-v1.8.3");
    internal static bool IsInstalled
    {
        get { return File.Exists(Path.Combine(InstallPath, Model)) &&
                     File.Exists(Path.Combine(InstallPath, "whisper-cli.exe")); }
    }

    private readonly string device = "kana" + Guid.NewGuid().ToString("N");
    private bool recording;

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder result, int size, IntPtr callback);

    private static void Send(string command)
    {
        if (mciSendString(command, null, 0, IntPtr.Zero) != 0)
            throw new IOException("마이크를 사용할 수 없어요. Windows 입력 장치와 마이크 접근 권한을 확인해 주세요.");
    }

    public void Start()
    {
        Send("open new type waveaudio alias " + device);
        recording = true;
        try
        {
            Send("set " + device + " time format milliseconds");
            Send("set " + device + " channels 1 samplespersec 16000 bitspersample 16 alignment 2 bytespersec 32000");
            Send("record " + device + " from 0 to 5000");
        }
        catch { Dispose(); throw; }
    }

    public Task<string> StopAndRecognizeAsync()
    {
        string path = Path.Combine(Path.GetTempPath(), device + ".wav");
        try
        {
            Send("stop " + device);
            Send("save " + device + " \"" + path + "\"");
        }
        catch { File.Delete(path); throw; }
        finally { Dispose(); }
        return Task.Run(() => {
            try { return Recognize(path, InstallPath); }
            finally { File.Delete(path); File.Delete(path + ".txt"); }
        });
    }

    internal static string Recognize(string path, string installed)
    {
        if (!HasSpeechLevel(path)) return "";
        var start = new ProcessStartInfo {
            FileName = Path.Combine(installed, "whisper-cli.exe"),
            Arguments = "-m \"" + Path.Combine(installed, Model) +
                "\" -f \"" + path + "\" -l ja -ng -nt -sns -t 4 -otxt -of \"" + path + "\"",
            WorkingDirectory = installed, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardError = true, RedirectStandardOutput = true
        };
        using (var process = Process.Start(start))
        {
            process.ErrorDataReceived += (s, e) => {};
            process.OutputDataReceived += (s, e) => {};
            process.BeginErrorReadLine();
            process.BeginOutputReadLine();
            if (!process.WaitForExit(30000))
            {
                process.Kill();
                process.WaitForExit();
                throw new IOException("음성 인식 시간이 초과됐어요.");
            }
            if (process.ExitCode != 0 || !File.Exists(path + ".txt"))
                throw new IOException("녹음을 읽을 수 없어요. 마이크를 확인하고 다시 말해 주세요.");
            return File.ReadAllText(path + ".txt").Trim();
        }
    }

    private static bool HasSpeechLevel(string path)
    {
        using (var input = new BinaryReader(File.OpenRead(path)))
        {
            if (input.BaseStream.Length < 3200) return false;
            input.BaseStream.Position = 12;
            while (input.BaseStream.Position + 8 <= input.BaseStream.Length)
            {
                string chunk = Encoding.ASCII.GetString(input.ReadBytes(4));
                long size = input.ReadUInt32();
                long end = Math.Min(input.BaseStream.Position + size, input.BaseStream.Length);
                if (chunk == "data")
                {
                    int audibleSamples = 0;
                    while (input.BaseStream.Position + 2 <= end)
                    {
                        if (Math.Abs((int)input.ReadInt16()) >= 180 && ++audibleSamples >= 48)
                            return true;
                    }
                    return false;
                }
                input.BaseStream.Position = end + (size & 1);
            }
        }
        return false;
    }

    public void Dispose()
    {
        if (!recording) return;
        mciSendString("close " + device, null, 0, IntPtr.Zero);
        recording = false;
    }
}
