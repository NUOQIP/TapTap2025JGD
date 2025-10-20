class Unit:
    def __init__(self, name, max_hp, hp=None, shield=0):
        self.name = name
        self.max_hp = max_hp
        self.hp = hp if hp is not None else max_hp
        self.shield = shield
        self.buffs = []  # buff对象列表
        self.debuffs = []  # 可选：debuff对象列表

    # 承受伤害,优先扣护盾再扣血
    def take_damage(self, amount):
        pass

    # 增加护盾
    def add_shield(self, amount):
        pass

    # 添加buff
    def add_buff(self, buff):
        pass

    # 移除buff
    def remove_buff(self, buff):
        pass

    # 判断是否拥有某类buff
    def has_buff(self, buff_type):
        pass

    # 回合/时间推进时更新buff状态
    def update_buffs(self):
        pass

    # 判断是否存活
    def is_alive(self):
        pass

    # 获取当前状态（血量、护盾、buff等）
    def get_status(self):
        pass
