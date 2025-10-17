from .casting_state import CastingState

class Wand:
    """
    法杖类，负责管理法术序列、施法逻辑和冷却时间。
    （无蓝耗版本）
    """
    def __init__(self, name, capacity, recharge_time, cast_delay):
        """
        初始化一个法杖。

        :param name: 法杖名称。
        :param capacity: 法术容量。
        :param recharge_time: 充能时间（法术序列结束后）。
        :param cast_delay: 施法延迟（施法块之间）。
        """
        self.name = name
        self.capacity = capacity
        self.spells = []
        self.recharge_time = recharge_time
        self.cast_delay = cast_delay

        self._spell_index = 0
        self._recharge_timer = 0.0
        self._cast_delay_timer = 0.0
        
        # 用于处理一个施法块中所有法术的临时状态
        self._current_state = None

    def add_spell(self, spell):
        """向法杖中添加一个法术。"""
        if len(self.spells) < self.capacity:
            self.spells.append(spell)
            print(f"已将 '{spell.name}' 添加到法杖 '{self.name}'。")
            return True
        print(f"法杖 '{self.name}' 已满，无法添加 '{spell.name}'。")
        return False

    def update(self, delta_time):
        """每帧更新法杖的状态，主要是冷却计时器。"""
        if self._recharge_timer > 0:
            self._recharge_timer -= delta_time
        if self._cast_delay_timer > 0:
            self._cast_delay_timer -= delta_time

    def cast(self):
        """
        执行一次施法动作。
        这会处理一个“施法块”，其大小由多重施法等效果决定。
        """
        if not self.spells:
            print(f"法杖 '{self.name}' 中没有法术。")
            return

        if self._recharge_timer > 0 or self._cast_delay_timer > 0:
            # 法杖正在冷却中
            return

        print(f"--- '{self.name}' 开始施法 ---")
        
        # 为这个施法块创建一个新的状态
        self._current_state = CastingState()
        
        # 从当前法术索引开始处理
        self._process_spell_block()

    def _process_spell_block(self):
        """
        处理一个施法块。会递归或迭代地处理法术，直到没有多重施法次数。
        """
        if self._current_state.multicast <= 0 or self._spell_index >= len(self.spells):
            # 如果没有多重施法次数了，或者法术序列已经走完
            self._finalize_cast()
            return

        # 消耗一次多重施法，并获取下一个法术
        self._current_state.multicast -= 1
        spell_to_cast = self.spells[self._spell_index]
        self._spell_index += 1
        
        # 执行法术的cast方法，这可能会修改施法状态（例如，增加多重施法）
        spell_to_cast.cast(self, self._current_state)
        
        # 递归处理施法块中的下一个法术
        self._process_spell_block()

    def _finalize_cast(self):
        """
        在一个施法块处理完毕后，执行最终的发射动作并设置冷却。
        """
        state = self._current_state
        print(f"最终施法状态: 伤害={state.damage}, 速度={state.speed}, 散射={state.spread}")

        # 在这里，你可以实现真正的投射物发射逻辑
        if state.damage > 0 or state.speed > 0:
             print(f"发射一个投射物: 伤害={state.damage}, 速度={state.speed}, 存在时间={state.lifetime}, 散射={state.spread}")
        else:
             print("这是一个空的施法块，没有投射物被发射。")

        # 清理当前状态并设置冷却
        self._current_state = None
        if self._spell_index >= len(self.spells):
            # 法术序列走完，进入长冷却
            self._spell_index = 0
            self._recharge_timer = self.recharge_time
            print(f"--- 法杖需要充能 ({self.recharge_time}s) ---")
        else:
            # 否则，进入短冷却
            self._cast_delay_timer = self.cast_delay
            print(f"--- 施法延迟 ({self.cast_delay}s) ---")

    # ==================================================================
    # 以下是暴露给 Lua 的 API
    # ==================================================================

    def modify_multicast(self, amount):
        """【Lua API】修改当前施法块的多重施法次数。"""
        if self._current_state:
            self._current_state.multicast += amount
            print(f"  - (Python API) 多重施法次数修改: {amount} -> {self._current_state.multicast}")

    def apply_modifier_to_state(self, spell_properties):
        """【Lua API】将一个法术（通常是修正法术）的属性累加到当前的施法状态上。"""
        if self._current_state:
            state = self._current_state
            state.damage += spell_properties.get('damage', 0)
            state.speed += spell_properties.get('speed', 0)
            state.lifetime += spell_properties.get('lifetime', 0)
            state.spread += spell_properties.get('spread', 0)
            print(f"  - (Python API) 施法状态更新: 伤害={state.damage}, 速度={state.speed}")

    def reset_spell_index(self):
        """【Lua API】将法术索引重置到开头（例如“每次都施法”修正）。"""
        self._spell_index = 0
        print("  - (Python API) 法术序列已重置。")
