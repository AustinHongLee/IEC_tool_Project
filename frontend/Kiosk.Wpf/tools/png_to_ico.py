import sys
from pathlib import Path
from PIL import Image


# Usage: python png_to_ico.py <input_png> <output_ico>


def main():
    if len(sys.argv) < 3:
        print("Usage: python png_to_ico.py <input_png> <output_ico>")
        sys.exit(2)
    in_path = Path(sys.argv[1])
    out_path = Path(sys.argv[2])

    if not in_path.exists():
        print(f"Input not found: {in_path}")
        sys.exit(3)

    out_path.parent.mkdir(parents=True, exist_ok=True)

    # Recommended multi-size set for crisp Windows icons
    sizes = [
        (16, 16), (20, 20), (24, 24), (32, 32), (40, 40),
        (48, 48), (64, 64), (96, 96), (128, 128), (256, 256),
    ]

    img = Image.open(in_path).convert("RGBA")
    # Pillow generates sizes from source; higher-res source is better
    img.save(out_path, sizes=sizes)
    print(f"Wrote ICO: {out_path} with sizes: {sizes}")


if __name__ == "__main__":
    main()
