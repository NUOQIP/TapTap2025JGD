import Card

class CardSystem:
    # -------- 卡牌系统 --------
    card_area_deck = []  # 牌堆区
    card_area_discord = []  # 弃牌区
    card_area_hand = []  # 手牌区
    card_area_draw = []  # 抽排区

    def __init__(self):
           # 初始化各区为空列表
           self.card_area_deck = []
           self.card_area_discord = []
           self.card_area_hand = []
           self.card_area_draw = []

    # 抽牌
    def draw_by_num(self, draw_num = 1):
            # 从牌堆抽牌到手牌区
            drawn_cards = []
            for _ in range(draw_num):
                if not self.card_area_deck:
                    # 牌堆为空，自动洗牌
                    self.shuffle()
                    if not self.card_area_deck:
                        break  # 仍然没有牌可抽
                card = self.card_area_deck.pop(0)
                self.card_area_hand.append(card)
                drawn_cards.append(card)
            return drawn_cards

    # 弃牌
    def discard_by_index(self, discard_index = 0):
        card = self.card_area_hand[discard_index]
        self.card_area_hand.remove(card) # 移出手牌
        self.card_area_discord.append(card) # 添加弃牌
        return card

    # 出牌 (本质是先执行后弃牌)
    def play_by_index(self, play_index = 0):
        card = self.card_area_hand[play_index]
        card.exec_spell()
        return self.discard_by_index(play_index)

    # 洗牌
    def shuffle(self):
           # 将弃牌区全部洗入牌堆并打乱
           import random
           self.card_area_deck.extend(self.card_area_discord)
           self.card_area_discord.clear()
           random.shuffle(self.card_area_deck)

    # 获取当前手牌
    def get_hand(self):
           return self.card_area_hand

    # 获取当前牌堆
    def get_deck(self):
           return self.card_area_deck

    # 获取当前弃牌
    def get_discord(self):
           return self.card_area_discord

    # 获取当前抽牌
    def get_draw(self):
           return self.card_area_draw