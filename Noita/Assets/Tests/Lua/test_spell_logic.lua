-- test_spell_logic.lua
-- 这是一个简单的Lua测试用例文件。
-- 所有以 'test_' 开头的函数都将被测试运行器执行。

-- 待测试的函数（或可以从其他文件 `require`）
function add(a, b)
    return a + b
end

-- 测试套件表
TestSpellLogic = {}

-- 测试1: 验证加法是否正确
function TestSpellLogic:test_addition()
    print("  - Running test_addition...")
    local result = add(2, 3)
    assert(result == 5, "Assertion failed: 2 + 3 should be 5, but got " .. tostring(result))
    print("    Success!")
end

-- 测试2: 这是一个会失败的测试，用于演示错误报告
function TestSpellLogic:test_failing_example()
    print("  - Running test_failing_example...")
    local expected = 10
    local actual = add(5, 4)
    assert(actual == expected, "Assertion failed: 5 + 4 should be " .. tostring(expected) .. ", but got " .. tostring(actual))
    print("    Success!")
end

-- 测试3: 验证一个模拟的法术修正逻辑
function TestSpellLogic:test_spell_modifier()
    print("  - Running test_spell_modifier...")
    
    -- 模拟一个施法状态
    local state = {
        damage = 10,
        multicast = 1
    }

    -- 模拟一个伤害增强修正
    local damage_plus_modifier = {
        damage_add = 5
    }

    -- 应用修正
    state.damage = state.damage + damage_plus_modifier.damage_add

    assert(state.damage == 15, "Assertion failed: Damage should be 15 after modifier.")
    print("    Success!")
end

return TestSpellLogic
