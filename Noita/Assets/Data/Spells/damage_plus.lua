-- 伤害增强 (Damage Plus)
-- 这是一个修正法术，它只会将自己的属性添加到施法状态中。

function cast(wand, state)
    print("Lua: 添加伤害增强修正")
    -- 将自己的属性添加到当前施法状态
    wand.add_spell_to_state(this_spell)
    
    -- 作为一个修正法术，它本身不触发发射，
    -- 所以它会告诉法杖继续处理序列中的下一个法术。
    wand.process_next_spells(1)
end
