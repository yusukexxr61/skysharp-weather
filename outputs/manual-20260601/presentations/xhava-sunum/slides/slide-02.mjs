import { C, footer, kicker, note, rect, text, title } from "./helpers.mjs";

export async function slide02(presentation) {
  const slide = presentation.slides.add();
  rect(slide, 0, 0, 1280, 720, C.cloud, "none");
  kicker(slide, "PROBLEM VE AMAÇ", 2, C.orange);
  title(slide, "Uygulama günlük hava kararını tek ekranda hızlandırıyor.");
  note(slide, "Kullanıcı bir şehir adı girer; uygulama konum, sıcaklık, nem, rüzgar, hissedilen sıcaklık ve tahmin özetlerini anlaşılır biçimde gösterir.", 62, 200, 560, 110);

  const items = [
    ["1", "Şehir yazılır", "Arama kutusu ve Enter desteği ile hızlı sorgu."],
    ["2", "Veri alınır", "OpenWeather geocoding, current weather ve forecast endpointleri çağrılır."],
    ["3", "Sonuç yorumlanır", "Duruma göre ikon, arka plan, tahmin kartı, grafik ve harita hazırlanır."],
  ];
  items.forEach((item, i) => {
    const y = 340 + i * 88;
    rect(slide, 68, y, 52, 52, i === 0 ? C.blue : i === 1 ? C.orange : C.green, "none", 26);
    text(slide, item[0], 68, y + 9, 52, 30, { size: 21, color: C.white, bold: true, align: "center", anchor: 2 });
    text(slide, item[1], 146, y - 2, 330, 28, { size: 22, color: C.ink, bold: true });
    text(slide, item[2], 146, y + 32, 560, 34, { size: 16, color: C.muted });
  });

  rect(slide, 790, 184, 350, 374, C.white, `1px ${C.line}`, 14);
  text(slide, "Kullanıcı faydası", 826, 220, 260, 30, { size: 24, bold: true, color: C.ink });
  ["Anlık durum hızlı okunur", "5 günlük planlama yapılır", "Grafikler karşılaştırma sağlar", "Tema ve görsel durum arka planı deneyimi güçlendirir"].forEach((line, i) => {
    rect(slide, 828, 286 + i * 56, 10, 10, [C.blue, C.orange, C.green, C.rain][i], "none", 5);
    text(slide, line, 858, 274 + i * 56, 230, 36, { size: 17, color: C.ink });
  });
  footer(slide);
  return slide;
}
