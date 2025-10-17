import random

class Spell:
    def __init__(self, name, mana_cost, description=""):
        self.id = random.randint(1000, 9999)
        self.name = name
        self.mana_cost = mana_cost
        self.description = description

    def __repr__(self):
        return f"Spell({self.name}, Cost:{self.mana_cost})"

    def on_cast(self, state):
        """
        当法术被施放时调用。
        :param state: 一个包含当前施法状态的对象，例如 CastingState。
        """
        print(f"Casting {self.name}")
        pass

    def on_add_to_card(self, card, position):
        """
        当法术被添加到卡牌上时调用。
        :param card: Card 对象
        :param position: 在卡牌上的位置 (row, col)
        """
        print(f"{self.name} was added to {card} at {position}")
        pass

    def on_remove_from_card(self, card):
        """
        当法术从卡牌上移除时调用。
        :param card: Card 对象
        """
        print(f"{self.name} was removed from {card}")
        pass
