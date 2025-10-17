class CastingState:
    """
    表示单次施法动作的状态。
    这个状态会在一个施法块（由一个或多个法术组成）中传递和修改。
    """
    def __init__(self):
        """
        初始化一个干净的施法状态。
        """
        self.damage = 0         # 总伤害
        self.speed = 0          # 总速度
        self.lifetime = 0       # 总存在时间
        self.spread = 0         # 总散射
        self.multicast = 1      # 多重施法次数，默认为1
