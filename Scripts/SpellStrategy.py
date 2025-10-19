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

# 弃牌型法术效果
class DiscardSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass

# 效果型法术效果
class BuffSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass

# 多重型法术效果
class MutiSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass

# 被动型法术效果
class PassiveSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target):
        pass