"""Stack labelled renders into one comparison sheet.

    python work/native_cmp.py out.png "label:path" "label:path" ...

Each panel is scaled to a common width; the label strip is drawn with the PIL default font so
the sheet stays readable without shipping a TTF.
"""
import sys
from PIL import Image, ImageDraw

W = 900
BAR = 26


def main(argv):
    if len(argv) < 3:
        print(__doc__)
        return 1
    out = argv[0]
    panels = []
    for spec in argv[1:]:
        label, _, path = spec.rpartition(':')
        im = Image.open(path).convert('RGB')
        h = int(round(im.height * W / float(im.width)))
        panels.append((label, im.resize((W, h), Image.LANCZOS)))
    H = sum(BAR + im.height for _, im in panels)
    sheet = Image.new('RGB', (W, H), (12, 12, 14))
    draw = ImageDraw.Draw(sheet)
    y = 0
    for label, im in panels:
        draw.rectangle([0, y, W, y + BAR], fill=(28, 28, 32))
        draw.text((8, y + 7), label, fill=(235, 235, 235))
        y += BAR
        sheet.paste(im, (0, y))
        y += im.height
    sheet.save(out)
    print('%s  %dx%d  panels=%d' % (out, sheet.width, sheet.height, len(panels)))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
