import Spell


class Card:
    # -------- 卡牌属性 --------
    card_id = -1  # 卡牌编号
    card_name = "默认卡牌名称"  # 卡牌名称
    card_value = 0  # 卡牌数值
    backpack_content = [] # 卡牌背包(内容)[Spell,占用格]
    backpack_active = [  # 卡牌背包(激活)[0:无,1:空闲,2:占用]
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
        spell = Spell.Spell(
            spell_id=1,
            spell_name="数值",
            spell_type=Spell.SpellType.number,
            spell_shape=Spell.SpellShape.small_rect,
            spell_value=value
        )

        self.backpack_active[value_location[0]][value_location[1]] = spell
        self.card_value = value

    # 基础合法性检查(背包内必须含有number法术)
    def check_base(self):
        for item in self.backpack_active:


    # 数值法术初始化
