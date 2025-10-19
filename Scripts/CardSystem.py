import Card

class CardSystem:
    # -------- 卡牌系统 --------
    card_area_deck = []  # 牌堆区
    card_area_discord = []  # 弃牌区
    card_area_hand = []  # 手牌区
    card_area_draw = []  # 抽排区

    def __init__(self):
        pass

    # 抽牌
    def draw_by_num(self, draw_num = 1):
        pass

    # 弃牌
    def discard_by_index(self, discard_index = 0):
        card = self.card_area_hand[discard_index]
        self.card_area_hand.remove(card) # 移出手牌
        self.card_area_discord.append(card) # 添加弃牌
        return card

    # 出牌 (弃牌)
    def play_by_index(self, play_index = 0):
        return self.discard_by_index(play_index)

    # 洗牌
    def shuffle(self):
        pass

    # 获取当前手牌
    def get_hand(self):
        pass

    # 获取当前牌堆
    def get_deck(self):
        pass

    # 获取当前弃牌
    def get_discord(self):
        pass

    # 获取当前抽牌
    def get_draw(self):
        pass