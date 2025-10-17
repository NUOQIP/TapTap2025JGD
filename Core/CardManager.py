import json
from typing import Dict, List
from Core.Card import Card

class CardManager:
    """
    CardManager 负责加载卡牌样式并创建卡牌实例。
    """
    
    def __init__(self, style_file_path: str):
        """
        :param style_file_path: 指向 CardBaseStyle.json 文件的路径。
        """
        self.style_file_path = style_file_path
        self._card_styles: Dict[int, Dict] = self._load_styles()

    def _load_styles(self) -> Dict[int, Dict]:
        """
        从 JSON 文件中加载卡牌样式。
        :return: 一个以样式ID为键，样式数据为值的字典。
        """
        try:
            with open(self.style_file_path, 'r', encoding='utf-8') as f:
                data = json.load(f)
                styles = {item['id']: item for item in data.get('backpacks', [])}
                print(f"CardManager: Loaded {len(styles)} card styles.")
                return styles
        except FileNotFoundError:
            print(f"Error: Card style file not found at '{self.style_file_path}'")
            return {}
        except json.JSONDecodeError:
            print(f"Error: Failed to decode JSON from '{self.style_file_path}'")
            return {}

    def create_card(self, style_id: int) -> Card | None:
        """
        根据指定的样式ID创建一张卡牌。
        :param style_id: 卡牌样式ID。
        :return: 一个 Card 实例，如果样式ID无效则返回 None。
        """
        style_data = self._card_styles.get(style_id)
        if not style_data:
            print(f"Error: Card style with ID '{style_id}' not found.")
            return None
        
        # 过滤掉id为-1的示例卡牌
        if style_id == -1:
            print("Info: Skipping creation of example card (ID: -1).")
            return None

        return Card(style_id=style_id, style_data=style_data)

    def get_available_style_ids(self) -> List[int]:
        """
        获取所有可用的卡牌样式ID列表（不包括示例）。
        """
        return [style_id for style_id in self._card_styles.keys() if style_id != -1]
