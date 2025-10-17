class Card:
    # 法杖基础属性
    card_container_max = [5][5]  # 九宫格背包对象
    card_container = []  # 九宫格背包激活对象
    card_container_exec_seq = []  # 背包内法术执行序列
    card_cost = 0  # 卡牌费用

    def __init__(self, card_container = ):
        self.card_container = card_container
