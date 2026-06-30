# net-private-nuget ⚠️ — Bölüm 2

NuGet.config private feed (company-private, auth gerekli; kimlik bilgisi commit EDİLMEDİ) + nuget.org.
packageSourceMapping: `Company.*` → private feed, `*` → nuget.org. App yalnızca public paket (Newtonsoft.Json) kullanır → yerel restore nuget.org'dan geçer.
Beklenen ⚠️ (Medium uyum): komuta auth gerektiren private kaynağı declare edilmiş NuGet.config'i tolere ediyor mu, yoksa fatal mı sayıyor? Manuel feed/credential config gerekebilir.
