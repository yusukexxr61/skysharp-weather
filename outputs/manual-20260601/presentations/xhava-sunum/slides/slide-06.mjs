import { C, footer, kicker, metric, rect, text, title } from "./helpers.mjs";

export async function slide06(presentation) {
  const slide = presentation.slides.add();
  rect(slide, 0, 0, 1280, 720, "#07111f", "none");
  kicker(slide, "TESLİM VE SUNUM", 6, C.orange);
  title(slide, "Proje Release olarak derlendi ve sunuma hazırlandı.", 92, C.white);
  text(slide, "Çalıştırılabilir dosya, yapılandırma dosyası ve görsel varlıklar aynı dağıtım klasöründe tutuldu.", 62, 194, 770, 58, { size: 24, color: "#c7d7e8" });

  metric(slide, "0 hata", "MSBuild Release derlemesi", 80, 320, 260, C.green);
  metric(slide, "0 uyarı", "Derleme çıktısı temiz", 374, 320, 260, C.blue);
  metric(slide, "dist", "Sunum ve uygulama klasörü", 668, 320, 260, C.orange);

  rect(slide, 80, 502, 894, 76, "rgba(255,255,255,0.08)", "1px rgba(255,255,255,0.22)", 14);
  text(slide, "Demo akışı", 116, 520, 150, 28, { size: 23, bold: true, color: C.white });
  text(slide, "1. Şehir sorgula  2. Tema değiştir  3. Grafik ekranını aç  4. Harita görünümünü göster", 292, 522, 620, 28, { size: 18, color: "#dce8f5" });
  text(slide, "Not: Uygulama .NET Framework 4.7.2 ve internet bağlantısı gerektirir.", 84, 612, 700, 24, { size: 15, color: "#98a8bb" });
  footer(slide);
  return slide;
}
