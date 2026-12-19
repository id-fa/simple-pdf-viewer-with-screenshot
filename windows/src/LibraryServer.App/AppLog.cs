using LibraryServer.Core.Config;

namespace LibraryServer.App;

/// <summary>
/// トレイアプリにはコンソールが無いので、起動・終了・ウィンドウ・WebView2 の要所だけを
/// データフォルダの app.log に追記する (1MB を超えたら作り直す)。
///
/// データフォルダ (DataDir) は「設定ファイルと同じフォルダ」。既定では %LocalAppData%\Comic-Viewer-F、
/// exe の隣に library.config.json を置いたポータブル運用ではその exe のフォルダになる (WebView2 のプロファイルも同じ場所)。
/// ポータブル運用なのに %LocalAppData% にログと WebView2 のフォルダが出来ていたのを直したもの。
/// </summary>
internal static class AppLog
{
    private static readonly object Lock = new();

    /// <summary>app.log と WebView2 のプロファイルを置くフォルダ</summary>
    public static string DataDir { get; private set; } =
        System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ConfigStore.AppFolderName);

    public static string Path => System.IO.Path.Combine(DataDir, "app.log");

    /// <summary>
    /// 設定ファイルの場所に合わせてデータフォルダを決める。最初のログを書く前に呼ぶ。
    /// %ProgramData% (サービス用の設定を読んでいる場合) は一般ユーザーが書けないので、そのときだけ %LocalAppData% のままにする
    /// </summary>
    public static void UseConfigLocation(string? explicitConfigPath)
    {
        try
        {
            var dir = ConfigStore.Resolve(explicitConfigPath).DataDirectory;
            var programData = System.IO.Path.GetDirectoryName(ConfigStore.ProgramDataPath());
            if (!string.Equals(dir, programData, StringComparison.OrdinalIgnoreCase)) DataDir = dir;
        }
        catch (Exception) { }
    }

    public static void Write(string message, Exception? ex = null)
    {
        try
        {
            lock (Lock)
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
                var fi = new FileInfo(Path);
                if (fi.Exists && fi.Length > 1024 * 1024) fi.Delete();
                File.AppendAllText(Path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}{(ex != null ? Environment.NewLine + ex : "")}{Environment.NewLine}");
            }
        }
        catch (Exception) { }
    }
}
