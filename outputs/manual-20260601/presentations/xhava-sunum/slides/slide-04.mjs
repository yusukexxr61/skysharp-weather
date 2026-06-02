import { C, footer, kicker, rect, text, title } from "./helpers.mjs";

export async function slide04(presentation) {
  const slide = presentation.slides.add();
  rect(slide, 0, 0, 1280, 720, C.cloud, "none");
  kicker(slide, "VERİ AKIŞI", 4, C.green);
  title(slide, "OpenWeather verisi kullanıcıya hazır metriklere dönüştürülüyor.");

  const steps = [
    ["Geocoding", "Şehir adı enlem-boylam bilgisine çevrilir."],
    ["Current", "Anlık sıcaklık, nem, rüzgar ve açıklama okunur."],
    ["Forecast", "5 günlük 3 saatlik tahmin listesi alınır."],
    ["Mapping", "İkon, arka plan, kartlar ve grafik noktaları hazırlanır."],
  ];

  steps.forEach(([head, body], i) => {
    const x = 86 + i * 284;
    rect(slide, x, 244, 220, 188, C.white, `1px ${C.line}`, 12);
    text(slide, head, x + 20, 272, 170, 30, { size: 23, bold: true, color: [C.blue, C.orange, C.rain, C.green][i] });
    text(slide, body, x + 20, 320, 174, 58, { size: 16, color: C.muted });
    if (i < 3) {
      rect(slide, x + 230, 329, 34, 4, "#b5c2d0", "none", 2);
      rect(slide, x + 256, 320, 14, 22, "#b5c2d0", "none", 2);
    }
  });

  rect(slide, 178, 500, 924, 78, "#eaf6ff", `1px #b9ddfa`, 14);
  text(slide, "10 dakikalık cache", 216, 518, 220, 30, { size: 24, bold: true, color: C.blue });
  text(slide, "Aynı şehir tekrar sorgulandığında veri servisine yeniden gitmeden son sonuçlar gösterilir; bu hem hız hem de API limitleri için avantaj sağlar.", 450, 516, 600, 38, { size: 17, color: C.ink });
  footer(slide);
  return slide;
}
