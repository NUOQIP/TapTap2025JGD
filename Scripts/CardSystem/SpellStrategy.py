from ..BattleSystem.Unit import *
from .Card import Card

class SpellEffectStrategy:
    def execute(self, spell, target, card: Card):
        raise NotImplementedError("请实现具体法术效果策略")

# 数值型法术效果
class NumberSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           # 数值型法术直接修改卡牌当前数值
           value = spell['spell_value']
           custom = spell.data.get('spell_custom', {})
           # 可自定义加成
           value += custom.get('bonus', 0)
           card.card_current_value += value
           print(f'数值法术效果: {value}')
           return value

# 伤害型法术效果
class DamageSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target:Unit, card: Card):
        damage = card.get_card_current_value()
        # 支持自定义字段，如暴击等
        custom = spell.data.get('spell_custom', {})
        crit = custom.get('crit', 1)
        damage *= crit
        target.take_damage(damage)
        print(f'对目标造成 {damage} 点伤害')
        return damage

# 抽牌型法术效果
class DrawSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           draw_num = spell['spell_value']
           custom = spell.data.get('spell_custom', {})
           extra = custom.get('extra_draw', 0)
           total_draw = draw_num + extra
           print(f'抽牌数量: {total_draw}')
           return total_draw

# 弃牌型法术效果
class DiscardSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           discard_num = spell['spell_value']
           custom = spell.data.get('spell_custom', {})
           extra = custom.get('extra_discard', 0)
           total_discard = discard_num + extra
           print(f'弃牌数量: {total_discard}')
           return total_discard

# 效果型法术效果
class BuffSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           # 直接修改卡牌当前数值
           value = card.get_card_current_value()
           card.card_current_value += spell['spell_value']
           print(f"卡牌数值从 {value} 变为 {card.card_current_value}")
           return spell['spell_value']

# 多重型法术效果
class MutiSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           # 多重型法术可包含多个效果
           custom = spell.data.get('spell_custom', {})
           effects = custom.get('effects', [])
           print(f'多重法术效果: {effects}')
           return effects

# 被动型法术效果
class PassiveSpellStrategy(SpellEffectStrategy):
    def execute(self, spell, target, card: Card):
           passive_desc = spell['spell_desc']
           custom = spell.data.get('spell_custom', {})
           effect = custom.get('effect', '默认被动')
           print(f'被动效果: {effect}，描述: {passive_desc}')
           return {'effect': effect, 'desc': passive_desc}