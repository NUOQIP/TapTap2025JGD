from ..CardSystem.Card import *


class Timeline:
    # -------- 时间轴属性 --------
    timeline_length = 0  # 时间轴长度
    timeline_queue = [0 for i in range(timeline_length)]  # 时间轴队列
    current_time = 0  # 当前时间点

    # 初始化时间轴
    def __init__(self, timeline_length=10):
        self.timeline_length = timeline_length

    # -------- 卡牌放置检测 --------
    # 添加卡牌到时间轴
    def add_card_to_timeline(self, card: Card, time):
        # 冲突检测
        time_during = card.get_exec_spell_count()

        pass

    # 从时间轴移除卡牌
    def remove_from_timeline(self, card: Card):
        pass

    # 清空时间轴
    def clear_timeline(self):
        pass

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
