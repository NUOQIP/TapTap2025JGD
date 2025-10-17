-- 二重施法 (Double Spell)
-- 这个法术会告诉法杖连续处理接下来的两个法术。

function cast(wand, state)
    print("Lua: 执行二重施法")
    -- 调用 Python 提供的函数，处理接下来的2个法术
    -- 这2个法术会被包含在同一个施法块中
    wand.process_next_spells(2) 
end
