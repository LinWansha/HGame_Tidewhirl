from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
for weight in [550,650,700]:
    f=TTFont("Fonts/fredoka.ttf")
    instantiateVariableFont(f, {"wdth":100,"wght":weight},inplace=True)
    f.save("Fonts/static%d.ttf" % weight)
