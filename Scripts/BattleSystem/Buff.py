class Buff:
    def __init__(self, name, buff_type, value, duration=-1):
        self.name = name # buff名称
        self.buff_type = buff_type # buff类型
        self.value = value # buff数值
        self.duration = duration # buff持续时间(-1永久buff)

    # 更新buff状态
    def update(self):
        if self.duration > 0:
            self.duration -= 1

    # 检查buff是否过期
    def is_expired(self):
        return self.duration == 0

    # 获取buff信息
    def __str__(self):
        if self.duration == -1:
            return f"{self.name}({self.buff_type}:{self.value})[永久]"
        return f"{self.name}({self.buff_type}:{self.value})[{self.duration}回合]"
