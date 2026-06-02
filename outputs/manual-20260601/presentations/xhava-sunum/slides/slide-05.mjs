import { C, footer, kicker, pill, rect, text, title } from "./helpers.mjs";

export async function slide05(presentation) {
  const slide = presentation.slides.add();
  rect(slide, 0, 0, 1280, 720, "#ffffff", "none");
  kicker(slide, "ARAYÜZ ÖZELLİKLERİ", 5, C.rain);
  title(slide, "Görsel durum sistemi uygulamayı sadece veri ekranı olmaktan çıkarıyor.");

  rect(slide, 76, 210, 510, 342, "#f0f7ff", "1px #c9e5fb", 18);
  rect(slide, 110, 250, 442, 74, C.white, "none", 16);
  text(slide, "İstanbul, TR", 136, 265, 220, 25, { size: 24, bold: true, color: C.ink });
  text(slide, "24°C", 136, 306, 150, 58, { size: 54, bold: true, color: C.ink });
  text(slide, "Parçalı bulutlu", 328, 316, 178, 28, { size: 19, color: C.muted });
  ["Nem 65%", "Rüzgar 12 km/sa", "Hissedilen 20°C"].forEach((v, i) => pill(slide, v, 112 + i * 140, 390, 126, [C.blue, C.green, C.orange][i]));
  text(slide, "Ana ekran", 112, 468, 200, 28, { size: 22, bold: true, color: C.ink });
  text(slide, "Dinamik arka plan, tema seçimi ve günlük tahmin kartlarıyla hızlı okunur.", 112, 500, 382, 34, { size: 16, color: C.muted });

  const features = [
    ["Grafik modları", "Sıcaklık, yağış ve rüzgar için ayrı görünüm."],
    ["Harita penceresi", "Koordinat geldiyse şehir konumu açılır."],
    ["Tema desteği", "Açık/koyu tema tüm panellere uygulanır."],
    ["Durum uyumu", "Hava koşuluna göre ikon ve fotoğraf arka planı seçilir."],
  ];
  features.forEach(([head, body], i) => {
    const y = 218 + i * 84;
    rect(slide, 694, y, 420, 58, C.cloud, `1px ${C.line}`, 12);
    rect(slide, 714, y + 20, 14, 14, [C.orange, C.rain, C.green, C.blue][i], "none", 7);
    text(slide, head, 748, y + 10, 210, 23, { size: 20, bold: true, color: C.ink });
    text(slide, body, 748, y + 36, 320, 18, { size: 14, color: C.muted });
  });
  footer(slide);
  return slide;
}
