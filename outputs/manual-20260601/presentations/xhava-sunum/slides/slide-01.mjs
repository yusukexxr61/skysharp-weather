import { C, footer, image, metric, rect, text } from "./helpers.mjs";

export async function slide01(presentation) {
  const slide = presentation.slides.add();
  await image(slide, "C:/Users/HP/source/repos/XHavaDurumu/XHavaDurumu/Backgrounds/cloudy.jpg", 0, 0, 1280, 720, "Bulutlu hava arka planı");
  rect(slide, 0, 0, 1280, 720, "linear(90deg, rgba(7,17,31,0.94) 0%, rgba(7,17,31,0.72) 54%, rgba(7,17,31,0.30) 100%)", "none");
  text(slide, "XHavaDurumu", 62, 84, 740, 82, { size: 66, bold: true, color: C.white, font: "Segoe UI Semibold" });
  text(slide, "Şehir bazlı anlık hava durumu, 5 günlük tahmin, grafik ve harita görünümünü tek masaüstü uygulamasında toplar.", 66, 182, 650, 94, { size: 26, color: "#dce8f5" });
  metric(slide, "WinForms", "Masaüstü arayüz", 66, 340, 230, C.sky);
  metric(slide, "OpenWeather", "Canlı veri kaynağı", 322, 340, 250, C.orange);
  metric(slide, ".NET 4.7.2", "Release exe çıktısı", 598, 340, 250, C.green);
  text(slide, "Teslim: çalıştırılabilir uygulama + proje sunumu", 66, 598, 560, 28, { size: 18, color: "#c7d7e8", bold: true });
  footer(slide);
  return slide;
}
