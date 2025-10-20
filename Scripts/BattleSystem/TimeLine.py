from ..CardSystem.Card import *


class Timeline:
    # -------- 时间轴属性 --------
    timeline_length = 0  # 时间轴长度
    timeline_queue = [0 for _ in range(timeline_length)]  # 时间轴队列
    card_queue = []  # 卡牌队列 {card, start_time, end_time}
    current_time = 0  # 当前时间点

    # 初始化时间轴
    def __init__(self, timeline_length=10):
        self.timeline_length = timeline_length
        self.timeline_queue = [0 for _ in range(timeline_length)]
        self.current_time = 0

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
    def execute_timeline(self):
        for card_info in self.card_queue:
            card = card_info['card']
            end_time = card_info['end_time']
            # 检查是否在时间点
            if self.current_time == end_time:
                card.exec_spell()

    # -------- 时间轴推进 --------
    # 推进时间轴
    def advance_timeline(self, delta_time):
        pass

    # 处理当前时间点的事件
    def process_current_events(self):
        pass

    # -------- 时间轴查询 --------
    # 获取时间轴
    def get_timeline(self):
        pass

    # 获取下一个事件
    def get_next_event(self):
        pass

    # 获取指定时间的所有事件
    def get_events_at_time(self, time):
        pass

    # -------- 放入重叠检测 --------
    # 检查时间轴重叠
    def check_overlap(self, event, time):
        pass

    # 解决时间轴重叠冲突
    def resolve_overlap(self, events):
        pass
