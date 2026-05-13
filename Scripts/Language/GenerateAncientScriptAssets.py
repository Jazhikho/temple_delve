"""
Generates a deterministic starter syllabary for Temple Delve's ancient script.

The output is intentionally schematic rather than final calligraphy. The goal is
to keep the script family logic aligned to the mora table in Docs/LanguageSpec.md
so the asset set can expand coherently as the language grows.
"""

from __future__ import annotations

import csv
from pathlib import Path


REPO_ROOT = Path(__file__).resolve().parents[2]
OUTPUT_ROOT = REPO_ROOT / "Assets" / "AncientScript"
RUNES_DIR = OUTPUT_ROOT / "Runes"
CHARTS_DIR = OUTPUT_ROOT / "Charts"
MANIFEST_PATH = OUTPUT_ROOT / "SyllabaryManifest.csv"

CANVAS_SIZE = 256
MARGIN = 36
GRID_STEP = 28
STROKE_WIDTH = 18
DOT_RADIUS = 8

VOWELS = ["a", "e", "i", "o", "u", "ä", "ï", "ë"]
ONSET_ORDER = ["", "p", "b", "t", "d", "k", "s", "sh", "m", "n", "ng", "r", "l", "y", "w", "h"]
LEGAL_MORAE = {
    "": VOWELS,
    "p": VOWELS,
    "b": VOWELS,
    "t": VOWELS,
    "d": VOWELS,
    "k": VOWELS,
    "s": VOWELS,
    "sh": VOWELS,
    "m": VOWELS,
    "n": VOWELS,
    "ng": VOWELS,
    "r": VOWELS,
    "l": VOWELS,
    "y": ["a", "e", "o", "u", "ä", "ë"],
    "w": ["a", "e", "i", "o", "ä", "ë"],
    "h": VOWELS,
}
FINAL_CODAS = ["n", "ng", "g"]
VOICED_BASE = {
    "b": "p",
    "d": "t",
}

BASE_SEGMENTS = {
    "": [[(2, 1), (2, 6), (5, 6)], [(2, 1), (5, 1)]],
    "p": [[(1, 1), (5, 1), (5, 5), (1, 5)]],
    "t": [[(1, 1), (5, 1)], [(3, 1), (3, 6)], [(1, 6), (5, 6)]],
    "k": [[(1, 1), (1, 6), (5, 6), (5, 2)]],
    "s": [[(5, 1), (1, 1), (1, 3), (4, 3), (4, 6), (1, 6)]],
    "sh": [[(1, 1), (3, 1), (3, 6)], [(5, 1), (3, 1)], [(1, 3), (5, 3)]],
    "m": [[(1, 1), (1, 6)], [(3, 1), (3, 6)], [(5, 1), (5, 6)], [(1, 1), (5, 1)]],
    "n": [[(1, 1), (5, 1), (5, 6)], [(2, 3), (5, 3)]],
    "ng": [[(1, 1), (1, 6), (5, 6), (5, 1), (3, 1), (3, 4)]],
    "r": [[(1, 1), (5, 1)], [(1, 1), (1, 6)], [(1, 6), (5, 6)]],
    "l": [[(2, 1), (2, 6), (5, 6)], [(5, 6), (5, 4)], [(2, 3), (5, 3)]],
    "y": [[(1, 1), (3, 3), (5, 1)], [(3, 3), (3, 6)]],
    "w": [[(1, 2), (1, 6)], [(3, 1), (3, 6)], [(5, 2), (5, 6)], [(1, 6), (5, 6)]],
    "h": [[(1, 1), (1, 6)], [(5, 1), (5, 6)], [(1, 3), (5, 3)]],
    "final_n": [[(2, 2), (2, 6), (5, 6)]],
    "final_ng": [[(1, 2), (1, 6), (5, 6), (5, 2), (3, 2), (3, 4)]],
    "final_g": [[(2, 2), (2, 6), (5, 6)], [(5, 6), (5, 4)]],
}
VOWEL_MARKERS = {
    "a": [[(5, 6), (6, 6)]],
    "e": [[(5, 1), (6, 1)]],
    "i": [[(0, 1), (1, 1)]],
    "o": [[(0, 6), (1, 6)]],
    "u": [[(3, 5), (3, 6)]],
    "ä": [[(0, 6), (1, 6)], [(5, 6), (6, 6)]],
    "ï": [[(0, 1), (1, 1)], [(5, 1), (6, 1)]],
    "ë": [[(5, 3), (6, 3)]],
}
DOT_POSITIONS = {
    "b": [(1.2, 1.2)],
    "d": [(1.2, 1.2)],
    "g": [(5.8, 2.0)],
}
ASCII_SUBSTITUTIONS = {
    "ä": "ae",
    "ï": "iy",
    "ë": "eh",
}


def grid_to_pixel(x: float, y: float) -> tuple[float, float]:
    return (MARGIN + (x * GRID_STEP), MARGIN + (y * GRID_STEP))


def line_element(points: list[tuple[float, float]], scale: float, x_offset: float, y_offset: float) -> str:
    pixel_points: list[str] = []
    for x_coord, y_coord in points:
        pixel_x, pixel_y = grid_to_pixel(x_coord, y_coord)
        pixel_points.append(
            f"{(pixel_x * scale) + x_offset:.2f},{(pixel_y * scale) + y_offset:.2f}"
        )
    return (
        f'<polyline points="{" ".join(pixel_points)}" '
        f'stroke="#181513" stroke-width="{STROKE_WIDTH * scale:.2f}" '
        'stroke-linecap="round" stroke-linejoin="round" fill="none" />'
    )


def dot_element(points: list[tuple[float, float]], scale: float, x_offset: float, y_offset: float) -> list[str]:
    elements: list[str] = []
    for x_coord, y_coord in points:
        pixel_x, pixel_y = grid_to_pixel(x_coord, y_coord)
        elements.append(
            f'<circle cx="{(pixel_x * scale) + x_offset:.2f}" cy="{(pixel_y * scale) + y_offset:.2f}" '
            f'r="{DOT_RADIUS * scale:.2f}" fill="#181513" />'
        )
    return elements


def slugify_mora(mora: str) -> str:
    slug = mora
    for source, target in ASCII_SUBSTITUTIONS.items():
        slug = slug.replace(source, target)
    return slug


def build_mora_geometry(mora: str) -> tuple[list[list[tuple[float, float]]], list[tuple[float, float]], str, str]:
    if mora in FINAL_CODAS:
        base_key = f"final_{mora}"
        return (BASE_SEGMENTS[base_key], DOT_POSITIONS.get(mora, []), "final", "")

    onset = ""
    vowel = ""
    for candidate in sorted(LEGAL_MORAE.keys(), key=len, reverse=True):
        if candidate and mora.startswith(candidate):
            onset = candidate
            vowel = mora[len(candidate):]
            break

    if mora in VOWELS:
        onset = ""
        vowel = mora

    if vowel == "":
        raise ValueError(f"Could not parse mora '{mora}'.")

    voiced_key = onset if onset in DOT_POSITIONS else ""
    base_key = VOICED_BASE.get(onset, onset)
    segments = list(BASE_SEGMENTS[base_key])
    segments.extend(VOWEL_MARKERS[vowel])
    return (segments, DOT_POSITIONS.get(voiced_key, []), onset, vowel)


def glyph_elements(mora: str, scale: float = 1.0, x_offset: float = 0.0, y_offset: float = 0.0) -> list[str]:
    segments, dots, _, _ = build_mora_geometry(mora)
    elements: list[str] = []
    for segment in segments:
        elements.append(line_element(segment, scale, x_offset, y_offset))
    elements.extend(dot_element(dots, scale, x_offset, y_offset))
    return elements


def write_glyph_svg(mora: str) -> None:
    slug = slugify_mora(mora)
    file_path = RUNES_DIR / f"mora_{slug}.svg"
    elements = glyph_elements(mora)
    file_path.write_text(
        "\n".join(
            [
                f'<svg xmlns="http://www.w3.org/2000/svg" width="{CANVAS_SIZE}" height="{CANVAS_SIZE}" viewBox="0 0 {CANVAS_SIZE} {CANVAS_SIZE}">',
                '  <rect width="100%" height="100%" fill="none" />',
                *[f"  {element}" for element in elements],
                "</svg>",
            ]
        ),
        encoding="utf-8",
    )


def write_manifest(morae: list[str]) -> None:
    with MANIFEST_PATH.open("w", encoding="utf-8", newline="") as csv_file:
        writer = csv.writer(csv_file)
        writer.writerow(["mora", "filename", "onset", "vowel_or_coda", "family"])
        for mora in morae:
            segments, dots, onset, vowel = build_mora_geometry(mora)
            family = "voiced" if dots else "base"
            if mora in FINAL_CODAS:
                onset = "final"
                vowel = mora
                family = "coda"
            writer.writerow([mora, f"Runes/mora_{slugify_mora(mora)}.svg", onset or "vowel", vowel, family])


def chart_label(text: str, x_coord: float, y_coord: float, font_size: int, anchor: str = "middle") -> str:
    return (
        f'<text x="{x_coord:.2f}" y="{y_coord:.2f}" font-family="Noto Sans, Segoe UI, sans-serif" '
        f'font-size="{font_size}" fill="#3b3127" text-anchor="{anchor}">{text}</text>'
    )


def write_chart(morae: list[str]) -> None:
    cell_width = 112
    cell_height = 112
    header_width = 116
    rows = len(ONSET_ORDER) + 2
    columns = len(VOWELS) + 1
    chart_width = header_width + (len(VOWELS) * cell_width) + 48
    chart_height = 72 + (rows * cell_height) + 48
    elements: list[str] = [
        f'<svg xmlns="http://www.w3.org/2000/svg" width="{chart_width}" height="{chart_height}" viewBox="0 0 {chart_width} {chart_height}">',
        '  <rect width="100%" height="100%" fill="#e6dfd2" />',
        '  <rect x="20" y="20" width="100%" height="100%" fill="none" />',
        f'  {chart_label("Temple Delve Starter Syllabary", chart_width / 2, 42, 26)}',
    ]

    for column_index, vowel in enumerate(VOWELS):
        cell_x = header_width + (column_index * cell_width)
        elements.append(chart_label(vowel, cell_x + (cell_width / 2), 78, 18))

    for row_index, onset in enumerate(ONSET_ORDER):
        cell_y = 96 + (row_index * cell_height)
        row_label = "V" if onset == "" else onset
        elements.append(chart_label(row_label, 72, cell_y + 58, 18))
        for column_index, vowel in enumerate(VOWELS):
            mora = f"{onset}{vowel}"
            cell_x = header_width + (column_index * cell_width)
            legal_vowels = LEGAL_MORAE.get(onset)
            is_legal = legal_vowels is not None and vowel in legal_vowels
            fill_color = "#f4efe6" if is_legal else "#ddd6ca"
            border_color = "#c3b7a7" if is_legal else "#cabfb1"
            elements.append(
                f'  <rect x="{cell_x + 6}" y="{cell_y + 6}" width="{cell_width - 12}" height="{cell_height - 12}" '
                f'rx="10" fill="{fill_color}" stroke="{border_color}" stroke-width="2" />'
            )
            if is_legal:
                rune_offset_x = cell_x + 18
                rune_offset_y = cell_y + 10
                elements.extend([f"  {element}" for element in glyph_elements(mora, scale=0.38, x_offset=rune_offset_x, y_offset=rune_offset_y)])
                elements.append(chart_label(mora, cell_x + (cell_width / 2), cell_y + 96, 14))
            else:
                elements.append(chart_label("—", cell_x + (cell_width / 2), cell_y + 62, 24))

    final_row_y = 96 + (len(ONSET_ORDER) * cell_height)
    elements.append(chart_label("Final", 72, final_row_y + 58, 18))
    for column_index, coda in enumerate(FINAL_CODAS):
        cell_x = header_width + (column_index * cell_width)
        elements.append(
            f'  <rect x="{cell_x + 6}" y="{final_row_y + 6}" width="{cell_width - 12}" height="{cell_height - 12}" '
            'rx="10" fill="#f4efe6" stroke="#c3b7a7" stroke-width="2" />'
        )
        elements.extend([f"  {element}" for element in glyph_elements(coda, scale=0.38, x_offset=cell_x + 18, y_offset=final_row_y + 10)])
        elements.append(chart_label(coda, cell_x + (cell_width / 2), final_row_y + 96, 14))

    elements.append("</svg>")
    (CHARTS_DIR / "TempleDelveStarterSyllabary.svg").write_text("\n".join(elements), encoding="utf-8")


def clear_existing_svgs() -> None:
    for svg_path in RUNES_DIR.glob("*.svg"):
        svg_path.unlink()


def main() -> None:
    RUNES_DIR.mkdir(parents=True, exist_ok=True)
    CHARTS_DIR.mkdir(parents=True, exist_ok=True)
    clear_existing_svgs()

    morae: list[str] = []
    for onset in ONSET_ORDER:
        legal_vowels = LEGAL_MORAE[onset]
        for vowel in legal_vowels:
            mora = vowel if onset == "" else f"{onset}{vowel}"
            morae.append(mora)
            write_glyph_svg(mora)

    for coda in FINAL_CODAS:
        morae.append(coda)
        write_glyph_svg(coda)

    write_manifest(morae)
    write_chart(morae)
    print(f"Generated {len(morae)} rune assets in {RUNES_DIR}")


if __name__ == "__main__":
    main()
