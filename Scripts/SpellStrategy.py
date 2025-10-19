# ----------- 策略模式实现法术效果 -----------
class SpellEffectStrategy:
    def execute(self, spell, target):
        raise NotImplementedError("请实现具体法术效果策略")

# 数值型法术效果
class NumberSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        return spell.spell_value

# 伤害型法术效果
class DamageSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass

# 抽牌型法术效果
class DrawSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass