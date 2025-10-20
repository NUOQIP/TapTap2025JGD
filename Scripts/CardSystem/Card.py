import Spell


class Card:
    # -------- 卡牌属性 --------
    card_id = -1  # 卡牌编号
    card_name = "默认卡牌名称"  # 卡牌名称
    card_value = 0  # 卡牌数值
    backpack_content = []  # 卡牌背包(内容)[Spell,占用格,旋转角度]
    backpack_active = [  # 卡牌背包(激活)[0:无,1:空闲,2:占用]
        [0, 0, 0, 0, 0],
        [0, 1, 1, 1, 0],
        [0, 1, 1, 1, 0],
        [0, 1, 1, 1, 0],
        [0, 0, 0, 0, 0]
    ]
    backpack_content_id = [  # 卡牌背包(对应格词条ID)
        [-1, -1, -1, -1, -1],
        [-1, -1, -1, -1, -1],
        [-1, -1, -1, -1, -1],
        [-1, -1, -1, -1, -1],
        [-1, -1, -1, -1, -1]
    ]
    backpack_exec = [  # 卡牌背包(执行)
        [1, 1], [1, 2], [1, 3]
    ]

    # -------- 卡牌方法 --------

    # 旋转坐标辅助方法
    @staticmethod
    def _rotate_coords(coords, angle):
        if angle == 0:
            return coords
        elif angle == 90:
            return [(-y, x) for x, y in coords]
        elif angle == 180:
            return [(-x, -y) for x, y in coords]
        elif angle == 270:
            return [(y, -x) for x, y in coords]
        else:
            raise ValueError("只支持0/90/180/270度旋转")

    # 规范化坐标辅助方法
    @staticmethod
    def _normalize_coords(coords):
        min_x = min(x for x, y in coords)
        min_y = min(y for x, y in coords)
        return [(x - min_x, y - min_y) for x, y in coords]

    # 执行法术
    def exec_spell(self):
        self.card_value = self.get_card_value()  # 重置卡片数值
        # 执行非触发法术 (排除触发法术 排除重复法术)
        executed_ids = set()
        for item in self.backpack_content:
            spell = item[0]
            # 跳过触发法术与数值法术
            if spell['spell_trigger'] or spell['spell_type'] == Spell.SpellType.number:
                continue
            sid = spell['spell_id']
            if sid in executed_ids:
                continue
            executed_ids.add(sid)
            spell.execute(target=self)

        # 执行触发法术（仅限执行路径上的法术）
        exec_spell_list = self.get_exec_spell_list()
        for spell in exec_spell_list:
            if spell['spell_trigger']:
                spell.execute(target=self)

    # 获取卡牌数值(读取唯一的 number 法术值)
    def get_card_value(self):
        for item in self.backpack_content:
            spell = item[0]
            if spell['spell_type'] == Spell.SpellType.number:
                return spell['spell_value']
        return 0

    # 获取法术占用的规范化坐标
    def _get_spell_normalized_coords(self, spell, rotation):
        shape_coords = spell.get_shape_coords()
        rotated_coords = self._rotate_coords(shape_coords, rotation)
        return self._normalize_coords(rotated_coords)

    # 实例化含数值放置
    def __init__(self, card_id, card_name, value=5, value_location=(1, 1)):
        self.card_id = card_id
        self.card_name = card_name

        # 实例化数值法术（使用本地参数，不从 JSON 读取）
        spell = Spell.Spell(
            spell_id=-1,  # 负数避免 read_spell 触发
            spell_name="数值",
            spell_type=Spell.SpellType.number,
            spell_shape=Spell.SpellShape.small_rect,
            spell_value=value,
            spell_rare=0,
            spell_desc="数值X",
            spell_trigger=False,
            from_dict=True
        )
        self.append_spell_location(spell, value_location)
        self.card_value = spell['spell_value']

    # 放置法术词条
    def append_spell_location(self, spell, location, rotation=0):
        # 获取规范化坐标
        norm_coords = self._get_spell_normalized_coords(spell, rotation)

        rows = len(self.backpack_active)
        cols = len(self.backpack_active[0])

        # 检查所有格子是否可用
        for dx, dy in norm_coords:
            x = location[0] + dx
            y = location[1] + dy
            if x < 0 or x >= rows or y < 0 or y >= cols:
                return False  # 越界
            if not isinstance(self.backpack_active[x][y], int) or self.backpack_active[x][y] != 1:
                return False  # 非空闲格或已被占用

        # 获取当前词条的索引（即将添加的索引）
        spell_index = len(self.backpack_content)

        # 放置法术
        for dx, dy in norm_coords:
            x = location[0] + dx
            y = location[1] + dy
            self.backpack_active[x][y] = 2  # 标记为占用
            self.backpack_content_id[x][y] = spell_index  # 记录词条ID

        self.backpack_content.append([spell, location, rotation])
        return True

    # 移出法术词条
    def remove_spell_location(self, location):
        row, col = location[0], location[1]

        # 检查坐标是否合法
        if row < 0 or row >= len(self.backpack_content_id) or col < 0 or col >= len(self.backpack_content_id[0]):
            return False  # 坐标越界

        # 获取该位置的法术ID
        spell_id = self.backpack_content_id[row][col]

        # 检查该位置是否有法术
        if spell_id < 0 or spell_id >= len(self.backpack_content):
            return False  # 该位置没有法术

        # 获取法术信息
        spell_info = self.backpack_content[spell_id]
        spell = spell_info[0]
        spell_location = spell_info[1]
        rotation = spell_info[2]

        # 获取规范化坐标
        norm_coords = self._get_spell_normalized_coords(spell, rotation)

        # 清除该法术占用的所有格子
        for dx, dy in norm_coords:
            x = spell_location[0] + dx
            y = spell_location[1] + dy
            if 0 <= x < len(self.backpack_active) and 0 <= y < len(self.backpack_active[0]):
                self.backpack_active[x][y] = 1  # 恢复为空闲
                self.backpack_content_id[x][y] = -1  # 清除词条ID

        # 从backpack_content中移除该法术
        self.backpack_content.pop(spell_id)

        # 更新所有后续法术的ID（因为删除后索引会变化）
        for row_idx in range(len(self.backpack_content_id)):
            for col_idx in range(len(self.backpack_content_id[0])):
                current_id = self.backpack_content_id[row_idx][col_idx]
                # 如果ID大于被删除的spell_id，需要减1
                if current_id > spell_id:
                    self.backpack_content_id[row_idx][col_idx] = current_id - 1

        return True

    # 统计执行法术数量 (作为施法时间)
    def get_exec_spell_count(self):
        return len(self.get_exec_spell_list())

    # 获取执行法术列表
    def get_exec_spell_list(self):
        exec_spell_list = []
        visited_spell_ids = set()  # 用于去重，记录已访问的法术ID

        # 遍历执行路径占用
        for position in self.backpack_exec:
            row, col = position[0], position[1]

            # 检查坐标是否合法
            if 0 <= row < len(self.backpack_content_id) and 0 <= col < len(self.backpack_content_id[0]):
                spell_id = self.backpack_content_id[row][col]

                # 检查该格子是否有法术(ID >= 0), 且未被访问过, 且可触发
                if (
                    spell_id >= 0
                    and spell_id not in visited_spell_ids
                    and self.backpack_content[spell_id][0]['spell_trigger']
                ):
                    visited_spell_ids.add(spell_id)
                    # 将法术添加到执行列表
                    if spell_id < len(self.backpack_content):
                        exec_spell_list.append(self.backpack_content[spell_id][0])  # [0]是spell对象

        return exec_spell_list

    # 获取卡牌数值(从backpack_content中获取number法术)
    def get_card_value(self):
        for item in self.backpack_content:
            spell = item[0]
            if spell['spell_type'] == Spell.SpellType.number:
                return spell['spell_value']
        return 0

    # 法术合法性检查(背包内有且只能有一个number法术)
    def check_spell(self):
        number_spell_count = 0
        for item in self.backpack_content:
            spell = item[0]
            if spell['spell_type'] == Spell.SpellType.number:
                number_spell_count += 1
        return number_spell_count == 1
