from Core.CardManager import CardManager
from Core.SpellManager import SpellManager

def main():
    """
    这是一个演示如何使用 CardManager 和 SpellManager 的示例。
    """
    print("--- Initializing Managers ---")
    # 初始化管理器
    card_manager = CardManager(style_file_path="Core/CardBaseStyle.json")
    spell_manager = SpellManager()

    print("\n--- Available Spells ---")
    print(spell_manager.list_spells())

    print("\n--- Creating a Card ---")
    # 获取可用的卡牌样式ID
    available_styles = card_manager.get_available_style_ids()
    if not available_styles:
        print("No available card styles to create a card.")
        return

    # 创建一张基础卡牌 (ID=1)
    card_id = available_styles[0]
    my_card = card_manager.create_card(card_id)
    if not my_card:
        return
        
    print(f"Created: {my_card}")
    print(f"Card Description: {my_card.description}")
    print(f"Card Base Cost: {my_card.card_cost}")

    print("\n--- Adding Spells to the Card ---")
    # 获取一些法术
    spark_bolt = spell_manager.get_spell("Spark Bolt")
    damage_plus = spell_manager.get_spell("Damage Plus")
    double_spell = spell_manager.get_spell("Double Spell")

    # 将法术添加到卡牌上
    # 假设卡牌样式1 (九宫格) 的有效位置是 (1,1) 到 (3,3)
    my_card.add_spell(double_spell, (1, 1))
    my_card.add_spell(damage_plus, (1, 2))
    my_card.add_spell(spark_bolt, (2, 1))
    my_card.add_spell(spark_bolt, (2, 2))

    # 尝试添加到一个无效位置
    my_card.add_spell(spell_manager.get_spell("Spark Bolt"), (0, 0))

    print("\n--- Checking Card State ---")
    # 获取施法序列
    execution_sequence = my_card.get_execution_sequence()
    
    # 计算总费用
    total_cost = my_card.get_total_mana_cost()
    print(f"Total Mana Cost: {total_cost}")

if __name__ == "__main__":
    main()
