-- 火花弹 (Spark Bolt)
-- 这是一个投射物，它会告诉法杖将自己发射出去。

function cast(wand, state)
    print("Lua: 添加火花弹修正")
    -- 将自己的属性添加到当前施法状态
    wand.add_spell_to_state(this_spell) 
    
    print("Lua: 准备发射")
    -- 告诉法杖发射一个投射物
    wand.execute_projectile(state)
end
