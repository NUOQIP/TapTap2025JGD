from Spell import Spell, SpellType, SpellShape


# 法术效果基类
class SpellEffect(Spell):
    def __init__(self, spell_id=-1, spell_name="默认", spell_type=SpellType.damage, spell_shape=SpellShape.small_rect,
                 spell_value=0):
        super().__init__(spell_id, spell_name, spell_type, spell_shape, spell_value)

    # 执行法术效果
    def execute(self, target=None):
        raise NotImplementedError("法术子类必须实现execute方法")


# 数值型法术
class NumberSpell(SpellEffect):
    def __init__(self, spell_id=-1, spell_name="数值", spell_shape=SpellShape.small_rect, spell_value=0):
        super().__init__(spell_id, spell_name, SpellType.number, spell_shape, spell_value)

    def execute(self, target=None):
        return self.spell_value


# 伤害型法术
class DamageSpell(SpellEffect):
    def __init__(self, spell_id=-1, spell_name="伤害", spell_shape=SpellShape.small_rect, spell_value=0):
        super().__init__(spell_id, spell_name, SpellType.damage, spell_shape, spell_value)

    def execute(self, target=None):
        if target is not None:
            return {"type": "damage", "value": self.spell_value, "target": target}
        return {"type": "damage", "value": self.spell_value}


# 抽牌型法术
class DrawSpell(SpellEffect):
    def __init__(self, spell_id=-1, spell_name="抽牌", spell_shape=SpellShape.small_rect, spell_value=1):
        super().__init__(spell_id, spell_name, SpellType.draw, spell_shape, spell_value)

    def execute(self, target=None):
        return {"type": "draw", "value": self.spell_value}


# 弃牌型法术
class DiscardSpell(SpellEffect):
    def __init__(self, spell_id=-1, spell_name="弃牌", spell_shape=SpellShape.small_rect, spell_value=1):
        super().__init__(spell_id, spell_name, SpellType.discard, spell_shape, spell_value)

    def execute(self, target=None):
        return {"type": "discard", "value": self.spell_value}


# 效果型法术(Buff)
class BuffSpell(SpellEffect):
    buff_duration = 1  # 效果持续回合数
    buff_effect = "default"  # 效果类型

    def __init__(self, spell_id=-1, spell_name="效果", spell_shape=SpellShape.small_rect, spell_value=0,
                 buff_duration=1, buff_effect="default"):
        super().__init__(spell_id, spell_name, SpellType.buff, spell_shape, spell_value)
        self.buff_duration = buff_duration
        self.buff_effect = buff_effect

    def execute(self, target=None):
        return {
            "type": "buff",
            "value": self.spell_value,
            "duration": self.buff_duration,
            "effect": self.buff_effect,
            "target": target
        }


# 多重型法术
class MultiSpell(SpellEffect):
    spell_list = []  # 包含的法术列表

    def __init__(self, spell_id=-1, spell_name="多重", spell_shape=SpellShape.small_rect, spell_value=0,
                 spell_list=None):
        super().__init__(spell_id, spell_name, SpellType.muti, spell_shape, spell_value)
        self.spell_list = spell_list if spell_list is not None else []

    def execute(self, target=None):
        results = []
        for spell in self.spell_list:
            if isinstance(spell, SpellEffect):
                results.append(spell.execute(target))
        return {"type": "multi", "results": results}


# 被动型法术
class PassiveSpell(SpellEffect):
    trigger_condition = "default"  # 触发条件
    passive_effect = "default"  # 被动效果

    def __init__(self, spell_id=-1, spell_name="被动", spell_shape=SpellShape.small_rect, spell_value=0,
                 trigger_condition="default", passive_effect="default"):
        super().__init__(spell_id, spell_name, SpellType.passive, spell_shape, spell_value)
        self.trigger_condition = trigger_condition
        self.passive_effect = passive_effect

    def execute(self, target=None):
        return {
            "type": "passive",
            "condition": self.trigger_condition,
            "effect": self.passive_effect,
            "value": self.spell_value
        }


# 特殊型法术
class SpecialSpell(SpellEffect):
    special_type = "default"  # 特殊类型

    def __init__(self, spell_id=-1, spell_name="特殊", spell_shape=SpellShape.small_rect, spell_value=0,
                 special_type="default"):
        super().__init__(spell_id, spell_name, SpellType.special, spell_shape, spell_value)
        self.special_type = special_type

    def execute(self, target=None):
        return {
            "type": "special",
            "special_type": self.special_type,
            "value": self.spell_value,
            "target": target
        }
