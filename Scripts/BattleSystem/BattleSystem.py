from .TimeLine import Timeline
from .Unit import Unit
from enum import Enum

# 战斗状态
class BattleState(Enum):
    NOT_STARTED = 0  # 未开始
    IN_PROGRESS = 1  # 进行中
    PLAYER_WIN = 2  # 玩家胜利
    PLAYER_LOSE = 3  # 玩家失败
    DRAW = 4  # 平局


class BattleSystem:
    # -------- 战斗系统属性 --------
    
    def __init__(self, player: Unit, enemy: Unit, timeline_length=10, max_turns=99):
        self.player = player  # 玩家单位
        self.enemy = enemy  # 敌人单位
        self.battle_state = BattleState.NOT_STARTED  # 战斗状态
        self.current_turn = 0  # 当前回合数
        self.max_turns = max_turns  # 最大回合数
        self.timeline_length = timeline_length  # 时间轴长度
        self.timeline = None  # 当前时间轴
        self.battle_log = []  # 战斗日志
        self.on_battle_end_callbacks = []  # 战斗结束回调列表
    
    # -------- 战斗流程管理 --------
    # 开始战斗
    def start_battle(self):
        self.battle_state = BattleState.IN_PROGRESS
        self.current_turn = 1
        self.battle_log = []
        self.log_message(f"=== 战斗开始 ===")
        self.log_message(f"玩家: {self.player.name} (HP: {self.player.hp}/{self.player.max_hp})")
        self.log_message(f"敌人: {self.enemy.name} (HP: {self.enemy.hp}/{self.enemy.max_hp})")
        # 开始第一回合
        self.start_turn()
    
    # 结束战斗
    def end_battle(self, result: BattleState):
        self.battle_state = result
        
        if result == BattleState.PLAYER_WIN:
            self.log_message(f"\n=== 战斗胜利! ===")
        elif result == BattleState.PLAYER_LOSE:
            self.log_message(f"\n=== 战斗失败! ===")
        elif result == BattleState.DRAW:
            self.log_message(f"\n=== 平局! ===")
        
        self.log_message(f"总回合数: {self.current_turn}")
        
        # 触发战斗结束回调
        for callback in self.on_battle_end_callbacks:
            callback(result)
    
    # 检查战斗是否结束
    def check_battle_end(self):
        player_alive = self.player.is_alive()
        enemy_alive = self.enemy.is_alive()
        
        # 双方都死亡 - 平局
        if not player_alive and not enemy_alive:
            self.end_battle(BattleState.DRAW)
            return True
        
        # 玩家死亡 - 失败
        if not player_alive:
            self.end_battle(BattleState.PLAYER_LOSE)
            return True
        
        # 敌人死亡 - 胜利
        if not enemy_alive:
            self.end_battle(BattleState.PLAYER_WIN)
            return True
        
        # 超过最大回合数 - 平局
        if self.current_turn > self.max_turns:
            self.log_message(f"达到最大回合数 ({self.max_turns})，战斗结束")
            self.end_battle(BattleState.DRAW)
            return True
        
        return False
    
    # -------- 回合系统 --------
    # 开始回合
    def start_turn(self):
        self.log_message(f"\n--- 第 {self.current_turn} 回合开始 ---")
        
        # 重置并创建新的时间轴
        self.reset_timeline()
        
        # 触发回合开始事件
        self.trigger_turn_start()
        
        # 更新双方buff状态
        self.player.update_buffs()
        self.enemy.update_buffs()
        
        self.log_message(f"玩家状态: HP {self.player.hp}/{self.player.max_hp}, 护盾 {self.player.shield}")
        self.log_message(f"敌人状态: HP {self.enemy.hp}/{self.enemy.max_hp}, 护盾 {self.enemy.shield}")
    
    # 结束回合
    def end_turn(self):
        self.log_message(f"--- 第 {self.current_turn} 回合结束 ---")
        
        # 触发回合结束事件
        self.trigger_turn_end()
        
        # 检查战斗是否结束
        if self.check_battle_end():
            return
        
        # 进入下一回合
        self.next_turn()
    
    # 进入下一回合
    def next_turn(self):
        self.current_turn += 1
        self.start_turn()
    
    # -------- 回合数管理 --------
    # 获取当前回合数
    def get_current_turn(self):
        return self.current_turn
    
    # 回合数+1
    def increment_turn(self):
        self.current_turn += 1
    
    # -------- 回合行动 --------
    # 内部通用：放置卡牌到时间轴
    def _place_card(self, actor_name: str, card, time):
        if self.timeline is None:
            self.log_message("错误: 时间轴未初始化")
            return False

        success = self.timeline.add_card_to_timeline(card, time)
        if success:
            self.log_message(f"{actor_name}放置卡牌 [{card.card_name}] 到时间点 {time}")
        else:
            self.log_message(f"{actor_name}无法放置卡牌 [{card.card_name}] 到时间点 {time} (冲突或越界)")
        return success

    # 玩家行动 - 放置卡牌到时间轴
    def player_action(self, card, time):
        return self._place_card("玩家", card, time)

    # 敌人行动 - 放置卡牌到时间轴
    def enemy_action(self, card, time):
        return self._place_card("敌人", card, time)
    
    # -------- 启动回合 --------
    # 触发回合开始事件
    def trigger_turn_start(self):
        pass
    
    # -------- 结束回合 --------
    # 触发回合结束事件
    def trigger_turn_end(self):
        pass
    
    # -------- 重置时间轴 --------
    # 重置时间轴
    def reset_timeline(self):
        self.timeline = Timeline(self.timeline_length)
        self.log_message(f"时间轴已重置 (长度: {self.timeline_length})")
    
    # -------- 执行时间轴 --------
    # 执行整个时间轴
    def execute_timeline(self):
        if self.timeline is None:
            self.log_message("错误: 时间轴未初始化")
            return
        
        self.log_message("\n>> 开始执行时间轴 <<")
        
        # 推进时间轴直到结束
        while self.timeline.current_time < self.timeline.timeline_length:
            self.timeline.advance_timeline()
        
        self.log_message("\n>> 时间轴执行完毕 <<")
        
        # 时间轴结束后，结束回合
        self.end_turn()
    
    # -------- 基础参数 --------
    # 获取战斗基础参数
    def get_battle_params(self):
        return {
            'current_turn': self.current_turn,
            'max_turns': self.max_turns,
            'timeline_length': self.timeline_length,
            'battle_state': self.battle_state,
            'player_hp': self.player.hp,
            'player_max_hp': self.player.max_hp,
            'enemy_hp': self.enemy.hp,
            'enemy_max_hp': self.enemy.max_hp
        }
    
    # 设置战斗基础参数
    def set_battle_params(self, **kwargs):
        if 'max_turns' in kwargs:
            self.max_turns = kwargs['max_turns']
        if 'timeline_length' in kwargs:
            self.timeline_length = kwargs['timeline_length']
    
    # -------- 辅助功能 --------
    # 记录战斗日志
    def log_message(self, message):
        self.battle_log.append(message)
        print(message)  # 同时打印到控制台
    
    # 获取战斗日志
    def get_battle_log(self):
        return self.battle_log.copy()
    
    # 注册战斗结束回调
    def register_battle_end_callback(self, callback):
        self.on_battle_end_callbacks.append(callback)

