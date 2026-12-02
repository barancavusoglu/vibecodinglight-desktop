using System.IO;
using System.Security.Cryptography;
using AiLight.Core;

namespace AiLight.App;

public static class ConnectionHealth {
    public static readonly string[] Families = HarnessCatalog.Families;
    public static ConnectionCheck Check(string family, bool enabled) {
        string path = family == "opencode" ? OpenCodeIntegration.PluginPath : Integrations.ConfigPath(family);
        try {
            if (!File.Exists(path)) return new(family, enabled, false, "", enabled ? UiText.Get("Onarım gerekiyor · kayıt dosyası eksik") : UiText.Get("Etkin değil"));
            if (new FileInfo(path).Length > 2_000_000) return new(family, enabled, false, "", UiText.Get("Kontrol edilemedi · dosya boyutu sınırı aşıldı"));
            string content = File.ReadAllText(path);
            string fingerprint = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(content)));
            bool healthy = family == "opencode" ? OpenCodeIntegration.Matches(content)
                : Integrations.Matches(content, family);
            string detail = healthy ? UiText.Get("Kayıtlar sağlıklı") : enabled ? UiText.Get("Onarım gerekiyor · eksik, yinelenen, kapalı veya değişmiş kayıt") : UiText.Get("Etkin değil");
            if (!healthy && enabled && family != "opencode" && !HarnessCatalog.IsPreview(family))
                detail = UiText.Get("Onarım gerekiyor · ") + string.Join(", ", HookConfig.Issues(content, HookConfig.WindowsCommand(Storage.Exe, family), family));
            return new(family, enabled, healthy, fingerprint, detail);
        } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
            return new(family, enabled, false, "", UiText.Get("Kontrol edilemedi · ayar dosyası okunamıyor"));
        }
    }
}
