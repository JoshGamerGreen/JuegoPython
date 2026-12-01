from PIL import Image, ImageDraw, ImageFont
import os

BASE = os.path.expanduser("~/JuegoPython/imagenes")
os.makedirs(os.path.join(BASE, "niveles"), exist_ok=True)

def get_font(size):
    for path in ["/usr/share/fonts/TTF/DejaVuSans-Bold.ttf",
                 "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"]:
        if os.path.exists(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()

def crear(nombre, texto, color_fondo, color_texto=(255,255,255), size=(512,512)):
    img = Image.new("RGB", size, color_fondo)
    d = ImageDraw.Draw(img)
    f = get_font(48)
    # Dibuja líneas centradas
    lineas = texto.split("\n")
    alto_linea = 60
    total = len(lineas) * alto_linea
    y = (size[1] - total) // 2
    for linea in lineas:
        bbox = d.textbbox((0,0), linea, font=f)
        w = bbox[2] - bbox[0]
        d.text(((size[0]-w)//2, y), linea, fill=color_texto, font=f)
        y += alto_linea
    img.save(os.path.join(BASE, nombre))
    print(f"✅ {nombre}")

crear("logoPyQuest.png", "PyQuest", (137,180,250), (30,30,46), (600,600))
crear("fondo_del_menu.png", "PyQuest", (49,50,68), (137,180,250), (1200,800))
crear("fondo_juego.png", "", (30,30,46), size=(1200,800))
crear("personaje_trivia.png", "Py", (166,227,161), (30,30,46), (256,256))
crear("correcto.png", "OK", (166,227,161), (30,30,46), (256,256))
crear("incorrecto.png", "X", (243,139,168), (30,30,46), (256,256))

crear("niveles/basico.png", "BASICO", (249,226,175), (30,30,46), (300,300))
crear("niveles/intermedio.png", "INTERMEDIO", (180,190,254), (30,30,46), (300,300))
crear("niveles/avanzado.png", "AVANZADO", (250,179,135), (30,30,46), (300,300))
crear("niveles/maestro.png", "MAESTRO", (203,166,247), (30,30,46), (300,300))

print("\n🎉 Imágenes creadas en", BASE)
