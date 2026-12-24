"""Turns the views of cistern.py (work/visuals/frames/) into the pictures of docs/images/.

    python tools/visuals/compose.py [--frames DIR] [--out DIR]

The hints are those of the built plugin, the menu is read from its script. Every picture says that it is a render.
"""
import argparse
import json
import re
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[2]
WORK = ROOT / "work" / "visuals"
FACE = Path("C:/Windows/Fonts/bahnschrift.ttf")

WHITE, GREY, GLASS, INK = (238, 238, 232), (186, 190, 192), (170, 214, 240), (8, 10, 12)
TITLE = ("Thieves Guild", "Trophy Placeholders")
CREAM = (226, 214, 184)
NOTICE = "Rendered in Blender from the files of the game, not an in-game screenshot"

# Pictures that tell where each trophy is, by the columns their hints fill.
ANNOTATED = {
    "left-shelf": (["FalmerEye", "Flagon", "PuzzleCube"], ["DrinkingHorn", "Decanter", "GoldenShip", "Pitcher"]),
    "right-shelf": (["Candlestick", "ModelShip", "Goblet"], ["ShippingMap", "BeeStatue", "GoldenUrn"]),
    "bust-and-crown": (["Crown"], ["GrayFox"]),
}


def font(size, style="Light Condensed"):
    face = ImageFont.truetype(str(FACE), size)
    face.set_variation_by_name(style)
    return face


class Picture:
    """A view cropped to `size`, on which shades and text are laid."""

    def __init__(self, frame, size, centring=(0.5, 0.5)):
        with Image.open(frame) as view:
            self.image = ImageOps.fit(view.convert("RGB"), size, Image.Resampling.LANCZOS, centering=centring)
        self.size, self.grounded = size, False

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

    def sigil(self, middle, height, colour=CREAM):
        """The mark of the Guild, a ring in a diamond, drawn from its proportions on the banners of the Cistern."""
        scale, wide = 4, 0.58  # of the diamond, for a height of 1
        box = round(height * scale * 1.1)
        drawn = Image.new("L", (box, box))
        pen, half, stroke = ImageDraw.Draw(drawn), box / 2, max(3, round(height * scale * 0.036))
        up, across, ring = height * scale / 2, height * scale / 2 * wide, height * scale * 0.215
        corners = [(half, half - up), (half + across, half), (half, half + up), (half - across, half)]
        pen.line([*corners, *corners[:2]], fill=255, width=stroke, joint="curve")
        pen.ellipse([half - ring, half - ring, half + ring, half + ring], outline=255, width=stroke)
        mark = Image.new("L", self.size)
        small = drawn.resize((round(box / scale),) * 2, Image.Resampling.LANCZOS)
        mark.paste(small, (round(middle[0] - small.width / 2), round(middle[1] - small.height / 2)))
        self.image.paste(Image.new("RGB", self.size, INK), mask=mark.filter(ImageFilter.GaussianBlur(max(2, height / 16))))
        self.image.paste(Image.new("RGB", self.size, colour), mask=mark)

    def leader(self, points):
        """A line that ends in a dot, drawn large then reduced: PIL does not smooth its lines."""
        drawn = Image.new("L", [v * 3 for v in self.size])
        pen, large = ImageDraw.Draw(drawn), [(x * 3, y * 3) for x, y in points]
        pen.line(large, fill=255, width=6, joint="curve")
        x, y = large[-1]
        pen.ellipse([x - 19, y - 19, x + 19, y + 19], fill=255)
        mask = drawn.resize(self.size, Image.Resampling.LANCZOS)
        self.image.paste(Image.new("RGB", self.size, INK), mask=mask.filter(ImageFilter.GaussianBlur(3)))
        self.image.paste(Image.new("RGB", self.size, GLASS), mask=mask)

    def rule(self, x, y, width):
        """A thin line that fades at its right end."""
        fade = Image.linear_gradient("L").rotate(90).resize((round(width), 3))
        self.image.paste(Image.new("RGB", fade.size, GLASS), (round(x), round(y)), ImageOps.invert(fade) if fade.getpixel((0, 0)) < 128 else fade)

    def ground(self):
        """Darkens the lower edge, once, for the notice that every picture carries."""
        if not self.grounded:
            self.shade([(0, 0), (0.92, 0), (1, 170)], horizontal=False)
            self.grounded = True

    def caption(self, title, line):
        width, height = self.size
        self.ground()
        self.shade([(0, 0), (0.7, 0), (1, 225)], horizontal=False)
        self.sigil((112, height - 108), 124)
        self.text((172, height - 118), title, 60, style="SemiBold Condensed", spacing=0.02)
        self.text((172, height - 66), line, 34, GREY)
        return self

    def save(self, out, name):
        width, height = self.size
        self.ground()
        self.text((width - 20, height - 14), NOTICE, max(13, round(height / 62)), GREY, anchor="rs")
        self.image.save(out / f"{name}.jpg", quality=90, optimize=True, progressive=True)
        print(f"{name}.jpg {width}x{height}")


def titled(frame, size, scale, top, lines, sigil=0):
    """The name of the mod on the left, over a shade."""
    picture = Picture(frame, size)
    picture.shade([(0, 215), (0.3, 150), (0.56, 0), (1, 0)], horizontal=True)
    left, y = round(76 * scale), top
    if sigil:
        picture.sigil((left + sigil * 0.29, y - sigil * 0.78), sigil)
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


def wrap(text, face, width):
    lines = []
    for paragraph in text.split("\n"):
        line = ""
        for word in paragraph.split():
            if face.getlength(f"{line} {word}") > width:
                lines.append(line)
                line = word
            else:
                line = f"{line} {word}".strip()
        lines.append(line)
    return lines


def stack(wanted, heights, top, bottom, gap):
    """Places blocks as close as possible to the heights they want, in order and without overlap."""
    places, floor = [], top
    for y, height in zip(wanted, heights):
        places.append(max(y, floor))
        floor = places[-1] + height + gap
    ceiling = bottom
    for i in reversed(range(len(places))):
        places[i] = min(places[i], ceiling - heights[i])
        ceiling = places[i] - gap
    if places[0] < top:
        raise SystemExit("the hints do not fit beside the view")
    return places


def annotated(frame, size, columns, hints, shared, title, line):
    """The view between two columns: what the message of each cast says, tied to the cast."""
    picture = Picture(frame, size)
    picture.shade([(0, 225), (0.27, 205), (0.38, 0), (0.62, 0), (0.73, 205), (1, 225)], horizontal=True)
    picture.shade([(0, 0), (0.8, 0), (0.9, 225), (1, 225)], horizontal=False)
    picture.caption(title, line)
    places = json.loads(frame.with_suffix(".json").read_text(encoding="utf-8"))
    width, wide, body = size[0], 540, font(29)
    places = {name: [v * size[i % 2] for i, v in enumerate(box)] for name, box in places.items()}
    for names, right in zip(columns, (False, True)):
        blocks = []
        for name in names:
            title, source, *rest = hints[name].split("\n\n")
            # The sentence that every gift repeats is told once, under the picture.
            text = " ".join(rest).replace(shared, "").strip().replace("%.0f", "0")
            blocks.append((name, title, source, wrap(text, body, wide)))
        heights = [84 + 36 * len(b[3]) for b in blocks]
        tops = stack([(places[b[0]][1] + places[b[0]][3]) / 2 - 26 for b in blocks], heights, 40, 880, 26)
        left = width - 60 - wide if right else 60
        for (name, title, source, lines), y in zip(blocks, tops):
            x0, y0, x1, y1 = places[name]
            mark = (x1 - (x1 - x0) * 0.15 if right else x0 + (x1 - x0) * 0.15, (y0 + y1) / 2)
            end = (left - 24 if right else left + wide + 14, y + 26)
            bend = (end[0] + (mark[0] - end[0]) * 0.25, end[1])
            picture.leader([end, bend, mark])
            picture.text((left, y + 38), title, 42, style="SemiBold Condensed", spacing=0.01)
            picture.text((left, y + 72), source, 28, GLASS)
            for i, line in enumerate(lines):
                picture.text((left, y + 110 + 36 * i), line, 29, WHITE)
    return picture


def hint(frame, size, text):
    """The view behind the message of a cast, laid out like a message of the game."""
    picture = Picture(frame, size)
    face = font(36)
    lines = wrap(text, face, 800)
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


def menu(frame, size, script):
    """The page of the mod in the menu of SkyUI, drawn from its script, over the view."""
    source = script.read_text(encoding="utf-8")
    title = re.search(r'ModName = "(.+?)"', source)[1]
    options = re.findall(r'AddToggleOptionST\("(\w+)", "(.+?)", (\w+)\(\)\)', source)
    about = dict(re.findall(r'^State (\w+)\n.*?SetInfoText\("(.+?)"\)', source, re.MULTILINE | re.DOTALL))
    default = {state: value == "True" for state, value in re.findall(r"^State (\w+)\n.*?OnDefaultST\(\)\n\s*\w+\((True|False)\)", source, re.MULTILINE | re.DOTALL)}
    chosen = options[-1][0]

    picture = Picture(frame, size)
    left, top, right, bottom, split = 72, 190, 1150, 790, 420
    box = (left, top, right, bottom)
    behind = picture.image.crop(box).filter(ImageFilter.GaussianBlur(9))
    picture.image.paste(Image.blend(behind, Image.new("RGB", behind.size, INK), 0.84), box[:2])
    pen, line = ImageDraw.Draw(picture.image), (112, 114, 112)
    pen.rectangle(box, outline=line, width=2)
    pen.line([(split, top + 96), (split, bottom - 210)], fill=line, width=1)
    for y in (top + 96, bottom - 210):
        pen.line([(left + 34, y), (right - 34, y)], fill=line, width=1)
    picture.text((left + 40, top + 62), "MOD CONFIGURATION", 32, GREY, spacing=0.05)
    picture.text((split + 36, top + 62), title.upper(), 40, style="SemiBold Condensed", spacing=0.05)
    picture.text((left + 40, top + 172), title, 34, style="SemiBold Condensed")
    for i, (state, label, _) in enumerate(options):
        y = top + 176 + 84 * i
        if state == chosen:
            band = Image.new("L", picture.size)
            ImageDraw.Draw(band).rectangle([split + 20, y - 46, right - 34, y + 22], fill=46)
            picture.image.paste(Image.new("RGB", picture.size, GLASS), mask=band)
        pen = ImageDraw.Draw(picture.image)
        picture.text((split + 40, y), label, 38, WHITE if state == chosen else GREY)
        x = right - 96
        pen = ImageDraw.Draw(picture.image)
        pen.rectangle([x, y - 30, x + 34, y + 4], outline=CREAM, width=2)
        if default[state]:
            pen.line([(x + 7, y - 14), (x + 15, y - 5), (x + 28, y - 24)], fill=CREAM, width=4, joint="curve")
    y = bottom - 162
    for told in wrap(about[chosen].replace("\\n", "\n"), font(30), right - left - 90):
        picture.text((left + 44, y), told, 30, WHITE)
        y += 40
    return picture


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--frames", type=Path, default=WORK / "frames")
    ap.add_argument("--out", type=Path, default=ROOT / "docs" / "images")
    args = ap.parse_args()
    args.out.mkdir(parents=True, exist_ok=True)
    hints = {t["name"]: t["hint"].replace("\r\n", "\n") for t in json.loads((WORK / "cistern.json").read_text(encoding="utf-8"))["trophies"]}
    full = (1920, 1080)

    def frame(name):
        return args.frames / f"{name}.png"

    titled(frame("cover"), full, 0.98, 372, ["See what is missing. Know where to look.", "No SKSE needed, light plugin"], sigil=170).save(args.out, "nexus-cover")
    # Nexus writes the name of the mod over the lower left of its header.
    header = Picture(frame("wide"), (1300, 372))
    header.shade([(0, 150), (0.4, 0), (1, 0)], horizontal=True)
    header.save(args.out, "nexus-header")
    titled(frame("wide"), (1280, 400), 0.66, 98, ["See what is missing. Know where to look."]).save(args.out, "banner")
    Picture(frame("missing"), full).caption("Everything is still to be found", "15 glass casts wait where the trophies will go").save(args.out, "shelves-missing")
    Picture(frame("progress"), full).caption("The first trophies are in", "Each cast leaves when its trophy arrives").save(args.out, "shelves-progress")
    Picture(frame("full"), full).caption("The full collection", "Given to the Guild, and here to stay").save(args.out, "shelves-full")
    if sorted(n for columns in ANNOTATED.values() for column in columns for n in column) != sorted(hints):
        raise SystemExit("each trophy must have its hint on one annotated picture")
    shared = "Delvin Mallory and Vex always have work for you in the Ragged Flagon."
    for name, title, line in [
        ("left-shelf", "The left shelf", shared),
        ("right-shelf", "The right shelf", shared),
        ("bust-and-crown", "The bust and the crown", "One waits on the desk, the other on its stand"),
    ]:
        annotated(frame(name), full, ANNOTATED[name], hints, shared, title, line).save(args.out, name)
    menu(frame("progress"), full, ROOT / "src" / "Papyrus" / "TGTP_Menu.psc").caption("Your shelves, your rules", "Settings page for SkyUI, optional").save(args.out, "menu")
    message = hint(frame("close"), full, hints["BeeStatue"])
    message.ground()
    message.sigil((112, full[1] - 108), 124)
    message.save(args.out, "hint")


main()
