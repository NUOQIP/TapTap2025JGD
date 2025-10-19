import Spell


class Card:
    # -------- 卡牌属性 --------
    card_id = -1  # 卡牌编号
    card_name = "默认"  # 卡牌名称
    card_value = 0  # 卡牌数值
    backpack = [  # 卡牌背包
        [0, 0, 0, 0, 0],
        [0, 1, 1, 1, 0],
        [0, 1, 1, 1, 0],
        [0, 1, 1, 1, 0],
        [0, 0, 0, 0, 0]
    ]
    backpack_exec = [  # 卡牌背包(执行)
        [1, 1], [1, 2], [1, 3]
    ]

    # -------- 卡牌方法 --------

    # 实例化 数值放置
    def __init__(self, card_id, card_name, value=5, value_location=(1, 1)):
        self.card_id = card_id
        self.card_name = card_name

        # 实例化数值法术
        spell = Spell.NumberSpell(spell_id=0, spell_name="数值", spell_shape=Spell.Shape.small_rect, spell_value=value)

        self.backpack[value_location[0]][value_location[1]] = spell
        self.card_value = value

    # 基础合法性检查(背包内必须含有number法术)
    def check_base(self):
        pass

    # 数值法术初始化
