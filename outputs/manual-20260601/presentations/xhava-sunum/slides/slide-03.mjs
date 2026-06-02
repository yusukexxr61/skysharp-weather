import { C, footer, kicker, rect, text, title } from "./helpers.mjs";

export async function slide03(presentation) {
  const slide = presentation.slides.add();
  rect(slide, 0, 0, 1280, 720, "#ffffff", "none");
  kicker(slide, "TEKNİK MİMARİ", 3, C.blue);
  title(slide, "Katmanlı yapı, veri çağrısını arayüzden ayrıştırıyor.");

  const boxes = [
    [76, 242, "Form1", "Ana ekran, şehir sorgusu, tema ve durum kartları", C.blue],
    [364, 242, "WeatherService", "API anahtarı, HTTP çağrısı, cache ve model dönüşümü", C.orange],
    [652, 242, "ViewModel", "Sıcaklık, tahmin, koordinat ve grafik noktaları", C.green],
    [940, 242, "Form2 / Harita", "Grafik modları ve konum penceresi", C.rain],
  ];

  boxes.forEach(([x, y, head, body, color]) => {
    rect(slide, x, y, 224, 170, C.cloud, `1px ${C.line}`, 12);
    rect(slide, x, y, 224, 10, color, "none", 8);
    text(slide, head, x + 22, y + 30, 180, 34, { size: 25, bold: true, color: C.ink });
    text(slide, body, x + 22, y + 76, 176, 70, { size: 16, color: C.muted });
  });

  [300, 588, 876].forEach((x) => {
    rect(slide, x, 318, 42, 4, "#a8b7c8", "none", 2);
    rect(slide, x + 34, 309, 16, 22, "#a8b7c8", "none", 2);
  });

  rect(slide, 126, 488, 1010, 74, "#102033", "none", 14);
  text(slide, "Temel hedef: UI kodu kullanıcı etkileşimini yönetir; WeatherService veri alma ve iş kurallarını merkezileştirir.", 160, 510, 940, 28, { size: 19, color: C.white, bold: true, anchor: 2 });
  footer(slide);
  return slide;
}
