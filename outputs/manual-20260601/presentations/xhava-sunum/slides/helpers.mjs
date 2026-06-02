import fs from "node:fs/promises";

export const C = {
  ink: "#102033",
  muted: "#64748b",
  cloud: "#f5f8fb",
  line: "#d7e0ea",
  blue: "#1b78c8",
  sky: "#72b7ef",
  orange: "#ff8a3d",
  green: "#00bea5",
  rain: "#00a8ff",
  dark: "#07111f",
  white: "#ffffff",
};

export function rect(slide, x, y, w, h, fill, line = "none", radius = 0) {
  const config = {
    geometry: "rect",
    position: { left: x, top: y, width: w, height: h },
  };
  if (fill !== "none") config.fill = fill;
  if (line !== "none") config.line = normalizeLine(line);
  const shape = slide.shapes.add(config);
  if (radius) shape.borderRadius = radius;
  return shape;
}

function normalizeLine(line) {
  if (typeof line !== "string") return line;
  const match = line.match(/^(\d+(?:\.\d+)?)px\s+(.+)$/);
  if (!match) return { width: 1, fill: line };
  return { width: Number(match[1]), fill: match[2] };
}

export function text(slide, value, x, y, w, h, opts = {}) {
  const shape = slide.shapes.add({
    geometry: "rect",
    position: { left: x, top: y, width: w, height: h },
  });
  shape.text.set(value);
  const range = shape.text.getRange(0, String(value).length);
  range.typeface = opts.font || "Segoe UI";
  range.fontSize = opts.size || 24;
  range.color = opts.color || C.ink;
  range.bold = !!opts.bold;
  range.italic = !!opts.italic;
  range.alignment = opts.align || "left";
  return shape;
}

export function kicker(slide, label, n, color = C.blue) {
  rect(slide, 58, 44, 7, 28, color, "none", 3);
  text(slide, label, 76, 42, 360, 32, {
    size: 16,
    color: C.muted,
    bold: true,
    anchor: 2,
  });
  text(slide, String(n).padStart(2, "0"), 1172, 42, 50, 28, {
    size: 15,
    color: C.muted,
    align: "right",
    anchor: 2,
  });
}

export function title(slide, value, y = 92, color = C.ink) {
  return text(slide, value, 58, y, 1040, 92, {
    size: 40,
    bold: true,
    color,
    font: "Segoe UI Semibold",
  });
}

export function note(slide, value, x, y, w, h, color = C.muted) {
  return text(slide, value, x, y, w, h, {
    size: 19,
    color,
    insets: { top: 0, right: 2, bottom: 0, left: 2 },
  });
}

export function pill(slide, value, x, y, w, color) {
  rect(slide, x, y, w, 34, color, "none", 16);
  text(slide, value, x + 14, y + 6, w - 28, 22, {
    size: 14,
    color: C.white,
    bold: true,
    align: "center",
    anchor: 2,
  });
}

export function metric(slide, value, label, x, y, w, color) {
  rect(slide, x, y, w, 112, C.white, `1px ${C.line}`, 12);
  text(slide, value, x + 22, y + 18, w - 44, 44, {
    size: 34,
    bold: true,
    color,
    font: "Segoe UI Semibold",
  });
  text(slide, label, x + 22, y + 66, w - 44, 28, { size: 16, color: C.muted });
}

export async function image(slide, path, x, y, w, h, alt = "") {
  const data = await fs.readFile(path);
  return slide.images.add({
    data,
    contentType: path.toLowerCase().endsWith(".png") ? "image/png" : "image/jpeg",
    position: { left: x, top: y, width: w, height: h },
    alt,
    fit: "cover",
  });
}

export function footer(slide) {
  text(slide, "XHavaDurumu | WinForms hava durumu uygulamasi", 58, 676, 500, 18, {
    size: 11,
    color: "#8a97a8",
  });
}
