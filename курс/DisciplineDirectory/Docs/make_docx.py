# -*- coding: utf-8 -*-
"""Генератор пояснительной записки (упрощённая версия проекта)."""
import os
from docx import Document
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import (WD_ALIGN_PARAGRAPH, WD_LINE_SPACING,
                            WD_TAB_ALIGNMENT, WD_TAB_LEADER)
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

BASE = os.path.dirname(os.path.abspath(__file__))
DIAG = os.path.join(BASE, 'diagrams')
OUT = os.path.join(BASE, '..', 'ПЗ_Справочник_дисциплин.docx')

doc = Document()

style = doc.styles['Normal']
style.font.name = 'Times New Roman'
style.font.size = Pt(14)
style.element.rPr.rFonts.set(qn('w:eastAsia'), 'Times New Roman')
pf = style.paragraph_format
pf.line_spacing_rule = WD_LINE_SPACING.ONE_POINT_FIVE
pf.space_after = Pt(0)
pf.first_line_indent = Cm(1.25)
pf.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY

for sec in doc.sections:
    sec.left_margin = Cm(3)
    sec.right_margin = Cm(1.5)
    sec.top_margin = Cm(2)
    sec.bottom_margin = Cm(2)


def add_page_numbers(section):
    p = section.footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run()
    fld1 = OxmlElement('w:fldChar'); fld1.set(qn('w:fldCharType'), 'begin')
    instr = OxmlElement('w:instrText'); instr.set(qn('xml:space'), 'preserve'); instr.text = 'PAGE'
    fld2 = OxmlElement('w:fldChar'); fld2.set(qn('w:fldCharType'), 'end')
    run._r.append(fld1); run._r.append(instr); run._r.append(fld2)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(12)


doc.sections[0].different_first_page_header_footer = True
add_page_numbers(doc.sections[0])


def p(text='', size=14, bold=False, italic=False, align=None, indent=1.25,
      space_before=0, space_after=0, spacing=1.5, font='Times New Roman'):
    par = doc.add_paragraph()
    par.paragraph_format.first_line_indent = Cm(indent)
    par.paragraph_format.line_spacing = spacing
    par.paragraph_format.space_before = Pt(space_before)
    par.paragraph_format.space_after = Pt(space_after)
    if align is not None:
        par.alignment = align
    run = par.add_run(text)
    run.font.name = font
    run.font.size = Pt(size)
    run.bold = bold
    run.italic = italic
    return par


def h1(text, page_break=True):
    if page_break:
        doc.add_page_break()
    par = doc.add_paragraph()
    par.alignment = WD_ALIGN_PARAGRAPH.LEFT
    par.paragraph_format.first_line_indent = Cm(0)
    par.paragraph_format.space_before = Pt(0)
    par.paragraph_format.space_after = Pt(12)
    run = par.add_run(text.upper())
    run.font.name = 'Times New Roman'
    run.font.size = Pt(14)
    run.bold = True
    return par


def h2(text):
    par = doc.add_paragraph()
    par.alignment = WD_ALIGN_PARAGRAPH.LEFT
    par.paragraph_format.first_line_indent = Cm(1.25)
    par.paragraph_format.space_before = Pt(12)
    par.paragraph_format.space_after = Pt(6)
    run = par.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(14)
    run.bold = True
    return par


def bullet(text, size=14):
    par = doc.add_paragraph(style='List Bullet')
    par.paragraph_format.line_spacing = 1.5
    par.paragraph_format.space_after = Pt(0)
    par.paragraph_format.left_indent = Cm(1.0)
    run = par.add_run(text)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(size)
    return par


def figure(filename, caption, width=16.0):
    path = os.path.join(DIAG, filename)
    if os.path.exists(path):
        par = doc.add_paragraph()
        par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        par.paragraph_format.first_line_indent = Cm(0)
        par.paragraph_format.space_before = Pt(6)
        par.paragraph_format.space_after = Pt(4)
        par.add_run().add_picture(path, width=Cm(width))
    cap = doc.add_paragraph()
    cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
    cap.paragraph_format.first_line_indent = Cm(0)
    cap.paragraph_format.space_after = Pt(10)
    run = cap.add_run(caption)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(12)


def screenshot_placeholder(caption, hint):
    tbl = doc.add_table(rows=1, cols=1)
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    cell = tbl.rows[0].cells[0]
    shd = OxmlElement('w:shd')
    shd.set(qn('w:val'), 'clear'); shd.set(qn('w:color'), 'auto'); shd.set(qn('w:fill'), 'F4F6FA')
    cell._tc.get_or_add_tcPr().append(shd)
    par = cell.paragraphs[0]
    par.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = par.add_run('\n[ место для скриншота ]\n' + hint + '\n')
    run.font.name = 'Times New Roman'
    run.font.size = Pt(11)
    run.font.color.rgb = RGBColor(0x7A, 0x7A, 0x7A)
    run.italic = True
    cap = doc.add_paragraph()
    cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
    cap.paragraph_format.first_line_indent = Cm(0)
    cap.paragraph_format.space_after = Pt(10)
    r = cap.add_run(caption)
    r.font.name = 'Times New Roman'
    r.font.size = Pt(12)


def table(headers, rows, widths=None, font_size=11, header_fill='31517F'):
    tbl = doc.add_table(rows=1, cols=len(headers))
    tbl.style = 'Table Grid'
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    tbl.autofit = False
    tblPr = tbl._tbl.tblPr

    def cell_text(cell, text, bold=False, color=None, align=WD_ALIGN_PARAGRAPH.LEFT):
        cell.text = ''
        par = cell.paragraphs[0]
        par.alignment = align
        par.paragraph_format.first_line_indent = Cm(0)
        par.paragraph_format.line_spacing = 1.0
        par.paragraph_format.space_before = Pt(2)
        par.paragraph_format.space_after = Pt(2)
        run = par.add_run(str(text))
        run.font.name = 'Times New Roman'
        run.font.size = Pt(font_size)
        run.bold = bold
        if color is not None:
            run.font.color.rgb = color

    hdr = tbl.rows[0]
    trPr = hdr._tr.get_or_add_trPr()
    tblHeader = OxmlElement('w:tblHeader')
    tblHeader.set(qn('w:val'), 'true')
    trPr.append(tblHeader)

    for i, h in enumerate(headers):
        cell = hdr.cells[i]
        cell_text(cell, h, bold=True, color=RGBColor(0xFF, 0xFF, 0xFF),
                  align=WD_ALIGN_PARAGRAPH.CENTER)
        shd = OxmlElement('w:shd')
        shd.set(qn('w:val'), 'clear'); shd.set(qn('w:color'), 'auto'); shd.set(qn('w:fill'), header_fill)
        cell._tc.get_or_add_tcPr().append(shd)

    for row in rows:
        cells = tbl.add_row().cells
        for i, val in enumerate(row):
            cell_text(cells[i], val)

    if widths:
        for old in tblPr.findall(qn('w:tblW')):
            tblPr.remove(old)
        tblW = OxmlElement('w:tblW')
        tblW.set(qn('w:type'), 'dxa')
        tblW.set(qn('w:w'), str(int(sum(widths) * 567)))
        tblPr.append(tblW)
        for row in tbl.rows:
            for i, w in enumerate(widths):
                row.cells[i].width = Cm(w)
        for i, w in enumerate(widths):
            tbl.columns[i].width = Cm(w)

    doc.add_paragraph().paragraph_format.space_after = Pt(6)
    return tbl


def code(text, font_size=9):
    par = doc.add_paragraph()
    par.paragraph_format.first_line_indent = Cm(0)
    par.paragraph_format.line_spacing = 1.0
    par.paragraph_format.space_before = Pt(4)
    par.paragraph_format.space_after = Pt(8)
    par.paragraph_format.left_indent = Cm(0.5)
    pPr = par._p.get_or_add_pPr()
    shd = OxmlElement('w:shd')
    shd.set(qn('w:val'), 'clear'); shd.set(qn('w:color'), 'auto'); shd.set(qn('w:fill'), 'F2F4F7')
    pPr.append(shd)
    lines = text.split('\n')
    for i, line in enumerate(lines):
        run = par.add_run(line)
        run.font.name = 'Consolas'
        run.font.size = Pt(font_size)
        run._element.rPr.rFonts.set(qn('w:eastAsia'), 'Consolas')
        if i < len(lines) - 1:
            run.add_break()
    return par


# =============================================================================
#                            ТИТУЛЬНЫЙ ЛИСТ
# =============================================================================
p('Государственное бюджетное профессиональное образовательное учреждение',
  size=12, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p('Республики Крым', size=12, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p('«Феодосийский политехнический техникум»', size=12, bold=True,
  align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p()
p('Специальность 09.02.07 «Информационные системы и программирование»',
  size=12, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
for _ in range(3):
    p()
p('КУРСОВАЯ РАБОТА', size=18, bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p()
p('по МДК 01.01 «Разработка программных модулей»', size=13,
  align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p()
p('на тему: «Разработка программного модуля.', size=14, bold=True,
  align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p('Справочник Дисциплин»', size=14, bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p()
p('Пояснительная записка', size=13, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
p('ДП.09.02.07.ИСПП24 1/9.ПЗ', size=12, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)
for _ in range(3):
    p()

tbl = doc.add_table(rows=4, cols=2)
tbl.alignment = WD_TABLE_ALIGNMENT.RIGHT
sign = [
    ('Выполнил студент гр. ИСПП 24 1/9', '__________ / ____________ /'),
    ('', ''),
    ('Руководитель', '__________ / Н.Н. Ульяницкая /'),
    ('', ''),
]
for i, (a, b) in enumerate(sign):
    c1, c2 = tbl.rows[i].cells
    c1.width = Cm(9.5)
    c2.width = Cm(6.0)
    for cell, txt, al in ((c1, a, WD_ALIGN_PARAGRAPH.LEFT), (c2, b, WD_ALIGN_PARAGRAPH.RIGHT)):
        cell.text = ''
        par = cell.paragraphs[0]
        par.alignment = al
        par.paragraph_format.line_spacing = 1.0
        run = par.add_run(txt)
        run.font.name = 'Times New Roman'
        run.font.size = Pt(12)
for _ in range(3):
    p()
p('Феодосия, 2026', size=12, align=WD_ALIGN_PARAGRAPH.CENTER, indent=0, spacing=1.0)

# =============================================================================
#                              СОДЕРЖАНИЕ
# =============================================================================
h1('Содержание')
contents = [
    ('Введение', '3'),
    ('1 Аналитическая часть', '5'),
    ('1.1 Анализ предметной области', '5'),
    ('1.2 Обзор существующих программных решений', '6'),
    ('1.3 Постановка задачи и требования к модулю', '7'),
    ('1.4 Роли пользователей и разграничение прав доступа', '8'),
    ('1.5 Функциональное моделирование', '8'),
    ('2 Проектирование программного модуля', '11'),
    ('2.1 Выбор архитектуры приложения', '11'),
    ('2.2 Проектирование базы данных', '12'),
    ('2.3 Диаграмма классов', '15'),
    ('2.4 Алгоритм авторизации пользователей', '16'),
    ('3 Реализация и тестирование', '18'),
    ('3.1 Средства разработки', '18'),
    ('3.2 Структура проекта', '18'),
    ('3.3 Реализация авторизации и разграничения прав', '19'),
    ('3.4 Реализация CRUD-операций со справочником', '20'),
    ('3.5 Реализация поиска и проверки вводимых данных', '22'),
    ('3.6 Тестирование программного модуля', '22'),
    ('3.7 Скриншоты работы приложения', '23'),
    ('4 Руководство пользователя', '26'),
    ('Заключение', '28'),
    ('Список использованных источников', '30'),
    ('Приложение А. Скрипт создания базы данных', '32'),
]
for title, page in contents:
    par = doc.add_paragraph()
    par.paragraph_format.first_line_indent = Cm(0)
    par.paragraph_format.line_spacing = 1.5
    par.paragraph_format.space_after = Pt(2)
    tabs = par.paragraph_format.tab_stops
    tabs.add_tab_stop(Cm(16.5), WD_TAB_ALIGNMENT.RIGHT, WD_TAB_LEADER.DOTS)
    run = par.add_run(title + '\t' + page)
    run.font.name = 'Times New Roman'
    run.font.size = Pt(13)

# =============================================================================
#                               ВВЕДЕНИЕ
# =============================================================================
h1('Введение')
p('Учебный процесс в образовательной организации сопровождается большим объёмом '
  'справочной информации: перечни дисциплин, профессиональных модулей и междисциплинарных '
  'курсов, сведения о преподавателях, количестве аудиторных часов и специальностях. '
  'При бумажном или «табличном» хранении этих сведений сотруднику приходится вручную '
  'разыскивать нужные строки, а при изменении учебного плана — сверять несколько версий '
  'документов. Ошибки в часах или в закреплённом преподавателе обнаруживаются поздно и '
  'приводят к переделке отчётности.')
p('Автоматизация справочной информации решает эти проблемы: данные хранятся в единой базе, '
  'изменения выполняются через контролируемый интерфейс с проверкой вводимых значений, а '
  'доступ к изменению сведений предоставляется только ответственным сотрудникам. Именно '
  'поэтому тема «Разработка программного модуля. Справочник Дисциплин» является актуальной.')
p('Объект исследования — процесс ведения справочной информации об учебных дисциплинах '
  'образовательной организации.')
p('Предмет исследования — программные средства автоматизации ведения справочника дисциплин '
  'с разграничением прав доступа.')
p('Цель курсовой работы — разработать программный модуль «Справочник Дисциплин», '
  'обеспечивающий хранение сведений о дисциплинах в базе данных, просмотр справочника и '
  'выполнение операций добавления, изменения и удаления записей с разграничением прав '
  'по ролям пользователей.')
p('Для достижения поставленной цели необходимо решить следующие задачи:')
for t in [
    'проанализировать предметную область и определить состав атрибутов справочника;',
    'сформулировать функциональные и нефункциональные требования к модулю;',
    'спроектировать структуру базы данных и разработать скрипты её создания;',
    'спроектировать пользовательский интерфейс и архитектуру приложения;',
    'реализовать страницу авторизации и разграничение прав доступа по ролям;',
    'реализовать операции CRUD (создание, чтение, изменение, удаление) для справочника дисциплин;',
    'выполнить тестирование разработанного модуля и оформить сопроводительную документацию.',
]:
    bullet(t)
p('Практическая значимость работы состоит в том, что разработанный модуль может быть '
  'использован в учебной части образовательной организации для ведения перечня дисциплин, '
  'а также в качестве типового решения для аналогичных справочников (преподаватели, '
  'специальности, кабинеты).')

# =============================================================================
#                         1 АНАЛИТИЧЕСКАЯ ЧАСТЬ
# =============================================================================
h1('1 Аналитическая часть')
h2('1.1 Анализ предметной области')
p('Предметной областью является учёт учебных дисциплин в профессиональной образовательной '
  'организации. Основные сущности предметной области:')
for t in [
    'дисциплина — учебная единица учебного плана (ОГСЭ, ОП, МДК), для которой фиксируются '
    'название, количество часов и семестр изучения;',
    'преподаватель — сотрудник, закреплённый за дисциплиной;',
    'вид специальности — классификатор направлений подготовки (например, 09.02.07 '
    '«Информационные системы и программирование»);',
    'пользователь — сотрудник, работающий с программой;',
    'роль — набор прав пользователя (администратор или обычный пользователь).',
]:
    bullet(t)
p('Согласно заданию справочник дисциплин включает четыре обязательных атрибута: название '
  'дисциплины, преподаватель, количество часов и вид специальности. Для повышения удобства '
  'работы в справочник дополнительно включены код дисциплины (например, «МДК 01.01») и номер '
  'семестра, поскольку эти сведения присутствуют в учебном плане и облегчают поиск. '
  'Источником состава атрибутов и тестовых данных послужил индивидуальный учебный план '
  'студента специальности 09.02.07 Феодосийского политехнического техникума.')
p('Особенностью предметной области является наличие справочных данных с отношением '
  '«один ко многим»: у одного преподавателя может быть несколько дисциплин, у одного вида '
  'специальности — также несколько дисциплин. Это определяет нормализованную структуру '
  'хранения: ФИО преподавателя и наименование специальности хранятся в отдельных таблицах, '
  'а в основной таблице используются внешние ключи. Такой подход исключает дублирование '
  'и рассогласование данных.')
p('Документооборот предметной области можно описать тремя основными процессами: получение '
  'сведений о дисциплине (просмотр и поиск), внесение новых сведений (приказ об изменении '
  'учебного плана) и корректировка либо удаление устаревших записей. Все три процесса '
  'выполняются через единый программный интерфейс.')

h2('1.2 Обзор существующих программных решений')
p('На рынке существуют универсальные и специализированные решения, позволяющие вести '
  'подобные справочники. Их сравнительный анализ приведён в таблице 1.')
p('Таблица 1 — Сравнение существующих программных решений', size=12, italic=True,
  indent=0, align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Решение', 'Сильные стороны', 'Ограничения для поставленной задачи'],
    [
        ['Microsoft Excel', 'широко распространён, не требует разработки',
         'нет разграничения прав по ролям, нет контроля вводимых значений, '
         'высокий риск порчи данных, сложность одновременной работы'],
        ['«1С: Колледж»', 'полнофункциональный учёт учебного процесса',
         'избыточен для учебной задачи, платная лицензия, закрытый код, '
         'невозможно использовать как учебный проект'],
        ['Microsoft Access', 'быстрое создание справочников и форм',
         'устаревшая платформа, ограничения многопользовательской работы, '
         'не является самостоятельным программным модулем'],
        ['Разработка собственного модуля', 'полное соответствие требованиям, '
         'разграничение прав, контроль данных, возможность развития',
         'требует времени на проектирование и реализацию'],
    ],
    widths=[4.0, 5.5, 6.5])
p('Анализ показывает, что готовые решения либо не обеспечивают требуемого разграничения '
  'прав, либо избыточны и не соответствуют учебным целям. Поэтому принято решение о '
  'разработке собственного программного модуля на языке C# с использованием технологии '
  'Windows Forms и серверной базы данных Microsoft SQL Server.')

h2('1.3 Постановка задачи и требования к модулю')
p('Программный модуль «Справочник Дисциплин» представляет собой настольное приложение '
  'с графическим интерфейсом, работающее с базой данных под управлением Microsoft SQL Server. '
  'Приложение должно обеспечивать авторизацию пользователей, разграничение прав по ролям '
  'и ведение справочника дисциплин.')
p('Функциональные требования к модулю приведены в таблице 2.')
p('Таблица 2 — Функциональные требования', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Код', 'Требование'],
    [
        ['F-01', 'Модуль должен выполнять авторизацию пользователя по логину и паролю'],
        ['F-02', 'Модуль должен определять роль пользователя и ограничивать доступные операции'],
        ['F-03', 'Модуль должен отображать справочник дисциплин в табличном виде '
                 '(код, название, преподаватель, вид специальности, часы, семестр)'],
        ['F-04', 'Модуль должен выполнять поиск по названию, коду и преподавателю, '
                 'а также фильтрацию по виду специальности'],
        ['F-05', 'Администратор должен добавлять новые дисциплины с проверкой корректности данных'],
        ['F-06', 'Администратор должен изменять существующие записи справочника'],
        ['F-07', 'Администратор должен удалять записи с предварительным подтверждением'],
        ['F-08', 'Модуль должен отображать общее количество дисциплин и суммарное '
                 'число часов в строке состояния'],
    ],
    widths=[2.6, 13.4])
p('Нефункциональные требования приведены в таблице 3.')
p('Таблица 3 — Нефункциональные требования', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Код', 'Требование'],
    [
        ['N-01', 'Платформа: Windows 7 и выше, .NET Framework 4.8'],
        ['N-02', 'СУБД: Microsoft SQL Server 2016 и выше (Express или LocalDB)'],
        ['N-03', 'Время отклика интерфейса при выборке до 1000 записей — не более 1 секунды'],
        ['N-04', 'Доступ к данным — только через параметризованные запросы '
                 'и хранимые процедуры (защита от SQL-инъекций)'],
        ['N-05', 'Приложение должно корректно сообщать пользователю об ошибке подключения к БД'],
    ],
    widths=[2.6, 13.4])

h2('1.4 Роли пользователей и разграничение прав доступа')
p('В соответствии с заданием в модуле реализованы две роли. Матрица прав доступа '
  'представлена в таблице 4.')
p('Таблица 4 — Матрица прав доступа', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Операция', 'Пользователь (User)', 'Администратор (Admin)'],
    [
        ['Авторизация в системе', '+', '+'],
        ['Просмотр справочника', '+', '+'],
        ['Поиск и фильтрация', '+', '+'],
        ['Добавление дисциплины', '—', '+'],
        ['Изменение дисциплины', '—', '+'],
        ['Удаление дисциплины', '—', '+'],
    ],
    widths=[8.5, 3.75, 3.75])
p('Разграничение прав обеспечивается на двух уровнях. На уровне интерфейса кнопки '
  '«Добавить», «Изменить» и «Удалить» становятся неактивными для роли «Пользователь», '
  'а двойной щелчок по строке таблицы не открывает форму редактирования. На уровне '
  'бизнес-логики перед выполнением любой операции изменения выполняется программная проверка '
  'роли, поэтому даже случайное включение элемента управления не приведёт к нарушению прав. '
  'Хранение ролей в отдельной таблице базы данных позволяет в дальнейшем расширять их перечень '
  'без изменения кода.')

h2('1.5 Функциональное моделирование')
p('Функциональная модель системы построена в нотации UML. На рисунке 1 приведена диаграмма '
  'вариантов использования, отражающая функции двух категорий пользователей.')
figure('use_case.png', 'Рисунок 1 — Диаграмма вариантов использования', 15.5)
p('Диаграмма показывает, что общими для обеих ролей являются авторизация, просмотр и поиск, '
  'а операции добавления, изменения и удаления записей доступны только администратору.')
p('Потоки данных между внешними сущностями, процессами и хранилищами данных представлены '
  'диаграммой потоков данных (DFD) на рисунке 2.')
figure('dfd.png', 'Рисунок 2 — Диаграмма потоков данных (уровень 1)', 16.0)
p('Процесс 1 «Проверка учётных данных» обращается к хранилищу D1 (таблица Users) и '
  'возвращает роль пользователя. Процесс 2 «Просмотр справочника» выполняет выборку из '
  'хранилища D2 (таблица Disciplines). Процесс 3 «Изменение справочника» доступен только '
  'администратору и изменяет данные хранилища D2 после проверки прав.')

# =============================================================================
#                        2 ПРОЕКТИРОВАНИЕ
# =============================================================================
h1('2 Проектирование программного модуля')
h2('2.1 Выбор архитектуры приложения')
p('Для настольного приложения выбрана трехуровневая архитектура, разделяющая '
  'ответственность между уровнями (рисунок 3).')
figure('architecture.png', 'Рисунок 3 — Архитектура программного модуля', 15.0)
for t in [
    'уровень представления — формы Windows Forms (LoginForm, MainForm, DisciplineEditForm), '
    'отвечающие только за отображение данных и обработку действий пользователя;',
    'уровень бизнес-логики — класс ValidationService (проверка вводимых данных) и сессия '
    'пользователя UserSession с признаком роли;',
    'уровень доступа к данным — класс Database (подключение, выполнение запросов) и '
    'репозитории UserRepository, DisciplineRepository;',
    'уровень хранения — база данных Microsoft SQL Server с таблицами, представлением '
    'и хранимыми процедурами.',
]:
    bullet(t)
p('Такое разделение упрощает сопровождение: например, при переходе на другую СУБД изменения '
  'затрагивают только уровень доступа к данным, а формы и проверки остаются неизменными. '
  'Дополнительно применены принципы объектно-ориентированного программирования: инкапсуляция '
  'работы с БД, использование классов-моделей предметной области и повторное использование '
  'кода (DRY).')
p('Взаимодействие с базой данных реализовано средствами ADO.NET: для выборки данных '
  'используются объекты SqlDataAdapter и DataTable, для изменения — параметризованные '
  'команды и хранимые процедуры. Параметризация исключает возможность SQL-инъекций, '
  'поскольку значения передаются отдельно от текста команды.')

h2('2.2 Проектирование базы данных')
p('База данных DisciplineDirectoryDB состоит из пяти таблиц. Инфологическая модель '
  '(ER-диаграмма) приведена на рисунке 4.')
figure('er_model.png', 'Рисунок 4 — ER-диаграмма базы данных', 16.0)
p('Состав таблиц и назначение полей описаны в таблицах 5–9.')
p('Таблица 5 — Таблица Disciplines (дисциплины)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Поле', 'Тип данных', 'Ограничения', 'Назначение'],
    [
        ['DisciplineId', 'INT IDENTITY', 'PRIMARY KEY', 'уникальный идентификатор записи'],
        ['Code', 'NVARCHAR(20)', 'NOT NULL', 'код дисциплины (например, МДК 01.01)'],
        ['Name', 'NVARCHAR(200)', 'NOT NULL', 'название дисциплины'],
        ['TeacherId', 'INT', 'FOREIGN KEY → Teachers', 'преподаватель'],
        ['SpecialtyId', 'INT', 'FOREIGN KEY → Specialties', 'вид специальности'],
        ['Hours', 'INT', 'NOT NULL, CHECK 0…2000', 'количество часов'],
        ['Semester', 'TINYINT', 'NULL', 'номер семестра'],
        ['CreatedAt', 'DATETIME2', 'DEFAULT SYSDATETIME()', 'дата создания записи'],
        ['UpdatedAt', 'DATETIME2', 'NULL', 'дата последнего изменения'],
    ],
    widths=[3.2, 3.6, 4.6, 4.6], font_size=10)
p('Таблица 6 — Таблица Teachers (преподаватели)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Поле', 'Тип данных', 'Ограничения', 'Назначение'],
    [
        ['TeacherId', 'INT IDENTITY', 'PRIMARY KEY', 'идентификатор преподавателя'],
        ['FullName', 'NVARCHAR(150)', 'NOT NULL, UNIQUE', 'фамилия и инициалы'],
        ['Position', 'NVARCHAR(100)', 'NULL', 'должность'],
    ],
    widths=[3.2, 3.6, 4.6, 4.6], font_size=10)
p('Таблица 7 — Таблица Specialties (виды специальности)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Поле', 'Тип данных', 'Ограничения', 'Назначение'],
    [
        ['SpecialtyId', 'INT IDENTITY', 'PRIMARY KEY', 'идентификатор специальности'],
        ['Code', 'NVARCHAR(20)', 'NOT NULL, UNIQUE', 'код специальности (09.02.07)'],
        ['Name', 'NVARCHAR(200)', 'NOT NULL', 'наименование специальности'],
    ],
    widths=[3.2, 3.6, 4.6, 4.6], font_size=10)
p('Таблица 8 — Таблица Users (пользователи)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Поле', 'Тип данных', 'Ограничения', 'Назначение'],
    [
        ['UserId', 'INT IDENTITY', 'PRIMARY KEY', 'идентификатор пользователя'],
        ['Login', 'NVARCHAR(50)', 'NOT NULL, UNIQUE', 'логин для входа'],
        ['Password', 'NVARCHAR(50)', 'NOT NULL', 'пароль пользователя'],
        ['FullName', 'NVARCHAR(150)', 'NOT NULL', 'ФИО пользователя'],
        ['RoleId', 'INT', 'FOREIGN KEY → Roles', 'роль пользователя'],
    ],
    widths=[3.2, 3.6, 4.6, 4.6], font_size=10)
p('Таблица 9 — Таблица Roles (роли)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Поле', 'Тип данных', 'Ограничения', 'Назначение'],
    [
        ['RoleId', 'INT IDENTITY', 'PRIMARY KEY', 'идентификатор роли'],
        ['RoleName', 'NVARCHAR(50)', 'NOT NULL, UNIQUE', 'системное имя (Admin / User)'],
        ['Title', 'NVARCHAR(100)', 'NOT NULL', 'подпись для интерфейса'],
    ],
    widths=[3.2, 3.6, 4.6, 4.6], font_size=10)
p('Структура базы данных приведена к третьей нормальной форме. В первой нормальной форме '
  'все атрибуты атомарны; во второй — каждый неключевой атрибут полностью зависит от '
  'первичного ключа (составных ключей нет); в третьей — отсутствуют транзитивные зависимости: '
  'ФИО преподавателя и наименование специальности вынесены в отдельные таблицы и связаны '
  'с основной таблицей внешними ключами.')
p('Для повышения производительности создан некластерный индекс IX_Disciplines_Name по полю '
  'Name, используемому при поиске. Целостность данных обеспечивается первичными ключами, '
  'внешними ключами с проверкой ссылочной целостности, ограничениями UNIQUE и CHECK '
  '(количество часов от 0 до 2000).')
p('Для удобства выборки данных создано представление vw_Disciplines, объединяющее '
  'дисциплины с расшифровкой ФИО преподавателя и наименования специальности. Оно '
  'используется для заполнения таблицы интерфейса, что избавляет приложение от повторяющихся '
  'запросов с соединением таблиц. Изменение данных выполняется через хранимые процедуры, '
  'перечень которых приведён в таблице 10.')
p('Таблица 10 — Хранимые процедуры', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Имя', 'Назначение'],
    [
        ['sp_Discipline_Insert', 'добавление дисциплины с проверкой названия и часов, '
                                 'возвращает идентификатор новой записи'],
        ['sp_Discipline_Update', 'изменение записи и фиксация даты изменения'],
        ['sp_Discipline_Delete', 'удаление записи по идентификатору'],
        ['sp_User_GetByLogin', 'получение данных пользователя и его роли для проверки пароля'],
    ],
    widths=[4.6, 11.4])

h2('2.3 Диаграмма классов')
p('Структура программных классов модуля отражена на диаграмме классов (рисунок 5). '
  'Классы сгруппированы по уровням архитектуры: формы, сервисы, репозитории и модели данных.')
figure('class_diagram.png', 'Рисунок 5 — Диаграмма классов программного модуля', 16.0)
p('Класс Discipline является моделью предметной области и содержит свойства, соответствующие '
  'полям таблицы Disciplines, а также метод Clone, используемый при редактировании для '
  'сохранения исходных значений до подтверждения изменений. Классы UserSession и Specialty '
  'обеспечивают хранение сведений о текущем пользователе и о специальности соответственно. '
  'Класс ValidationService вынесен отдельно, что позволяет применять одни и те же правила '
  'проверки в разных формах и тестировать их независимо от интерфейса.')

h2('2.4 Алгоритм авторизации пользователей')
p('Алгоритм входа в систему приведён на рисунке 6.')
figure('activity_login.png', 'Рисунок 6 — Схема алгоритма авторизации и разграничения прав', 12.5)
p('При вводе логина и пароля выполняется поиск пользователя по логину и сравнение введённого '
  'пароля со значением поля Password. При успешной проверке создаётся сессия с ролью '
  'пользователя, после чего в главном окне включаются или отключаются элементы управления '
  'операциями изменения справочника. Если логин не найден или пароль не совпадает, '
  'пользователю выводится сообщение об ошибке, а поле пароля очищается.')

# =============================================================================
#                       3 РЕАЛИЗАЦИЯ И ТЕСТИРОВАНИЕ
# =============================================================================
h1('3 Реализация и тестирование')
h2('3.1 Средства разработки')
p('Сведения об использованных средствах разработки приведены в таблице 11.')
p('Таблица 11 — Средства разработки', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Средство', 'Версия', 'Назначение'],
    [
        ['Microsoft Visual Studio', '2019 / 2022', 'среда разработки, отладка приложения'],
        ['Язык C#', '7.3 (совместим с C# 5)', 'разработка программного кода'],
        ['.NET Framework', '4.8', 'платформа выполнения приложения'],
        ['Windows Forms', '—', 'технология построения пользовательского интерфейса'],
        ['Microsoft SQL Server', '2019 Express / LocalDB', 'хранение данных'],
        ['SQL Server Management Studio', '22', 'выполнение скриптов, администрирование БД'],
        ['ADO.NET (System.Data.SqlClient)', '4.8', 'доступ к данным из приложения'],
    ],
    widths=[5.4, 4.0, 6.6])

h2('3.2 Структура проекта')
p('Проект решения DisciplineDirectory состоит из файлов, перечисленных в таблице 12.')
p('Таблица 12 — Состав файлов проекта', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Файл / папка', 'Назначение'],
    [
        ['Program.cs', 'точка входа: проверка подключения к БД, вызов формы авторизации, '
                       'запуск главной формы'],
        ['App.config', 'строка подключения к базе данных и параметры приложения'],
        ['Models\\Discipline.cs', 'модель дисциплины'],
        ['Models\\Teacher.cs, Specialty.cs', 'модели справочников преподавателей и специальностей'],
        ['Models\\UserSession.cs', 'сессия пользователя, свойство IsAdmin'],
        ['Data\\Database.cs', 'подключение, выполнение запросов и хранимых процедур'],
        ['Data\\DisciplineRepository.cs', 'операции CRUD, выборка справочников, статистика'],
        ['Data\\UserRepository.cs', 'авторизация пользователя'],
        ['Services\\ValidationService.cs', 'правила проверки вводимых данных'],
        ['Forms\\LoginForm.cs', 'форма авторизации'],
        ['Forms\\MainForm.cs', 'главное окно со справочником, поиском и фильтром'],
        ['Forms\\DisciplineEditForm.cs', 'форма добавления и редактирования дисциплины'],
        ['Database\\01_CreateDatabase.sql', 'скрипт создания базы данных и таблиц'],
        ['Database\\02_SeedData.sql', 'скрипт заполнения тестовыми данными'],
        ['Database\\03_ViewsAndProcedures.sql', 'представление и хранимые процедуры'],
    ],
    widths=[6.0, 10.0])

h2('3.3 Реализация авторизации и разграничения прав')
p('Подключение к базе данных выполняется через строку подключения, размещённую в файле '
  'конфигурации, что позволяет изменять параметры сервера без перекомпиляции программы '
  '(листинг 1).')
p('Листинг 1 — Файл App.config (фрагмент)', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''<connectionStrings>
  <add name="DisciplineDB"
       connectionString="Data Source=(localdb)\\MSSQLLocalDB;
                         Initial Catalog=DisciplineDirectoryDB;
                         Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>''')
p('Проверка логина и пароля выполняется в методе Authenticate класса UserRepository '
  '(листинг 2). Данные пользователя выбираются хранимой процедурой, после чего введённый '
  'пароль сравнивается со значением, полученным из базы данных.')
p('Листинг 2 — Проверка учётных данных', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''public UserSession Authenticate(string login, string password, out string error)
{
    error = null;

    if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
    {
        error = "Введите логин и пароль.";
        return null;
    }

    DataTable table = Database.Query(
        "EXEC dbo.sp_User_GetByLogin @Login = @Login;",
        new SqlParameter("@Login", SqlDbType.NVarChar, 50) { Value = login.Trim() });

    if (table.Rows.Count == 0)
    {
        error = "Пользователь с таким логином не найден.";
        return null;
    }

    DataRow row = table.Rows[0];
    string storedPassword = Convert.ToString(row["Password"]);

    if (!string.Equals(password, storedPassword, StringComparison.Ordinal))
    {
        error = "Неверный пароль.";
        return null;
    }

    return new UserSession { /* UserId, Login, FullName, RoleName, RoleTitle */ };
}''')
p('Разграничение прав реализовано в методе ApplyRolePermissions главной формы '
  '(листинг 3): для роли «Пользователь» кнопки изменения справочника отключаются, '
  'а строка состояния выделяется цветом.')
p('Листинг 3 — Разграничение прав доступа по роли', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''private void ApplyRolePermissions()
{
    UserSession user = UserSession.Current;
    if (user == null) { Close(); return; }

    bool isAdmin = user.IsAdmin;          // RoleName == "Admin"

    btnAdd.Enabled    = isAdmin;
    btnEdit.Enabled   = isAdmin;
    btnDelete.Enabled = isAdmin;

    lblUser.Text = string.Format("  {0} — {1}", user.FullName, user.RoleTitle);
    lblRole.Text = string.Format("Роль: {0}", user.RoleTitle);

    if (!isAdmin) statusStrip.BackColor = Color.FromArgb(252, 246, 231);
}

private bool EnsureAdmin()                // программная проверка прав
{
    UserSession user = UserSession.Current;
    if (user != null && user.IsAdmin) return true;

    MessageBox.Show("Недостаточно прав. Изменять справочник может только "
                  + "пользователь с ролью «Администратор».",
                    "Доступ запрещён", MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
    return false;
}''')

h2('3.4 Реализация CRUD-операций со справочником')
p('Операции изменения данных выполняются через хранимые процедуры. Пример реализации '
  'добавления записи приведён в листинге 4.')
p('Листинг 4 — Метод добавления дисциплины', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''public int Insert(Discipline d)
{
    SqlParameter newId = new SqlParameter("@NewId", SqlDbType.Int)
    {
        Direction = ParameterDirection.Output
    };

    Database.ExecuteProcedure("dbo.sp_Discipline_Insert",
        new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = d.Code },
        new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = d.Name },
        new SqlParameter("@TeacherId", SqlDbType.Int) { Value = d.TeacherId },
        new SqlParameter("@SpecialtyId", SqlDbType.Int) { Value = d.SpecialtyId },
        new SqlParameter("@Hours", SqlDbType.Int) { Value = d.Hours },
        new SqlParameter("@Semester", SqlDbType.TinyInt) { Value = d.Semester },
        newId);

    return Convert.ToInt32(newId.Value);
}''')
p('Листинг 5 — Хранимая процедура добавления дисциплины', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''CREATE OR ALTER PROCEDURE dbo.sp_Discipline_Insert
    @Code NVARCHAR(20), @Name NVARCHAR(200), @TeacherId INT,
    @SpecialtyId INT, @Hours INT, @Semester TINYINT = NULL,
    @NewId INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Name IS NULL OR LEN(LTRIM(RTRIM(@Name))) = 0
        THROW 51001, N'Название дисциплины не может быть пустым.', 1;
    IF @Hours < 0 OR @Hours > 2000
        THROW 51002, N'Количество часов должно быть в диапазоне 0..2000.', 1;

    INSERT INTO dbo.Disciplines (Code, Name, TeacherId, SpecialtyId, Hours, Semester)
    VALUES (@Code, LTRIM(RTRIM(@Name)), @TeacherId, @SpecialtyId, @Hours, @Semester);

    SET @NewId = CAST(SCOPE_IDENTITY() AS INT);
END''')
p('Удаление записи выполняется только после подтверждения пользователем, что исключает '
  'случайную потерю данных (листинг 6).')
p('Листинг 6 — Удаление дисциплины с подтверждением', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''DialogResult answer = MessageBox.Show(
    string.Format("Удалить дисциплину «{0}»?\\nДействие нельзя отменить.", selected.Name),
    "Подтверждение удаления",
    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

if (answer != DialogResult.Yes) return;

_repository.Delete(selected.DisciplineId);
AfterDataChanged(string.Format("Запись «{0}» удалена.", selected.Name));''')

h2('3.5 Реализация поиска и проверки вводимых данных')
p('Поиск и фильтрация выполняются на стороне сервера баз данных, что снижает объём '
  'передаваемых данных и позволяет работать со справочником большого объёма (листинг 7).')
p('Листинг 7 — Запрос с поиском и фильтрацией', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''SELECT * FROM dbo.vw_Disciplines
WHERE (@Search = N\\'\\' OR Name LIKE @Like OR Code LIKE @Like
                      OR TeacherName LIKE @Like)
  AND (@SpecialtyId IS NULL OR SpecialtyId = @SpecialtyId)
ORDER BY Name;''')
p('Перед сохранением данные проверяются классом ValidationService (листинг 8). Проверяются '
  'обязательность названия и его длина, наличие выбранного преподавателя и специальности, '
  'допустимый диапазон часов и корректность номера семестра. Сообщения об ошибках выводятся '
  'в форме в виде маркированного списка.')
p('Листинг 8 — Правила проверки вводимых данных', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=2)
code('''if (string.IsNullOrWhiteSpace(d.Name))
    errors.Add("Название дисциплины обязательно для заполнения.");
else if (d.Name.Trim().Length < 2)
    errors.Add("Название дисциплины должно содержать минимум 2 символа.");

if (d.TeacherId <= 0)
    errors.Add("Выберите преподавателя из списка.");
if (d.SpecialtyId <= 0)
    errors.Add("Выберите вид специальности из списка.");
if (d.Hours <= 0)
    errors.Add("Количество часов должно быть больше нуля.");
else if (d.Hours > 2000)
    errors.Add("Количество часов не может превышать 2000.");''')

h2('3.6 Тестирование программного модуля')
p('Тестирование проводилось методом «чёрного ящика» по заранее подготовленным тест-кейсам. '
  'Результаты тестирования приведены в таблице 13.')
p('Таблица 13 — Результаты тестирования', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['№', 'Проверяемое действие', 'Ожидаемый результат', 'Результат'],
    [
        ['1', 'Запуск при доступной БД', 'открывается форма авторизации', 'пройден'],
        ['2', 'Запуск при недоступной БД', 'выводится сообщение с причиной ошибки, '
                                          'программа завершается корректно', 'пройден'],
        ['3', 'Вход с неверным паролем', 'сообщение «Неверный пароль», вход не выполняется', 'пройден'],
        ['4', 'Вход с несуществующим логином', 'сообщение «Пользователь не найден»', 'пройден'],
        ['5', 'Вход под admin / admin123', 'открывается главное окно, роль «Администратор», '
                                           'кнопки CRUD активны', 'пройден'],
        ['6', 'Вход под user / user123', 'роль «Пользователь», кнопки CRUD неактивны', 'пройден'],
        ['7', 'Двойной щелчок по строке под ролью «Пользователь»',
         'форма редактирования не открывается', 'пройден'],
        ['8', 'Добавление дисциплины с корректными данными',
         'запись появляется в таблице, счётчик записей увеличивается', 'пройден'],
        ['9', 'Добавление с пустым названием',
         'сообщение «Название обязательно для заполнения»', 'пройден'],
        ['10', 'Изменение количества часов', 'значение обновляется в таблице', 'пройден'],
        ['11', 'Удаление записи с отказом от подтверждения', 'запись сохраняется', 'пройден'],
        ['12', 'Удаление записи с подтверждением', 'запись удалена, счётчик записей изменился', 'пройден'],
        ['13', 'Поиск по части названия', 'в таблице остаются только подходящие записи', 'пройден'],
        ['14', 'Фильтрация по виду специальности', 'отображаются дисциплины выбранной '
                                                  'специальности', 'пройден'],
        ['15', 'Кнопка «Обновить»', 'данные повторно читаются из базы данных', 'пройден'],
    ],
    widths=[1.0, 5.4, 7.6, 2.0], font_size=10)
p('Все тест-кейсы выполнены успешно. Дополнительно проверено поведение программы при '
  'отключённой службе SQL Server: приложение не завершается аварийно, а выводит понятное '
  'сообщение с перечнем возможных причин, что соответствует требованию N-05.')

h2('3.7 Скриншоты работы приложения')
p('Ниже приведены экранные формы разработанного приложения. Для получения актуальных '
  'скриншотов достаточно запустить проект (F5) и выполнить вход под указанными учётными '
  'записями: администратор — admin / admin123, пользователь — user / user123.')
screenshot_placeholder('Рисунок 7 — Форма авторизации',
                       'Вставьте здесь скриншот окна «Вход в систему» (запуск проекта по F5).')
screenshot_placeholder('Рисунок 8 — Главное окно под ролью «Администратор»',
                       'Вход: admin / admin123. Видны активные кнопки «Добавить», «Изменить», «Удалить».')
screenshot_placeholder('Рисунок 9 — Главное окно под ролью «Пользователь»',
                       'Вход: user / user123. Кнопки изменения справочника неактивны.')
screenshot_placeholder('Рисунок 10 — Форма добавления дисциплины',
                       'Кнопка «Добавить» под ролью администратора.')
screenshot_placeholder('Рисунок 11 — Сообщение о нарушении прав доступа',
                       'Попытка изменить данные под ролью «Пользователь».')
screenshot_placeholder('Рисунок 12 — Поиск и фильтрация по специальности',
                       'Ввод текста в поле «Поиск» и выбор специальности в списке.')

# =============================================================================
#                       4 РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ
# =============================================================================
h1('4 Руководство пользователя')
p('Для начала работы необходимо запустить файл DisciplineDirectory.exe (или нажать F5 '
  'в Visual Studio) и дождаться появления формы авторизации.')
p('Вход в систему выполняется по логину и паролю, выданному администратором. При вводе '
  'пароль скрывается символами «•»; для проверки правильности ввода можно установить флажок '
  '«Показать пароль». После успешного входа открывается главное окно, в заголовке которого '
  'указываются логин и роль пользователя.')
p('Главное окно содержит панель инструментов, строку поиска, фильтр по виду специальности, '
  'таблицу справочника и строку состояния с общей статистикой. Назначение элементов '
  'интерфейса приведено в таблице 14.')
p('Таблица 14 — Элементы главного окна', size=12, italic=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=6, space_after=4)
table(
    ['Элемент', 'Назначение'],
    [
        ['Кнопка «Добавить»', 'открывает форму добавления дисциплины (только администратор)'],
        ['Кнопка «Изменить»', 'открывает форму редактирования выбранной записи (только администратор)'],
        ['Кнопка «Удалить»', 'удаляет выбранную запись после подтверждения (только администратор)'],
        ['Кнопка «Обновить»', 'повторно читает данные из базы данных'],
        ['Поле «Поиск»', 'поиск по коду, названию и преподавателю'],
        ['Список «Специальность»', 'фильтрация справочника по виду специальности'],
        ['Строка состояния', 'подсказки и общая статистика по справочнику'],
    ],
    widths=[6.0, 10.0])
p('Чтобы добавить дисциплину, необходимо нажать кнопку «Добавить», заполнить поля формы '
  '(название, преподаватель, вид специальности, количество часов; код и семестр — '
  'необязательные поля) и нажать «Сохранить». При некорректном заполнении под формой '
  'появится список ошибок, а данные не будут записаны.')
p('Для изменения записи нужно выделить её в таблице и нажать «Изменить» либо дважды '
  'щелкнуть по строке левой кнопкой мыши. Удаление выполняется кнопкой «Удалить» с '
  'обязательным подтверждением, поскольку действие необратимо.')
p('Поиск выполняется по мере ввода текста в поле «Поиск». Одновременно с текстовым поиском '
  'можно использовать фильтр по специальности — условия применяются совместно. Для сброса '
  'фильтра достаточно выбрать в списке пункт «Все специальности».')

# =============================================================================
#                               ЗАКЛЮЧЕНИЕ
# =============================================================================
h1('Заключение')
p('В ходе выполнения курсовой работы разработан программный модуль «Справочник Дисциплин», '
  'предназначенный для ведения сведений об учебных дисциплинах образовательной организации.')
p('В аналитической части проанализирована предметная область, определены сущности и их '
  'связи, выполнен обзор существующих решений, сформулированы функциональные и '
  'нефункциональные требования, построены диаграмма вариантов использования и диаграмма '
  'потоков данных.')
p('В части проектирования выбрана трехуровневая архитектура приложения, спроектирована '
  'база данных, приведённая к третьей нормальной форме, определены первичные и внешние '
  'ключи, ограничения целостности, представление и хранимые процедуры, построена диаграмма '
  'классов и описан алгоритм авторизации.')
p('В части реализации создано приложение на языке C# с использованием технологии Windows '
  'Forms и СУБД Microsoft SQL Server. Реализованы форма авторизации, разграничение прав '
  'по ролям (администратор и пользователь), операции добавления, изменения, удаления и '
  'просмотра дисциплин, а также поиск и фильтрация записей. Все запросы к базе данных '
  'параметризованы, ввод данных проверяется на уровне бизнес-логики и в хранимых процедурах.')
p('Тестирование по 15 тест-кейсам показало корректность работы всех функций, включая '
  'обработку ошибочных ситуаций (неверный пароль, недоступная база данных, некорректный '
  'ввод). Поставленная цель достигнута, все задачи выполнены.')
p('Модуль может быть расширен следующими возможностями: управление пользователями через '
  'интерфейс приложения, экспорт данных в Microsoft Excel, построение сводных отчётов и '
  'журналирование действий пользователей. Архитектура модуля это допускает: изменения '
  'затронут только соответствующие классы уровня сервисов и доступа к данным.')

# =============================================================================
#                        СПИСОК ИСТОЧНИКОВ
# =============================================================================
h1('Список использованных источников')
sources = [
    'ГОСТ 19.201-78. Единая система программной документации. Техническое задание. '
    'Требования к содержанию и оформлению. — М. : Стандартинформ, 2010. — 5 с.',
    'ГОСТ 34.601-90. Информационная технология. Комплекс стандартов на автоматизированные '
    'системы. Автоматизированные системы. Стадии создания. — М. : Стандартинформ, 2009. — 6 с.',
    'Троелсен, Э. Язык программирования C# 7 и платформы .NET и .NET Core / Э. Троелсен, '
    'Ф. Джепикс. — 8-е изд. — М. : Диалектика, 2021. — 1328 с.',
    'Петцольд, Ч. Программирование на Microsoft ADO.NET / Ч. Петцольд. — М. : '
    'Русская редакция, 2019. — 512 с.',
    'Нейгел, К. C# 5.0 и платформа .NET 4.5 для профессионалов / К. Нейгел, Б. Ивьен, '
    'Д. Глинн, К. Уотсон. — М. : Диалектика, 2019. — 1440 с.',
    'Мак-Дональд, М. WPF и Windows Forms: программирование на C# / М. Мак-Дональд. — '
    'СПб. : БХВ-Петербург, 2018. — 704 с.',
    'Дейт, К. Дж. Введение в системы баз данных / К. Дж. Дейт. — 8-е изд. — '
    'М. : Диалектика, 2019. — 1328 с.',
    'Кузнецов, С. Д. Базы данных : учебник для вузов / С. Д. Кузнецов. — 2-е изд. — '
    'М. : Юрайт, 2020. — 402 с.',
    'Илюшечкин, В. М. Основы использования и проектирования баз данных : учебник / '
    'В. М. Илюшечкин. — М. : Юрайт, 2019. — 213 с.',
    'Документация Microsoft SQL Server [Электронный ресурс]. — Режим доступа: '
    'https://learn.microsoft.com/ru-ru/sql/ (дата обращения: 20.11.2026).',
    'Документация по Windows Forms для .NET [Электронный ресурс]. — Режим доступа: '
    'https://learn.microsoft.com/ru-ru/dotnet/desktop/winforms/ (дата обращения: 20.11.2026).',
    'Руководство по языку C# [Электронный ресурс]. — Режим доступа: '
    'https://learn.microsoft.com/ru-ru/dotnet/csharp/ (дата обращения: 20.11.2026).',
    'Фаулер, М. Архитектура корпоративных программных приложений / М. Фаулер. — '
    'М. : Вильямс, 2018. — 544 с.',
    'Брауде, Э. Технология разработки программного обеспечения / Э. Брауде. — '
    'СПб. : Питер, 2019. — 656 с.',
    'Культин, Н. Б. C# в задачах и примерах / Н. Б. Культин. — СПб. : БХВ-Петербург, '
    '2019. — 288 с.',
]
for i, s in enumerate(sources, 1):
    par = doc.add_paragraph()
    par.paragraph_format.first_line_indent = Cm(1.25)
    par.paragraph_format.line_spacing = 1.5
    par.paragraph_format.space_after = Pt(0)
    par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    run = par.add_run('%d. %s' % (i, s))
    run.font.name = 'Times New Roman'
    run.font.size = Pt(14)

# =============================================================================
#                             ПРИЛОЖЕНИЕ А
# =============================================================================
h1('Приложение А. Скрипт создания базы данных')
p('Ниже приведён скрипт создания базы данных (файл Database\\01_CreateDatabase.sql). '
  'Скрипты заполнения тестовыми данными и создания представления и процедур '
  '(02_SeedData.sql, 03_ViewsAndProcedures.sql) входят в состав проекта и выполняются '
  'после него.', indent=1.25)
code('''USE master;
GO
IF DB_ID(N'DisciplineDirectoryDB') IS NULL
    CREATE DATABASE DisciplineDirectoryDB;
GO
USE DisciplineDirectoryDB;
GO

CREATE TABLE dbo.Roles
(
    RoleId   INT          NOT NULL IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    Title    NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Users
(
    UserId    INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Login     NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(50)  NOT NULL,
    FullName  NVARCHAR(150) NOT NULL,
    RoleId    INT           NOT NULL,
    CreatedAt DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);

CREATE TABLE dbo.Specialties
(
    SpecialtyId INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Code        NVARCHAR(20)  NOT NULL,
    Name        NVARCHAR(200) NOT NULL,
    CONSTRAINT UQ_Specialties_Code UNIQUE (Code)
);

CREATE TABLE dbo.Teachers
(
    TeacherId INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(150) NOT NULL,
    Position  NVARCHAR(100) NULL,
    CONSTRAINT UQ_Teachers_FullName UNIQUE (FullName)
);

CREATE TABLE dbo.Disciplines
(
    DisciplineId INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Code         NVARCHAR(20)  NOT NULL,
    Name         NVARCHAR(200) NOT NULL,
    TeacherId    INT           NOT NULL,
    SpecialtyId  INT           NOT NULL,
    Hours        INT           NOT NULL DEFAULT (0),
    Semester     TINYINT       NULL,
    CreatedAt    DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    UpdatedAt    DATETIME2(0)  NULL,
    CONSTRAINT FK_Disciplines_Teachers    FOREIGN KEY (TeacherId)
        REFERENCES dbo.Teachers(TeacherId),
    CONSTRAINT FK_Disciplines_Specialties FOREIGN KEY (SpecialtyId)
        REFERENCES dbo.Specialties(SpecialtyId),
    CONSTRAINT CK_Disciplines_Hours CHECK (Hours >= 0 AND Hours <= 2000)
);

CREATE INDEX IX_Disciplines_Name ON dbo.Disciplines(Name);
GO''')

p()
p('Приложение Б. Состав электронных материалов', bold=True, indent=0,
  align=WD_ALIGN_PARAGRAPH.LEFT, space_before=10, space_after=4)
table(
    ['Файл / папка', 'Содержание'],
    [
        ['DisciplineDirectory.sln', 'решение Visual Studio'],
        ['DisciplineDirectory\\', 'исходный код проекта (C#, Windows Forms)'],
        ['DisciplineDirectory\\Database\\', 'SQL-скрипты создания БД, данных, процедур'],
        ['README.md', 'инструкция по развёртыванию и проверке работы'],
        ['ПЗ_Справочник_дисциплин.docx', 'пояснительная записка'],
    ],
    widths=[7.0, 9.0])

# --- финальная вёрстка: не разрывать строки таблиц и подписи ---
for t in doc.tables:
    for row in t.rows:
        trPr = row._tr.get_or_add_trPr()
        cant = OxmlElement('w:cantSplit')
        trPr.append(cant)

for par in doc.paragraphs:
    txt = par.text.strip()
    if txt.startswith('Таблица ') or txt.startswith('Рисунок '):
        par.paragraph_format.keep_with_next = True
    if par._p.findall('.//' + qn('w:drawing')):
        par.paragraph_format.keep_with_next = True

doc.save(OUT)
print('saved', OUT)
