"""Turns the views of cistern.py (work/visuals/frames/) into the pictures of docs/images/.

    python tools/visuals/compose.py [--frames DIR] [--out DIR]

The text of the hint is the one of the built plugin. Every picture says that it is a render.
"""
import argparse
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "work" / "visuals"
FACE = Path("C:/Windows/Fonts/bahnschrift.ttf")

WHITE, GREY, GLASS, INK = (238, 238, 232), (186, 190, 192), (170, 214, 240), (8, 10, 12)
TITLE = ("Thieves Guild", "Trophy Placeholders")
NOTICE = "Rendered in Blender from the files of the game, not an in-game screenshot"


def font(size, style="Light Condensed"):
    face = ImageFont.truetype(str(FACE), size)
    face.set_variation_by_name(style)
    return face


class Picture:
    """A view cropped to `size`, on which shades and text are laid."""

    def __init__(self, frame, size, centring=(0.5, 0.5)):
        with Image.open(frame) as view:
            self.image = ImageOps.fit(view.convert("RGB"), size, Image.Resampling.LANCZOS, centering=centring)
        self.size = size

    def shade(self, stops, horizontal):
        """Darkens along one axis: (position 0..1, strength 0..255) stops."""
        length = self.size[0] if horizontal else self.size[1]
        line = []
        for i in range(length):
            at = i / (length - 1)
            (p0, v0), (p1, v1) = next((a, b) for a, b in zip(stops, stops[1:]) if at <= b[0])
            line.append(round(v0 + (v1 - v0) * (at - p0) / ((p1 - p0) or 1)))
        mask = Image.new("L", (length, 1) if horizontal else (1, length))
        mask.putdata(line)
        self.image.paste(Image.new("RGB", self.size, INK), mask=mask.resize(self.size))

    def text(self, at, words, size, colour=WHITE, style="Light Condensed", anchor="ls", spacing=0.0):
        """One line over a soft halo, letters `spacing` ems apart. Returns its width."""
        face, x, y = font(size, style), *at
        widths = [face.getlength(c) + size * spacing for c in words]
        total = sum(widths) - size * spacing
        left = x - total / 2 if anchor[0] == "m" else x - total if anchor[0] == "r" else x
        halo = Image.new("L", self.size)
        pen = ImageDraw.Draw(halo)
        places = [left + sum(widths[:i]) for i in range(len(words))]
        for place, letter in zip(places, words):
            pen.text((place, y), letter, 200, face, anchor="l" + anchor[1])
        self.image.paste(Image.new("RGB", self.size, INK), mask=halo.filter(ImageFilter.GaussianBlur(max(2, size / 9))))
        pen = ImageDraw.Draw(self.image)
        for place, letter in zip(places, words):
            pen.text((place, y), letter, colour, face, anchor="l" + anchor[1])
        return total

    def rule(self, x, y, width):
        """A thin line that fades at its right end."""
        fade = Image.linear_gradient("L").rotate(90).resize((round(width), 3))
        self.image.paste(Image.new("RGB", fade.size, GLASS), (round(x), round(y)), ImageOps.invert(fade) if fade.getpixel((0, 0)) < 128 else fade)

    def caption(self, title, line):
        width, height = self.size
        self.shade([(0, 0), (0.7, 0), (1, 225)], horizontal=False)
        self.text((72, height - 118), title, 60, style="SemiBold Condensed", spacing=0.02)
        self.text((72, height - 66), line, 34, GREY)
        return self

    def save(self, out, name):
        width, height = self.size
        self.shade([(0, 0), (0.92, 0), (1, 170)], horizontal=False)
        self.text((width - 20, height - 14), NOTICE, max(13, round(height / 62)), GREY, anchor="rs")
        self.image.save(out / f"{name}.jpg", quality=90, optimize=True, progressive=True)
        print(f"{name}.jpg {width}x{height}")


def titled(frame, size, scale, top, lines):
    """The name of the mod on the left, over a shade."""
    picture = Picture(frame, size)
    picture.shade([(0, 215), (0.3, 150), (0.56, 0), (1, 0)], horizontal=True)
    left, y = round(76 * scale), top
    picture.text((left, y), "SKYRIM SPECIAL EDITION", round(27 * scale), GREY, spacing=0.22)
    for word in TITLE:
        y += round(104 * scale)
        width = picture.text((left, y), word, round(100 * scale), style="SemiBold Condensed", spacing=0.01)
    y += round(34 * scale)
    picture.rule(left, y, width)
    for line in lines:
        y += round(54 * scale)
        picture.text((left, y), line, round(38 * scale), WHITE if line == lines[0] else GREY)
    return picture


def hint(frame, size, text):
    """The view behind the message of a cast, laid out like a message of the game."""
    picture = Picture(frame, size)
    lines, face = [], font(36)
    for paragraph in text.split("\n"):
        line = ""
        for word in paragraph.split():
            if face.getlength(f"{line} {word}") > 800:
                lines.append(line)
                line = word
            else:
                line = f"{line} {word}".strip()
        lines.append(line)
    height, middle = 46 * len(lines) + 190, size[0] * 0.34  # the cast is on the right
    box = (round(middle - 500), round((size[1] - height) / 2), round(middle + 500), round((size[1] + height) / 2))
    dark = Image.blend(picture.image.crop(box).filter(ImageFilter.GaussianBlur(6)), Image.new("RGB", (box[2] - box[0], box[3] - box[1]), INK), 0.82)
    picture.image.paste(dark, box[:2])
    pen = ImageDraw.Draw(picture.image)
    pen.rectangle(box, outline=(150, 152, 150), width=2)
    pen.rectangle([box[0] + 7, box[1] + 7, box[2] - 7, box[3] - 7], outline=(80, 82, 82), width=1)
    y = box[1] + 74
    for i, line in enumerate(lines):
        pen.text((middle, y), line, WHITE, font(44, "SemiBold Condensed") if i == 0 else face, anchor="ms")
        y += 46
    pen.text((middle, box[3] - 42), "OK", WHITE, font(38, "SemiBold Condensed"), anchor="ms")
    return picture


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--frames", type=Path, default=WORK / "frames")
    ap.add_argument("--out", type=Path, default=ROOT / "docs" / "images")
    args = ap.parse_args()
    args.out.mkdir(parents=True, exist_ok=True)
    hints = {t["name"]: t["hint"] for t in json.loads((WORK / "cistern.json").read_text(encoding="utf-8"))["trophies"]}
    full = (1920, 1080)

    def frame(name):
        return args.frames / f"{name}.png"

    titled(frame("cover"), full, 0.98, 372, ["See what is missing. Know where to look.", "No SKSE, light plugin"]).save(args.out, "nexus-cover")
    # Nexus writes the name of the mod over the lower left of its header.
    header = Picture(frame("wide"), (1300, 372))
    header.shade([(0, 150), (0.4, 0), (1, 0)], horizontal=True)
    header.save(args.out, "nexus-header")
    titled(frame("wide"), (1280, 400), 0.66, 98, ["See what is missing. Know where to look."]).save(args.out, "banner")
    Picture(frame("missing"), full).caption("Everything is still to be found", "15 glass casts wait where the trophies will go").save(args.out, "shelves-missing")
    Picture(frame("progress"), full).caption("The first trophies are in", "Each cast leaves when its trophy arrives").save(args.out, "shelves-progress")
    Picture(frame("full"), full).caption("The full collection", "Given to the Guild, and here to stay").save(args.out, "shelves-full")
    hint(frame("close"), full, hints["BeeStatue"]).save(args.out, "hint")


main()
