from .Buff import *

class Unit:
    def __init__(self, name, max_hp, hp=None, shield=0):
        self.name = name
        self.max_hp = max_hp
        self.hp = hp if hp is not None else max_hp
        self.shield = shield
        self.buffs = []  # buff对象列表

    # 承受伤害,优先扣护盾再扣血
    def take_damage(self, amount):
        if amount <= 0:
            return 0
        
        actual_damage = 0
        
        # 先扣护盾
        if self.shield > 0:
            if self.shield >= amount:
                self.shield -= amount
                return 0  # 护盾完全吸收伤害
            else:
                # 护盾不足以吸收所有伤害
                amount -= self.shield
                self.shield = 0
        
        # 再扣血
        if amount > 0:
            actual_damage = min(amount, self.hp)
            self.hp -= actual_damage
            self.hp = max(0, self.hp)  # 确保不会是负数
        
        return actual_damage

    # 增加护盾
    def add_shield(self, amount):
        if amount > 0:
            self.shield += amount

    # 添加buff
    def add_buff(self, buff: Buff):
        # 检查是否已有相同类型的buff（可选：叠加或替换）
        self.buffs.append(buff)

    # 移除buff
    def remove_buff(self, buff: Buff):
        if buff in self.buffs:
            self.buffs.remove(buff)

    # 判断是否拥有某类buff
    def has_buff(self, buff_type):
        for buff in self.buffs:
            if buff.buff_type == buff_type:
                return True
        return False

    # 回合/时间推进时更新buff状态
    def update_buffs(self):
        # 更新所有buff
        for buff in self.buffs:
            buff.update()
        
        # 移除过期的buff
        self.buffs = [buff for buff in self.buffs if not buff.is_expired()]

    # 判断是否存活
    def is_alive(self):
        return self.hp > 0

    # 获取当前状态（血量、护盾、buff等）
    def get_status(self):
        return {
            'name': self.name,
            'hp': self.hp,
            'max_hp': self.max_hp,
            'shield': self.shield,
            'is_alive': self.is_alive(),
            'buffs': [str(buff) for buff in self.buffs]
        }
    
    # 恢复生命值
    def heal(self, amount):
        if amount <= 0:
            return 0
        
        old_hp = self.hp
        self.hp = min(self.hp + amount, self.max_hp)
        return self.hp - old_hp
    
    # 获取所有指定类型的buff
    def get_buffs_by_type(self, buff_type):
        return [buff for buff in self.buffs if buff.buff_type == buff_type]
    
    # 清除所有buff
    def clear_buffs(self):
        self.buffs = []
    
    def __str__(self):
        return f"{self.name} [HP: {self.hp}/{self.max_hp}, 护盾: {self.shield}, Buffs: {len(self.buffs)}]"
