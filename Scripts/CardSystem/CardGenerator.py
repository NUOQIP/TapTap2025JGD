import json
import os
import random
from .Card import Card
from .Spell import Spell, SpellType, SpellShape

# 生成随机卡牌
class CardGenerator:
    EXEC_PATH_FILE = os.path.join(os.path.dirname(__file__), 'ExecPaths', 'exec_paths.json')

    # 数值大小分布（格数，不是数值本身），用于确定执行路径长度
    VALUE_SIZE_WEIGHTS = [(1, 0.5), (2, 0.3), (3, 0.2)]

    def __init__(self, rng: random.Random | None = None):
        self.rng = rng or random.Random()

    # 根据权重选择数值词条大小
    def _choose_value_size(self):
        r = self.rng.random()
        acc = 0.0
        for size, w in self.VALUE_SIZE_WEIGHTS:
            acc += w
            if r <= acc:
                return size
        return self.VALUE_SIZE_WEIGHTS[-1][0]

    # 加载执行路径
    def _load_exec_paths(self):
        with open(self.EXEC_PATH_FILE, 'r', encoding='utf-8') as f:
            return json.load(f)

    # 根据数值词条大小选择执行路径
    def _choose_exec_path(self, size: int):
        # 映射：1 -> 3格路径, 2 -> 4格路径, 3 -> 5格路径
        length_map = {1: '3', 2: '4', 3: '5'}
        exec_paths = self._load_exec_paths()
        paths = exec_paths.get(length_map[size], [])
        if not paths:
            raise ValueError(f"未找到可用的执行路径: size={size}")
        return self.rng.choice(paths)

    # 放置数值词条
    def _place_value_spell(self, card: Card, value: int, size: int) -> bool:
        # 选择形状：1->small_rect, 2->line_2, 3->line_3
        shape_map = {1: SpellShape.small_rect, 2: SpellShape.line_2, 3: SpellShape.line_3}
        shape = shape_map.get(size, SpellShape.small_rect)
        number_spell = Spell(
            spell_id=-1,
            spell_name="数值",
            spell_type=SpellType.number,
            spell_shape=shape,
            spell_value=value,
            spell_rare=0,
            spell_desc="数值X",
            spell_trigger=False,
            from_dict=True
        )
        # 扫描九宫格 (以卡牌默认 5x5 区域且中间 3x3 激活为参考，此处按 Card.backpack_active 来)
        rows = len(card.backpack_active)
        cols = len(card.backpack_active[0])
        for x in range(rows):
            for y in range(cols):
                if card.append_spell_location(number_spell, (x, y)):
                    return True
        return False

    # 放置随机法术
    def _place_random_spells(self, card: Card, count_min=0, count_max=3):
        # 随机生成若干 damage/draw 等触发型法术（spell_id>0）
        # 选用部分固定ID（Spells/spells.json: 1/2/3）
        available_ids = [1, 2, 3]
        rows = len(card.backpack_active)
        cols = len(card.backpack_active[0])
        n = self.rng.randint(count_min, count_max)
        for _ in range(n):
            sid = self.rng.choice(available_ids)
            spell = Spell(spell_id=sid)
            # 尝试若干次随机位置+随机旋转
            rotations = [0, 90, 180, 270]
            placed = False
            for _try in range(30):
                x = self.rng.randrange(rows)
                y = self.rng.randrange(cols)
                rot = self.rng.choice(rotations)
                if card.append_spell_location(spell, (x, y), rotation=rot):
                    placed = True
                    break
            # 放不下就跳过

    def _apply_exec_path(self, card: Card, path_coords):
        # 直接覆盖卡牌的执行路径
        card.backpack_exec = path_coords

    def generate_card(self, card_id_start=1000, name_prefix="生成卡") -> Card:
        # 随机 X 值（这里取 5~15 范围，可按需要替换）
        value = self.rng.randint(5, 15)
        # 按权重选择数值词条大小（1/2/3）
        size = self._choose_value_size()
        # 构造卡牌
        card = Card(card_id=card_id_start, card_name=f"{name_prefix}{card_id_start}", value=value)
        # 重新设置数值词条：卡牌构造时已放置一个小矩形数值词条，为保证符合 size，我们可以先移除再重新放置
        # 简化：直接再次放置一个符合形状的数值词条，若放置失败则保留原始
        placed_ok = self._place_value_spell(card, value, size)
        if not placed_ok:
            # 放不下就继续用默认的小矩形
            pass
        # 设置执行路径
        path_coords = self._choose_exec_path(size)
        self._apply_exec_path(card, path_coords)
        # 随机附加词条
        self._place_random_spells(card)
        return card


def generate_cards(batch=1, seed=None):
    rng = random.Random(seed)
    gen = CardGenerator(rng)
    return [gen.generate_card(card_id_start=1000+i) for i in range(batch)]
