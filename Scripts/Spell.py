from enum import Enum


# 法术类型
class SpellType(Enum):
    number = -1  # 数值型
    damage = 0  # 伤害型
    draw = 1  # 抽牌型
    discard = 2  # 弃牌型
    buff = 3  # 效果型
    muti = 4  # 多重型
    passive = 5  # 被动型
    special = 6  # 特殊型


# 法术形状 (俄罗斯方块)
class SpellShape(Enum):
    small_rect = 0  # 小矩形 (1x1)
    medium_rect = 1  # 中矩形 (2x2)
    large_rect = 2  # 大矩形 (3x3)
    line_2 = 3  # 两格长形 (1x2 或 2x1)
    line_3 = 4  # 三格长形 (1x3 或 3x1, I形)
    line_4 = 5  # 四格长形 (1x4 或 4x1, I形)
    corner_3 = 6  # 三格拐角 (L形的一部分)
    l_shape = 7  # 四格L形
    l_shape_mirror = 8  # 四格L形 (镜像)
    z_shape = 9  # Z形
    z_shape_mirror = 10  # Z形 (镜像)
    t_shape = 11  # T形


class Spell:
    # ------ 法术属性 ------
    spell_id = -1  # 法术编号
    spell_name = "默认"  # 法术名称
    spell_type = SpellType.damage  # 默认伤害型
    spell_shape = SpellShape.small_rect  # 默认小矩形

    def __init__(self, spell_id=-1, spell_name="默认", spell_type=SpellType.damage, spell_shape=SpellShape.small_rect, spell_value=0):
        self.spell_id = spell_id
        self.spell_name = spell_name
        self.spell_type = spell_type
        self.spell_shape = spell_shape
        self.spell_value = spell_value

    # 合法性检查
    def check_valid(self):
        pass

    # 获取形状坐标
    def get_shape_coords(self):
        shape_map = {
            SpellShape.small_rect: [(0, 0)],
            SpellShape.medium_rect: [(0, 0), (0, 1), (1, 0), (1, 1)],
            SpellShape.large_rect: [(0, 0), (0, 1), (0, 2), (1, 0), (1, 1), (1, 2), (2, 0), (2, 1), (2, 2)],
            SpellShape.line_2: [(0, 0), (0, 1)],
            SpellShape.line_3: [(0, 0), (0, 1), (0, 2)],
            SpellShape.line_4: [(0, 0), (0, 1), (0, 2), (0, 3)],
            SpellShape.corner_3: [(0, 0), (0, 1), (1, 0)],
            SpellShape.l_shape: [(0, 0), (1, 0), (2, 0), (2, 1)],
            SpellShape.l_shape_mirror: [(0, 1), (1, 1), (2, 0), (2, 1)],
            SpellShape.z_shape: [(0, 0), (0, 1), (1, 1), (1, 2)],
            SpellShape.z_shape_mirror: [(0, 1), (0, 2), (1, 0), (1, 1)],
            SpellShape.t_shape: [(0, 0), (0, 1), (0, 2), (1, 1)]
        }
        return shape_map.get(self.spell_shape, [(0, 0)])

    # 执行法术效果 (子类重写)
    def execute(self, target=None):
        pass

