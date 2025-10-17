from typing import Dict
from Core.Spell import Spell

class SpellManager:
    """
    SpellManager 负责管理游戏中的所有法术原型。
    它加载法术定义，并提供一个接口来获取法术实例。
    """
    
    def __init__(self):
        self._spells: Dict[str, Spell] = {}
        self._load_spells()

    def _load_spells(self):
        """
        加载所有法术。目前是硬编码，未来可以改为从文件加载。
        """
        # 基础投射物
        spark_bolt = Spell(name="Spark Bolt", mana_cost=5, description="A simple, fast-moving projectile.")
        
        # 修改器
        damage_plus = Spell(name="Damage Plus", mana_cost=10, description="Increases the damage of projectiles cast after it.")
        
        # 多重施法
        double_spell = Spell(name="Double Spell", mana_cost=15, description="Casts the next two spells simultaneously.")
        triple_cast = Spell(name="Triple Cast", mana_cost=25, description="Casts the next three spells simultaneously.")

        self.register_spell(spark_bolt)
        self.register_spell(damage_plus)
        self.register_spell(double_spell)
        self.register_spell(triple_cast)
        
        print("SpellManager: Loaded spells.")

    def register_spell(self, spell: Spell):
        """
        注册一个法术原型。
        """
        if spell.name in self._spells:
            print(f"Warning: Spell '{spell.name}' is already registered. Overwriting.")
        self._spells[spell.name] = spell

    def get_spell(self, name: str) -> Spell | None:
        """
        根据名称获取一个法术的实例。
        返回一个副本以确保每个法术实例都是独立的。
        :param name: 法术名称。
        :return: Spell 类的实例，如果找不到则返回 None。
        """
        spell_prototype = self._spells.get(name)
        if spell_prototype:
            # 创建一个新实例，而不是返回引用，以确保每个法术的状态独立
            return Spell(name=spell_prototype.name, mana_cost=spell_prototype.mana_cost, description=spell_prototype.description)
        
        print(f"Error: Spell '{name}' not found.")
        return None

    def list_spells(self):
        """
        列出所有可用的法术名称。
        """
        return list(self._spells.keys())

