from pathlib import Path
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

fonts = Path(__file__).resolve().parent / 'Fonts'
for weight in [550,650,700]:
    f=TTFont(fonts / "fredoka.ttf")
    instantiateVariableFont(f, {"wdth":100,"wght":weight},inplace=True)
    f.save(fonts / f"static{weight}.ttf")
