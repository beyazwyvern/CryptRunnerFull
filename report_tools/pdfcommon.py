import os
from reportlab.lib.pagesizes import A4
from reportlab.lib import colors
from reportlab.lib.units import cm
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.enums import TA_JUSTIFY, TA_CENTER, TA_LEFT
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (BaseDocTemplate, PageTemplate, Frame, Paragraph, Spacer, Table, TableStyle,
                                PageBreak, Image, KeepTogether, Preformatted, CondPageBreak)
from reportlab.platypus.tableofcontents import TableOfContents

HERE = os.path.dirname(os.path.abspath(__file__))
FD = os.path.join(HERE, 'fonts')
for n, f in [('DV','DejaVuSans.ttf'),('DV-B','DejaVuSans-Bold.ttf'),('DV-I','DejaVuSans-Oblique.ttf'),
             ('DV-BI','DejaVuSans-BoldOblique.ttf'),('DVM','DejaVuSansMono.ttf')]:
    pdfmetrics.registerFont(TTFont(n, os.path.join(FD, f)))
pdfmetrics.registerFontFamily('DV', normal='DV', bold='DV-B', italic='DV-I', boldItalic='DV-BI')

NAVY = colors.HexColor('#1f3a5f'); BLUE = colors.HexColor('#2b4c7e'); LIGHT = colors.HexColor('#eef3fb')
GREY = colors.HexColor('#555555'); RED = colors.HexColor('#b00020'); LINE = colors.HexColor('#c9d3e3')

def S(name, **kw):
    base = dict(fontName='DV', fontSize=8.8, leading=12.2, textColor=colors.black)
    base.update(kw); return ParagraphStyle(name, **base)
body = S('body', alignment=TA_JUSTIFY, spaceAfter=4)
bodyL = S('bodyL', spaceAfter=4)
h1 = S('h1', fontName='DV-B', fontSize=15, leading=19, textColor=NAVY, spaceBefore=9, spaceAfter=4, keepWithNext=1)
h2 = S('h2', fontName='DV-B', fontSize=11.5, leading=15, textColor=BLUE, spaceBefore=7, spaceAfter=3, keepWithNext=1)
h3 = S('h3', fontName='DV-B', fontSize=10, leading=13, textColor=BLUE, spaceBefore=6, spaceAfter=3, keepWithNext=1)
cell = S('cell', fontSize=7.4, leading=9.4)
cellB = S('cellB', fontName='DV-B', fontSize=7.4, leading=9.4, textColor=colors.white)
cap = S('cap', fontName='DV-I', fontSize=8, leading=10.5, textColor=GREY, alignment=TA_CENTER, spaceAfter=8)
bullet = S('bullet', leftIndent=14, bulletIndent=3, spaceAfter=2.5, alignment=TA_LEFT)
code = S('code', fontName='DVM', fontSize=7.6, leading=9.6, backColor=colors.HexColor('#f4f4f4'), leftIndent=4, rightIndent=4, borderPadding=3, spaceAfter=6)
note = S('note', fontSize=8.5, leading=11.5, textColor=RED, backColor=colors.HexColor('#fdecee'), borderPadding=5, spaceBefore=4, spaceAfter=8)
info = S('info', fontSize=8.5, leading=11.5, textColor=NAVY, backColor=LIGHT, borderPadding=5, spaceBefore=4, spaceAfter=8)

def P(t, st=body): return Paragraph(t, st)
def H1(t): return Paragraph(t, h1)
def H2(t): return Paragraph(t, h2)
def H3(t): return Paragraph(t, h3)
item = S('item', spaceAfter=4, alignment=TA_LEFT)
def BL(items, numbered=False):
    # Plain paragraphs (no bullet symbols). numbered=True prefixes 1., 2., ... for step lists.
    return [Paragraph(('%d. ' % (n + 1) if numbered else '') + i, item) for n, i in enumerate(items)]
def tbl(rows, widths, header=True, zebra=True, extra=None):
    data = []
    for ri, r in enumerate(rows):
        data.append([Paragraph(str(c), cellB if (header and ri == 0) else cell) for c in r])
    t = Table(data, colWidths=widths, repeatRows=1 if header else 0)
    st = [('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),0.4,LINE),
          ('LEFTPADDING',(0,0),(-1,-1),3.5),('RIGHTPADDING',(0,0),(-1,-1),3.5),
          ('TOPPADDING',(0,0),(-1,-1),2.5),('BOTTOMPADDING',(0,0),(-1,-1),2.5)]
    if header: st.append(('BACKGROUND',(0,0),(-1,0),NAVY))
    if zebra:
        for i in range(1 if header else 0, len(rows)):
            if i % 2 == 0: st.append(('BACKGROUND',(0,i),(-1,i),colors.HexColor('#f6f8fc')))
    if extra: st += extra
    t.setStyle(TableStyle(st)); return t
def img(path, width):
    from PIL import Image as PI
    w, h = PI.open(path).size
    return Image(path, width=width, height=width*h/w)

class Doc(BaseDocTemplate):
    def __init__(self, fn, title, footer, author='Atilla Bora AYDIN (1802627)', **kw):
        super().__init__(fn, pagesize=A4, leftMargin=2*cm, rightMargin=2*cm, topMargin=2.0*cm, bottomMargin=1.8*cm,
                         title=title, author=author, **kw)
        self.footer = footer
        fr = Frame(self.leftMargin, self.bottomMargin, self.width, self.height, id='f')
        self.addPageTemplates([PageTemplate(id='cover', frames=[fr], onPage=lambda c, d: None),
                               PageTemplate(id='main', frames=[fr], onPage=self.decor)])
    def decor(self, c, d):
        c.saveState(); c.setFont('DV', 7.5); c.setFillColor(GREY)
        c.drawString(2*cm, 1.1*cm, self.footer); c.drawRightString(A4[0]-2*cm, 1.1*cm, 'Page %d' % d.page)
        c.setStrokeColor(LINE); c.line(2*cm, 1.45*cm, A4[0]-2*cm, 1.45*cm); c.restoreState()
    def afterFlowable(self, f):
        if isinstance(f, Paragraph) and f.style.name in ('h1','h2'):
            lvl = 0 if f.style.name == 'h1' else 1
            self.notify('TOCEntry', (lvl, f.getPlainText(), self.page))
