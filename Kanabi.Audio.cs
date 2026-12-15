using System;
using System.IO;
using System.IO.Compression;
using System.Media;
using System.Text;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

partial class Kanabi
{
    private ZipArchive audio;
    private SoundPlayer player;
    private MemoryStream playingClip;
    private SpeakingPractice recorder;
    private DispatcherTimer recordTimer;
    private TextBlock audioStatus;

    private Stream OpenClip(int index, bool word)
    {
        if (audio == null)
            audio = new ZipArchive(typeof(Kanabi).Assembly.GetManifestResourceStream("Kanabi.JapaneseAudio.zip"));
        string name = (word ? "word-" : "kana-") + (word ? index : index % 46).ToString("D2") + ".wav";
        var entry = audio.GetEntry(name);
        if (entry == null) throw new IOException("음원 누락 " + name);
        return entry.Open();
    }

    private void StopAudio()
    {
        if (player != null) { player.Stop(); player.Dispose(); player = null; }
        if (playingClip != null) { playingClip.Dispose(); playingClip = null; }
    }

    private void Speak(int index, bool word)
    {
        if (recorder != null) return;
        StopAudio();
        try
        {
            playingClip = new MemoryStream();
            using (var clip = OpenClip(index, word)) clip.CopyTo(playingClip);
            playingClip.Position = 0;
            player = new SoundPlayer(playingClip);
            player.Load();
            player.Play();
        }
        catch (Exception)
        {
            StopAudio();
            if (audioStatus != null) audioStatus.Text = "음성을 재생할 수 없어요. Windows 출력 장치를 확인해 주세요.";
        }
    }

    private void AddVoiceControls(int index)
    {
        var row = Row();
        Btn(row, "▷ 글자 듣기", () => Speak(index, false));
        Btn(row, "▷ 단어 듣기", () => Speak(index, true));
        var status = T("", 14, "72668F");
        status.TextWrapping = TextWrapping.Wrap;
        status.MaxWidth = 670;
        Button microphone = null;
        microphone = Btn(row, "● 말해 보기", () => SwitchRecording(index, microphone, status));
        audioStatus = status;
        panel.Children.Add(status);
    }

    private void AddListeningPrompt(int index)
    {
        var row = Row();
        Btn(row, "▷ 소리 듣기", () => Speak(index, false), true);
        var hint = T("", 18);
        Btn(row, "한글 힌트", () => hint.Text = Sound(index), false, 110);
        row.Children.Add(hint);
        audioStatus = T("", 14);
        panel.Children.Add(audioStatus);
    }

    private void StopRecording()
    {
        if (recordTimer != null) { recordTimer.Stop(); recordTimer = null; }
        if (recorder != null) { recorder.Dispose(); recorder = null; }
    }

    private static string NormalizeJapanese(string value)
    {
        var result = new StringBuilder();
        foreach (char c in value.Normalize(NormalizationForm.FormKC))
        {
            if (char.IsWhiteSpace(c) || char.IsPunctuation(c)) continue;
            result.Append(c >= 'ァ' && c <= 'ヶ' ? (char)(c - 0x60) : c);
        }
        return result.ToString();
    }

    private static readonly string[] KanjiWords = (
        "雨 犬 海 駅 鬼 傘 木 雲 煙 声 桜 塩 寿司 蝉 空 蛸 地図 月 手 鳥 夏 肉 布 猫 海苔 花 火 船 部屋 星 窓 水 虫 目 桃 山 雪 夜 ラクダ 栗鼠 留守 零 蝋燭 鰐 水を飲む 本").Split();

    private bool MatchesWord(int index, string transcript)
    {
        string value = NormalizeJapanese(transcript);
        if (value.EndsWith("です")) value = value.Substring(0, value.Length - 2);
        if (value == NormalizeJapanese(examples[index].Split('/')[0])) return true;
        if (index < KanjiWords.Length && value == NormalizeJapanese(KanjiWords[index])) return true;
        return index == 90 && value == "おたく";
    }

    private void OfferSpeakingSetup(TextBlock status)
    {
        string setup = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "setup-speaking.cmd");
        try
        {
            if (File.Exists(setup))
            {
                Process.Start(new ProcessStartInfo(setup) { UseShellExecute = true });
                status.Text = "설치 창에서 완료 메시지가 나오면 다시 눌러 주세요.";
            }
            else
            {
                Process.Start("https://github.com/cookieCornSoup/japanese-study-game#speaking");
                status.Text = "첫 사용에 음성 인식 설치가 필요해요. 브라우저에서 설치 안내를 열었어요.";
            }
        }
        catch { status.Text = "GitHub 저장소 README에서 말하기 설치 방법을 확인해 주세요."; }
    }

    private void SwitchRecording(int index, Button button, TextBlock status)
    {
        if (recorder != null) { FinishRecording(index, button, status); return; }
        if (!SpeakingPractice.IsInstalled) { OfferSpeakingSetup(status); return; }
        StopAudio();
        recorder = new SpeakingPractice();
        try
        {
            recorder.Start();
            status.Text = "녹음 중이에요. 단어를 말한 뒤 ‘녹음 완료’를 눌러 주세요.";
            button.Content = "■ 녹음 완료";
            recordTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            recordTimer.Tick += (s, e) => FinishRecording(index, button, status);
            recordTimer.Start();
        }
        catch (Exception error) { StopRecording(); status.Text = error.Message; }
    }

    private async void FinishRecording(int index, Button button, TextBlock status)
    {
        if (recorder == null) return;
        var active = recorder;
        recorder = null;
        recordTimer.Stop();
        recordTimer = null;
        button.IsEnabled = false;
        status.Text = "일본어를 인식하고 있어요…";
        try
        {
            string transcript = await active.StopAndRecognizeAsync();
            if (audioStatus != status) return;
            status.Text = String.IsNullOrWhiteSpace(transcript)
                ? "말소리를 인식하지 못했어요. 마이크 가까이에서 다시 말해 보세요."
                : (MatchesWord(index, transcript) ? "✓ 단어가 일치해요  ·  " : "다르게 들렸어요  ·  ") + transcript;
        }
        catch (Exception error) { if (audioStatus == status) status.Text = error.Message; }
        finally
        {
            active.Dispose();
            button.Content = "● 말해 보기";
            button.IsEnabled = true;
        }
    }
}
