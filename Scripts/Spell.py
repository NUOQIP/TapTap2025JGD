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
    def __init__(self, **kwargs):
        default = {
            'spell_id': kwargs.get('spell_id', -1),
            'spell_name': kwargs.get('spell_name', '默认'),
            'spell_type': kwargs.get('spell_type', SpellType.damage),
            'spell_shape': kwargs.get('spell_shape', SpellShape.small_rect),
            'spell_value': kwargs.get('spell_value', 0),
            'spell_rare': kwargs.get('spell_rare', 0),
            'spell_desc': kwargs.get('spell_desc', ''),
            'spell_trigger': kwargs.get('spell_trigger', False)
        }
        self.data = default
        # 支持直接传入字典
        for k, v in kwargs.items():
            if k in self.data:
                self.data[k] = v
        # 支持通过id读取
        if self.data['spell_id'] >= 0 and not kwargs.get('from_dict', False):
            self.read_spell(self.data['spell_id'])

    def __getitem__(self, key):
        return self.data[key]

    def __setitem__(self, key, value):
        self.data[key] = value

    # 读取文件法术
    def read_spell(self, spell_id):
        import json
        import os
        spells_path = os.path.join(os.path.dirname(__file__), './Spells/spells.json')
        # 读取失败时重置数据
        def _reset_spell_data(name):
            self.data['spell_id'] = -1
            self.data['spell_name'] = name
            self.data['spell_type'] = SpellType.damage
            self.data['spell_shape'] = SpellShape.small_rect
            self.data['spell_value'] = 0
            self.data['spell_rare'] = 0
            self.data['spell_desc'] = ""
            self.data['spell_trigger'] = False
        try:
            with open(spells_path, 'r', encoding='utf-8') as f:
                spells = json.load(f)
            for spell in spells:
                if spell.get('spell_id') == spell_id:
                    # 需要特殊处理的枚举字段
                    enum_fields = {
                        'spell_type': (SpellType, 'damage'),
                        'spell_shape': (SpellShape, 'small_rect')
                    }
                    for key in self.data.keys():
                        if key in enum_fields:
                            enum_cls, default = enum_fields[key]
                            self.data[key] = enum_cls[spell.get(key, default)]
                        else:
                            self.data[key] = spell.get(key, self.data[key])
                    return
            # 未找到法术，全部重置
            _reset_spell_data("未知法术")
        except Exception as e:
            print(f"读取法术失败: {e}")
            _reset_spell_data("读取失败")

    # 获取法术属性
    def get_spell_attr(self):
        return self.data.copy()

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
        return shape_map.get(self.data['spell_shape'], [(0, 0)])

    # 执行法术效果
    def execute(self, target=None):
        strategy = SPELL_STRATEGY_MAP.get(self.data['spell_type'])
        if strategy:
            strategy.execute(self, target)
        else:
            print(f"未实现 {self.data['spell_type']} 类型法术效果")
