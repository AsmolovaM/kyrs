import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle, Ellipse, Polygon
plt.rcParams['font.family'] = 'DejaVu Sans'
BLUE = '#31517f'
DARK = '#1f3a5f'

# ---------------- 1. Use case diagram ----------------
fig, ax = plt.subplots(figsize=(8.6, 5.6))
ax.set_xlim(0, 10); ax.set_ylim(0, 7); ax.axis('off')
ax.add_patch(Rectangle((2.7, 0.25), 6.9, 6.5, fill=False, lw=1.2, ec='#888'))
ax.text(6.1, 6.45, 'Система «Справочник дисциплин»', ha='center', fontsize=8.5, color='#555')

def actor(a, x, y, name):
    a.plot([x], [y + 0.45], marker='o', ms=9, mfc='white', mec=BLUE)
    a.plot([x, x], [y - 0.15, y + 0.33], color=BLUE, lw=1.2)
    a.plot([x - 0.28, x + 0.28], [y + 0.12, y + 0.12], color=BLUE, lw=1.2)
    a.plot([x, x - 0.22], [y - 0.15, y - 0.55], color=BLUE, lw=1.2)
    a.plot([x, x + 0.22], [y - 0.15, y - 0.55], color=BLUE, lw=1.2)
    a.text(x, y - 0.8, name, ha='center', fontsize=8)

actor(ax, 1.0, 4.6, 'Пользователь')
actor(ax, 1.0, 2.1, 'Администратор')
cases = [(6.1, 5.55, 'Авторизоваться в системе'),
         (6.1, 4.70, 'Просмотреть справочник'),
         (6.1, 3.85, 'Искать и фильтровать'),
         (6.1, 2.85, 'Добавить дисциплину'),
         (6.1, 2.00, 'Изменить дисциплину'),
         (6.1, 1.15, 'Удалить дисциплину')]
for x, y, t in cases:
    ax.add_patch(FancyBboxPatch((x - 1.8, y - 0.28), 3.6, 0.56,
                                boxstyle="round,pad=0.02,rounding_size=0.28",
                                fc='#eef3fb', ec=BLUE, lw=1.0))
    ax.text(x, y, t, ha='center', va='center', fontsize=8)
for y in [5.55, 4.70, 3.85]:
    ax.annotate('', xy=(4.25, y), xytext=(1.55, 4.6),
                arrowprops=dict(arrowstyle='-', color=BLUE, lw=0.9))
for y in [5.55, 4.70, 3.85, 2.85, 2.00, 1.15]:
    ax.annotate('', xy=(4.25, y), xytext=(1.55, 2.1),
                arrowprops=dict(arrowstyle='-', color=BLUE, lw=0.9))
plt.tight_layout(); plt.savefig('use_case.png', dpi=200); plt.close()

# ---------------- 2. ER diagram ----------------
fig, ax = plt.subplots(figsize=(9.8, 6.6))
ax.set_xlim(0, 12); ax.set_ylim(0, 8); ax.axis('off')

def table(x, y, w, title, rows):
    lh = 0.32
    h = 0.42 + lh * len(rows)
    ax.add_patch(Rectangle((x, y - h), w, h, fc='white', ec=BLUE, lw=1.1, zorder=2))
    ax.add_patch(Rectangle((x, y - 0.42), w, 0.42, fc=BLUE, ec=BLUE, lw=1.1, zorder=3))
    ax.text(x + w / 2, y - 0.21, title, ha='center', va='center', color='white',
            fontsize=8.2, fontweight='bold', zorder=4)
    for i, r in enumerate(rows):
        ax.text(x + 0.12, y - 0.42 - lh * (i + 1) + lh / 2, r, ha='left', va='center',
                fontsize=7.2, zorder=4)
    return (x, y - h, w, h)

table(4.3, 7.7, 3.5, 'Disciplines',
      ['PK DisciplineId: INT', '     Code: NVARCHAR(20)', '     Name: NVARCHAR(200)',
       'FK TeacherId: INT', 'FK SpecialtyId: INT', '     Hours: INT',
       '     Semester: TINYINT', '     CreatedAt: DATETIME2', '     UpdatedAt: DATETIME2'])
table(8.6, 7.7, 3.1, 'Specialties', ['PK SpecialtyId: INT', '     Code: NVARCHAR(20)', '     Name: NVARCHAR(200)'])
table(0.4, 7.7, 3.4, 'Teachers', ['PK TeacherId: INT', '     FullName: NVARCHAR(150)', '     Position: NVARCHAR(100)'])
table(0.4, 4.05, 3.0, 'Roles', ['PK RoleId: INT', '     RoleName: NVARCHAR(50)', '     Title: NVARCHAR(100)'])
table(4.3, 4.05, 3.5, 'Users',
      ['PK UserId: INT', '     Login: NVARCHAR(50)', '     Password: NVARCHAR(50)',
       '     FullName: NVARCHAR(150)', 'FK RoleId: INT'])

def link(p1, p2, t1, t2):
    ax.annotate('', xy=p2, xytext=p1, arrowprops=dict(arrowstyle='-', color=BLUE, lw=1.1))
    ax.text(p1[0] + 0.12 * (p2[0] - p1[0]), p1[1] + 0.12 * (p2[1] - p1[1]), t1, fontsize=7.5,
            color=BLUE, fontweight='bold')
    ax.text(p1[0] + 0.86 * (p2[0] - p1[0]), p1[1] + 0.86 * (p2[1] - p1[1]), t2, fontsize=7.5,
            color=BLUE, fontweight='bold')

ax.annotate('', xy=(4.3, 6.5), xytext=(3.8, 6.5), arrowprops=dict(arrowstyle='-', color=BLUE, lw=1.1))
ax.text(3.86, 6.62, '1', fontsize=7.5, color=BLUE, fontweight='bold')
ax.text(4.18, 6.62, 'N', fontsize=7.5, color=BLUE, fontweight='bold')
link((7.8, 6.5), (8.6, 6.5), 'N', '1')      # Disciplines - Specialties
link((4.3, 3.20), (3.4, 3.20), 'N', '1')      # Users - Roles
ax.set_ylim(1.7, 8.0)
plt.tight_layout(); plt.savefig('er_model.png', dpi=200); plt.close()

# ---------------- 3. Architecture ----------------
fig, ax = plt.subplots(figsize=(8.6, 5.6))
ax.set_xlim(0, 10); ax.set_ylim(0, 8); ax.axis('off')

def layer(y, title, items, fc):
    ax.add_patch(FancyBboxPatch((0.5, y), 9.0, 1.05, boxstyle="round,pad=0.03,rounding_size=0.1",
                                fc=fc, ec=BLUE, lw=1.2))
    ax.text(0.75, y + 0.80, title, fontsize=9, fontweight='bold', color=DARK)
    ax.text(0.75, y + 0.28, items, fontsize=7.6, color='#333')

layer(6.5, 'Уровень представления (Windows Forms)',
      'LoginForm  •  MainForm: DataGridView, поиск и фильтрация  •  DisciplineEditForm', '#e8f0fb')
layer(4.9, 'Уровень бизнес-логики (Services)',
      'ValidationService (проверка данных)  •  UserSession (текущий пользователь и роль)', '#eef7ea')
layer(3.3, 'Уровень доступа к данным (ADO.NET)',
      'Database: подключение, Query/Execute  •  DisciplineRepository  •  UserRepository', '#fdf3e3')
layer(1.7, 'СУБД Microsoft SQL Server',
      'Таблицы  •  Представление vw_Disciplines  •  Хранимые процедуры CRUD и авторизации', '#f6ebf6')
for y in [6.4, 4.8, 3.2]:
    ax.annotate('', xy=(5.0, y), xytext=(5.0, y + 0.1),
                arrowprops=dict(arrowstyle='<|-|>', color=BLUE, lw=1.0))
ax.text(5.0, 1.05, 'Пользователь', ha='center', fontsize=9, color=BLUE)
ax.annotate('', xy=(5.0, 1.6), xytext=(5.0, 1.2),
            arrowprops=dict(arrowstyle='<|-|>', color=BLUE, lw=1.0))
plt.tight_layout(); plt.savefig('architecture.png', dpi=200); plt.close()

# ---------------- 4. Activity: authorization ----------------
fig, ax = plt.subplots(figsize=(6.8, 7.8))
ax.set_xlim(0, 8); ax.set_ylim(0, 13); ax.axis('off')

def term(x, y, t):
    ax.add_patch(Ellipse((x, y), 1.6, 0.6, fc='#e8f0fb', ec=BLUE, lw=1.0))
    ax.text(x, y, t, ha='center', va='center', fontsize=7.6)

def block(x, y, w, h, t):
    ax.add_patch(Rectangle((x - w / 2, y - h / 2), w, h, fc='#fdf3e3', ec=BLUE, lw=1.0))
    ax.text(x, y, t, ha='center', va='center', fontsize=7.5)

def dec(x, y, w, h, t):
    ax.add_patch(Polygon([[x, y + h / 2], [x + w / 2, y], [x, y - h / 2], [x - w / 2, y]],
                         closed=True, fc='#eef7ea', ec=BLUE, lw=1.0))
    ax.text(x, y, t, ha='center', va='center', fontsize=7.2)

def down(x, y1, y2):
    ax.annotate('', xy=(x, y2), xytext=(x, y1),
                arrowprops=dict(arrowstyle='-|>', color=BLUE, lw=1.0))

term(4, 12.4, 'Начало'); down(4, 12.1, 11.5)
block(4, 10.9, 3.6, 0.9, 'Ввод логина и пароля'); down(4, 10.45, 9.95)
block(4, 9.4, 4.2, 0.9, 'Поиск пользователя по логину'); down(4, 8.95, 8.45)
dec(4, 7.85, 3.6, 1.15, 'Пользователь\nнайден?')
ax.annotate('', xy=(5.9, 7.85), xytext=(7.3, 7.85),
            arrowprops=dict(arrowstyle='-|>', color='#b02a2a', lw=1.0))
ax.text(7.4, 8.1, 'Нет', fontsize=7.5, color='#b02a2a')
block(7.0, 7.1, 1.9, 0.66, 'Сообщение\nоб ошибке')
ax.annotate('', xy=(7.0, 6.5), xytext=(7.0, 6.77),
            arrowprops=dict(arrowstyle='-|>', color=BLUE, lw=1.0))
ax.annotate('', xy=(4.0, 11.35), xytext=(6.9, 6.4),
            arrowprops=dict(arrowstyle='-|>', color=BLUE, lw=0.9,
                            connectionstyle='arc3,rad=0.38'))
down(4, 7.28, 6.95)
dec(4, 6.3, 3.6, 1.15, 'Хэш пароля\nсовпадает?')
ax.annotate('', xy=(5.9, 6.3), xytext=(7.3, 6.3),
            arrowprops=dict(arrowstyle='-|>', color='#b02a2a', lw=1.0))
ax.text(7.4, 6.55, 'Нет', fontsize=7.5, color='#b02a2a')
down(4, 5.72, 5.35)
block(4, 4.8, 4.2, 1.0, 'Создание сессии\nи определение роли'); down(4, 4.3, 3.95)
dec(4, 3.3, 3.8, 1.2, 'Роль =\nАдминистратор?')
ax.annotate('', xy=(2.6, 2.8), xytext=(2.6, 2.7),
            arrowprops=dict(arrowstyle='-|>', color=BLUE, lw=1.0))
ax.plot([2.6, 2.6], [2.7, 2.25], color=BLUE, lw=1.0)
ax.text(2.35, 2.62, 'Да', fontsize=7.4)
block(2.5, 1.75, 2.6, 0.8, 'Доступны CRUD\nи просмотр')
ax.plot([5.4, 5.4], [3.3, 2.25], color=BLUE, lw=1.0)
ax.annotate('', xy=(5.4, 2.2), xytext=(5.4, 2.25),
            arrowprops=dict(arrowstyle='-|>', color=BLUE, lw=1.0))
ax.text(5.6, 2.62, 'Нет', fontsize=7.4)
block(5.6, 1.75, 2.2, 0.8, 'Только\nпросмотр')
ax.plot([2.5, 2.5], [1.35, 0.85], color=BLUE, lw=1.0)
ax.plot([5.6, 5.6], [1.35, 0.85], color=BLUE, lw=1.0)
ax.plot([2.5, 5.6], [0.85, 0.85], color=BLUE, lw=1.0)
ax.plot([4, 4], [0.85, 0.75], color=BLUE, lw=1.0)
term(4, 0.45, 'Конец')
plt.tight_layout(); plt.savefig('activity_login.png', dpi=200); plt.close()

# ---------------- 5. Class diagram ----------------
fig, ax = plt.subplots(figsize=(10.4, 7.0))
ax.set_xlim(0, 14); ax.set_ylim(0, 9); ax.axis('off')

def cls(x, y, w, title, attrs, methods):
    lh = 0.29
    h = 0.42 + lh * len(attrs) + 0.12 + lh * max(len(methods), 1)
    ax.add_patch(Rectangle((x, y - h), w, h, fc='white', ec=BLUE, lw=1.1, zorder=2))
    ax.add_patch(Rectangle((x, y - 0.42), w, 0.42, fc=BLUE, ec=BLUE, lw=1.1, zorder=3))
    ax.text(x + w / 2, y - 0.21, title, ha='center', va='center', color='white',
            fontsize=8.3, fontweight='bold', zorder=4)
    yy = y - 0.42
    for a in attrs:
        yy -= lh
        ax.text(x + 0.1, yy + lh / 2, a, fontsize=6.7, va='center', zorder=4)
    yy -= 0.12
    ax.plot([x, x + w], [yy, yy], color=BLUE, lw=0.8)
    for m in methods:
        yy -= lh
        ax.text(x + 0.1, yy + lh / 2, m, fontsize=6.7, va='center', style='italic', zorder=4)

cls(0.3, 8.7, 3.6, 'LoginForm',
    ['- _users: UserRepository', '- txtLogin, txtPassword', '- lblError: Label'],
    ['+ btnLogin_Click()', '+ btnCancel_Click()'])
cls(5.0, 8.7, 3.9, 'UserRepository',
    ['- (состояния нет)'],
    ['+ Authenticate(login, pwd,', '   out error): UserSession'])
cls(9.9, 8.7, 3.8, 'UserSession',
    ['+ UserId: int', '+ Login: string', '+ FullName: string',
     '+ RoleName: string', '+ RoleTitle: string'],
    ['+ IsAdmin: bool', '+ Current: UserSession'])
cls(0.3, 5.9, 3.6, 'MainForm',
    ['- _repository: DisciplineRepo', '- gridDisciplines', '- btnAdd/btnEdit/btnDelete'],
    ['+ ApplyRolePermissions()', '+ LoadDisciplines()', '+ btnAdd_Click()',
     '+ btnEdit_Click()', '+ btnDelete_Click()'])
cls(5.0, 5.9, 3.9, 'DisciplineRepository',
    ['- (состояния нет)'],
    ['+ GetAll(search, specId, order)', '+ GetById(id): Discipline', '+ Insert(d): int',
     '+ Update(d): void', '+ Delete(id): void', '+ GetSpecialties()', '+ GetTeachers()'])
cls(9.9, 5.9, 3.8, 'Discipline (модель)',
    ['+ DisciplineId: int', '+ Code: string', '+ Name: string',
     '+ TeacherId: int', '+ SpecialtyId: int', '+ Hours: int', '+ Semester: int?'],
    ['+ Clone(): Discipline'])
cls(0.3, 2.4, 3.6, 'DisciplineEditForm',
    ['- Discipline: Discipline', '- cmbTeacher, cmbSpecialty', '- numHours'],
    ['+ btnSave_Click()'])
cls(5.0, 2.4, 3.9, 'ValidationService',
    ['static class'],
    ['+ Validate(d): List<string>'])
cls(9.9, 2.4, 3.8, 'Database',
    ['static class'],
    ['+ Query(sql, p): DataTable', '+ ExecuteProcedure(name, p)', '+ TestConnection(out err)'])
for p1, p2 in [((3.9, 8.3), (5.0, 8.3)), ((3.9, 5.2), (5.0, 5.2)), ((3.9, 1.8), (5.0, 1.8)),
               ((8.9, 8.0), (9.9, 7.6)), ((8.9, 5.0), (9.9, 5.0)), ((8.9, 1.7), (9.9, 2.0))]:
    ax.annotate('', xy=p2, xytext=p1, arrowprops=dict(arrowstyle='-', color=BLUE, lw=1.0))
plt.tight_layout(); plt.savefig('class_diagram.png', dpi=200); plt.close()

# ---------------- 6. DFD ----------------
fig, ax = plt.subplots(figsize=(9.8, 5.6))
ax.set_xlim(0, 12); ax.set_ylim(0, 7); ax.axis('off')

def ext(x, y, t):
    ax.add_patch(Rectangle((x - 1.0, y - 0.42), 2.0, 0.84, fc='#f6ebf6', ec='#7b4b7b', lw=1.0))
    ax.text(x, y, t, ha='center', va='center', fontsize=8)

def proc(x, y, w, h, t):
    ax.add_patch(FancyBboxPatch((x - w / 2, y - h / 2), w, h,
                                boxstyle="round,pad=0.02,rounding_size=0.22",
                                fc='#e8f0fb', ec=BLUE, lw=1.1))
    ax.text(x, y, t, ha='center', va='center', fontsize=7.6)

def store(x, y, w, t):
    ax.add_patch(Rectangle((x - w / 2, y - 0.28), w, 0.56, fc='#fdf3e3', ec='#8a6d2f', lw=1.0))
    ax.plot([x - w / 2 + 0.5, x - w / 2 + 0.5], [y - 0.28, y + 0.28], color='#8a6d2f', lw=1.0)
    ax.text(x + 0.15, y, t, ha='center', va='center', fontsize=7.5)

ext(1.4, 4.5, 'Пользователь')
ext(1.4, 1.3, 'Администратор')
proc(5.2, 6.0, 2.9, 0.9, '1. Проверка\nучётных данных')
proc(5.2, 3.6, 2.9, 0.9, '2. Просмотр\nсправочника')
proc(5.2, 1.3, 2.9, 0.9, '3. Изменение\nсправочника')
store(9.2, 6.0, 2.4, 'D1 | Users')
store(9.2, 3.6, 2.4, 'D2 | Disciplines')

def a(x1, y1, x2, y2, t=None, tx=None, ty=None, fs=6.9, color=BLUE):
    ax.annotate('', xy=(x2, y2), xytext=(x1, y1),
                arrowprops=dict(arrowstyle='-|>', color=color, lw=1.0))
    if t:
        ax.text(tx if tx is not None else (x1 + x2) / 2,
                ty if ty is not None else (y1 + y2) / 2 + 0.14,
                t, fontsize=fs, ha='center', color='#444')

# процесс 1 — авторизация
a(2.45, 4.72, 3.70, 5.80, 'логин/пароль', 2.62, 5.52)
a(6.70, 6.18, 7.95, 6.18, 'запрос', 7.3, 6.33)
a(7.95, 5.85, 6.70, 5.85, 'логин, пароль', 7.3, 5.70)
# процесс 2 — просмотр
a(2.45, 4.30, 3.70, 3.72, 'запрос на\nпросмотр', 2.92, 3.96)
a(6.70, 3.58, 7.95, 3.58, 'SELECT', 7.3, 3.72)
a(7.95, 3.30, 6.70, 3.30, 'данные', 7.3, 3.16)
# процесс 3 — CRUD
a(2.45, 1.30, 3.70, 1.30, 'CRUD-запрос', 3.0, 1.44)
a(6.70, 1.45, 7.95, 3.20, 'INSERT / UPDATE / DELETE', 7.45, 2.05)
plt.tight_layout(); plt.savefig('dfd.png', dpi=200); plt.close()

print('diagrams done')
