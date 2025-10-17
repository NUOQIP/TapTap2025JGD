import os
from lupa import LuaRuntime

class Spell:
    """
    动态法术类，其行为和属性由外部 Lua 脚本定义。
    """
    def __init__(self, script_path):
        """
        从指定的 Lua 脚本初始化一个法术。

        :param script_path: 法术的 Lua 脚本路径。
        """
        if not os.path.exists(script_path):
            raise FileNotFoundError(f"找不到法术脚本: {script_path}")

        self.script_path = script_path
        self.lua = LuaRuntime(unpack_returned_tuples=True)
        
        with open(script_path, 'r', encoding='utf-8') as f:
            self.lua_code = f.read()
        
        # 使用一个独立的Lua环境来安全地读取属性，避免污染
        prop_lua = LuaRuntime(unpack_returned_tuples=True)
        prop_lua.execute(self.lua_code)

        self.name = prop_lua.eval('name or "未命名Lua法术"')
        self.damage = prop_lua.eval('damage or 0')
        self.speed = prop_lua.eval('speed or 0')
        self.lifetime = prop_lua.eval('lifetime or 0')
        self.spread = prop_lua.eval('spread or 0')
        
        # 将核心属性打包成一个表，方便传递给Lua
        self.properties_table = {
            "name": self.name,
            "damage": self.damage,
            "speed": self.speed,
            "lifetime": self.lifetime,
            "spread": self.spread,
        }

    def cast(self, wand, state):
        """
        执行法术的 Lua 脚本。

        :param wand: 调用此法术的法杖实例。
        :param state: 当前的施法状态。
        """
        print(f"  - (Python) 正在执行法术: {self.name}")
        
        # 为每次施法创建一个新的Lua环境，以保证隔离性
        lua_instance = LuaRuntime(unpack_returned_tuples=True)
        
        # 将Python对象和数据注入Lua环境
        lua_globals = lua_instance.globals()
        lua_globals.wand = wand
        lua_globals.state = state
        lua_globals.this_spell = self.properties_table

        try:
            lua_instance.execute(self.lua_code)
            lua_cast_func = lua_globals.cast
            if lua_cast_func:
                # 调用Lua中的cast函数
                lua_cast_func(wand, state)
            else:
                print(f"警告: 在 '{self.script_path}' 中找不到 'cast' 函数。")
        except Exception as e:
            print(f"执行 Lua 脚本 '{self.script_path}' 出错: {e}")

