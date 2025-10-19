from enum import Enum
from SpellStrategy import *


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


# 策略注册表
SPELL_STRATEGY_MAP = {
    SpellType.damage: DamageSpellStrategy(),
    SpellType.draw: DrawSpellStrategy(),
    # 可继续扩展其他类型
}


class Spell:
    def __init__(self, spell_id=-1, spell_name="默认",
                 spell_type=SpellType.damage, spell_shape=SpellShape.small_rect,
                 spell_value=0, spell_rare=0, spell_desc=""
                 ):
        """
        :param spell_id: 法术编号 (默认-1,[创建-1,读取ID])
        :param spell_name: 法术名称 (默认"默认")
        :param spell_type: 法术类型 (默认伤害型)
        :param spell_shape: 法术形状 (默认小矩形)
        :param spell_value: 法术数值 (默认0, 仅数值型法术有效)
        :param spell_value: 法术稀有度 (默认0)
        :param spell_desc: 法术描述 (默认"")
        """
        if spell_id < 0:
            self.spell_id = spell_id
            self.spell_name = spell_name
            self.spell_type = spell_type
            self.spell_shape = spell_shape
            self.spell_value = spell_value
            self.spell_rare = spell_rare
            self.spell_desc = spell_desc
        else:
            self.read_spell(spell_id)

    # 读取文件法术
    def read_spell(self, spell_id):
        import json
        import os
        spells_path = os.path.join(os.path.dirname(__file__), './Spells/spells.json')
        try:
            with open(spells_path, 'r', encoding='utf-8') as f:
                spells = json.load(f)
            for spell in spells:
                if spell.get('spell_id') == spell_id:
                    self.spell_id = spell.get('spell_id', -1)
                    self.spell_name = spell.get('spell_name', "默认")
                    # 枚举类型转换
                    self.spell_type = SpellType[spell.get('spell_type', 'damage')]
                    self.spell_shape = SpellShape[spell.get('spell_shape', 'small_rect')]
                    self.spell_value = spell.get('spell_value', 0)
                    self.spell_rare = spell.get('spell_rare', 0)
                    self.spell_desc = spell.get('spell_desc', "")
                    return
            # 未找到法术
            self.spell_id = -1
            self.spell_name = "未知法术"
            self.spell_type = SpellType.damage
            self.spell_shape = SpellShape.small_rect
            self.spell_value = 0
            self.spell_rare = 0
            self.spell_desc = ""
        except Exception as e:
            print(f"读取法术失败: {e}")
            self.spell_id = -1
            self.spell_name = "读取失败"
            self.spell_type = SpellType.damage
            self.spell_shape = SpellShape.small_rect
            self.spell_value = 0
            self.spell_rare = 0
            self.spell_desc = ""

    # 获取法术属性
    def get_spell_attr(self):
        return [self.spell_id, self.spell_name, self.spell_type, self.spell_shape, self.spell_value, self.spell_rare, self.spell_desc]

    # 获取形状坐标(相对)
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

    # 执行法术效果
    def execute(self, target=None):
        strategy = SPELL_STRATEGY_MAP.get(self.spell_type)
        if strategy:
            strategy.execute(self, target)
        else:
            print(f"未实现 {self.spell_type} 类型法术效果")
