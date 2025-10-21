from ..CardSystem.Card import *


class Timeline:
    # -------- 时间轴属性 --------
    timeline_length = 0  # 时间轴长度
    timeline_queue = [0 for _ in range(timeline_length)]  # 时间轴队列
    card_queue = []  # 卡牌队列 {card, start_time, end_time}
    current_time = 0  # 当前时间点
    target = None  # 时间轴目标（执行卡牌时的默认目标）

    # 初始化时间轴
    def __init__(self, timeline_length=10, target=None):
        self.timeline_length = timeline_length
        self.timeline_queue = [0 for _ in range(timeline_length)]
        self.card_queue = []  # 实例化卡牌队列
        self.current_time = 0
        self.target = target

    # -------- 卡牌放置检测 --------
    # 添加卡牌到时间轴
    def add_card_to_timeline(self, card: Card, time):
        # 冲突检测
        time_during = card.get_exec_spell_count()

        # 检查时间是否在有效范围内
        if time < 0 or time >= self.timeline_length:
            return False

        # 检查卡牌持续时间是否超出时间轴范围
        if time + time_during > self.timeline_length:
            return False

        # 检查该时间段内是否有冲突
        for t in range(time, time + time_during):
            if self.timeline_queue[t] != 0:
                return False  # 该时间段已被占用

        # 将卡牌索引添加到时间轴（使用卡牌在 card_queue 中的索引+1，0表示空）
        card_index = len(self.card_queue) + 1
        for t in range(time, time + time_during):
            self.timeline_queue[t] = card_index

        # 将卡牌信息添加到卡牌队列
        self.card_queue.append({
            'card': card,
            'start_time': time,
            'end_time': time + time_during,
        })

        return True

    # 从时间轴移除卡牌
    def remove_from_timeline(self, card: Card):
        removed = False
        card_index_to_remove = -1

        # 在 card_queue 中查找卡牌
        for idx, card_info in enumerate(self.card_queue):
            if card_info['card'] == card:
                card_index_to_remove = idx + 1  # +1 因为索引从1开始
                removed = True
                break

        if not removed:
            return False

        # 从 timeline_queue 中移除该卡牌的占用
        for i in range(len(self.timeline_queue)):
            if self.timeline_queue[i] == card_index_to_remove:
                self.timeline_queue[i] = 0

        # 从 card_queue 中移除卡牌
        self.card_queue.pop(card_index_to_remove - 1)

        # 更新 timeline_queue 中其他卡牌的索引（索引大于被删除的需要-1）
        for i in range(len(self.timeline_queue)):
            if self.timeline_queue[i] > card_index_to_remove:
                self.timeline_queue[i] -= 1

        return True

    # 清空时间轴
    def clear_timeline(self):
        """
        清空整个时间轴和卡牌队列
        """
        self.timeline_queue = [0 for _ in range(self.timeline_length)]
        self.card_queue = []
        self.current_time = 0

    # 执行时间轴
    def execute_timeline(self, target=None):
        """
        在当前时间点执行到期的卡牌。
        :param target: 可选，覆盖时间轴默认 target 的目标对象
        """
        effective_target = target if target is not None else self.target
        for card_info in self.card_queue:
            card = card_info['card']
            end_time = card_info['end_time']
            # 检查是否在时间点
            if self.current_time == end_time:
                card.exec_spell(target=effective_target)

    # -------- 时间轴推进 --------
    # 推进时间轴
    def advance_timeline(self, target=None):
        """
        推进时间轴一个单位，并在新的时间点执行到期卡牌。
        :param target: 可选，覆盖时间轴默认 target 的目标对象
        :return: 当前时间点
        """
        self.current_time += 1
        self.execute_timeline(target=target)
        return self.current_time

    # -------- 时间轴查询 --------
    # 获取当前时间点
    def get_timeline(self):
        return self.current_time

    # 获取正在执行的卡牌
    def get_during_card(self):
        return self.get_events_at_time(self.current_time)

    # 获取整条时间轴所有卡牌
    def get_all_cards(self):
        return self.card_queue.copy()

    # 获取指定时间点的所有卡牌
    def get_events_at_time(self, time):
        if time < 0 or time >= self.timeline_length:
            return []

        events = []
        for card_info in self.card_queue:
            start_time = card_info['start_time']
            end_time = card_info['end_time']
            # 检查指定时间是否在卡牌的执行时间段内
            if start_time <= time < end_time:
                events.append(card_info['card'])
        return events

    # 获取指定时间点结束的卡牌
    def get_ending_cards_at_time(self, time):
        ending_cards = []
        for card_info in self.card_queue:
            if card_info['end_time'] == time:
                ending_cards.append(card_info['card'])
        return ending_cards

    # 获取时间轴的可视化表示
    def get_timeline_visual(self):
        visual = []
        for i, slot in enumerate(self.timeline_queue):
            if slot == 0:
                visual.append(f"[{i}:空]")
            else:
                card_info = self.card_queue[slot - 1]
                card_name = card_info['card'].card_name
                visual.append(f"[{i}:{card_name}]")
        return " ".join(visual)

    # 检查时间轴是否为空
    def is_empty(self):
        return len(self.card_queue) == 0

    # 获取时间轴剩余空间
    def get_available_slots(self):
        available = []
        start = None

        for i in range(self.timeline_length):
            if self.timeline_queue[i] == 0:
                if start is None:
                    start = i
            else:
                if start is not None:
                    available.append((start, i))
                    start = None

        # 如果最后一段是空闲的
        if start is not None:
            available.append((start, self.timeline_length))

        return available

    # 重置时间轴到指定时间
    def reset_to_time(self, time):
        if time < 0 or time >= self.timeline_length:
            return False
        self.current_time = time
        return True