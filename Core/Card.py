import json
from typing import List, Tuple, Dict
from Core.Spell import Spell

class Card:
    """
    Card 类代表一张可承载法术的卡牌，类似于 Noita 中的法杖或背包乱斗中的背包。
    它有自己的布局、费用，并能管理放置于其上的法术。
    """
    
    def __init__(self, style_id: int, style_data: dict):
        """
        初始化一张卡牌。
        :param style_id: 卡牌样式ID, 对应 CardBaseStyle.json 中的 id。
        :param style_data: 从 CardBaseStyle.json 加载的样式数据。
        """
        self.id = style_id
        self.description = style_data.get("description", "")
        
        # container_shape 定义了卡牌有效的格子坐标
        self.container_shape: List[Tuple[int, int]] = [tuple(pos) for pos in style_data.get("container", [])]
        
        # container 用于存储放置在格子里的 Spell 对象，使用 (row, col) 作为键
        self.container: Dict[Tuple[int, int], Spell] = {}
        
        self.card_cost = style_data.get("cost", 0)  # 卡牌自身的基础费用

    def __repr__(self):
        return f"Card(ID:{self.id}, Shape:{len(self.container_shape)} slots)"

    def add_spell(self, spell: Spell, position: Tuple[int, int]) -> bool:
        """
        向卡牌的指定位置添加一个法术。
        :param spell: 要添加的 Spell 对象。
        :param position: 目标位置 (row, col)。
        :return: 如果成功添加则返回 True，否则返回 False。
        """
        if position not in self.container_shape:
            print(f"Error: Position {position} is not a valid slot on this card.")
            return False
        if position in self.container:
            print(f"Error: Position {position} is already occupied by {self.container[position]}.")
            return False
            
        self.container[position] = spell
        spell.on_add_to_card(self, position)
        return True

    def remove_spell(self, position: Tuple[int, int]) -> Spell | None:
        """
        从卡牌的指定位置移除一个法术。
        :param position: 法术所在的位置 (row, col)。
        :return: 如果成功移除，返回被移除的 Spell 对象，否则返回 None。
        """
        if position not in self.container:
            print(f"Error: No spell at position {position}.")
            return None
        
        spell = self.container.pop(position)
        spell.on_remove_from_card(self)
        return spell

    def get_execution_sequence(self) -> List[Spell]:
        """
        根据卡牌内部的规则（例如，从上到下，从左到右）确定法术的执行顺序。
        这里我们使用一个简单的排序规则。
        :return: 按执行顺序排列的 Spell 对象列表。
        """
        # 按行、然后按列排序
        sorted_positions = sorted(self.container.keys(), key=lambda pos: (pos[0], pos[1]))
        
        exec_sequence = [self.container[pos] for pos in sorted_positions]
        print(f"Execution sequence for {self}: {exec_sequence}")
        return exec_sequence

    def get_total_mana_cost(self) -> int:
        """
        计算并返回所有放置在卡牌上的法术的总法力消耗。
        :return: 总法力消耗。
        """
        total_cost = self.card_cost
        for spell in self.container.values():
            total_cost += spell.mana_cost
        return total_cost
