import os
import time
from .wand import Wand
from .spell import Spell

class Simulation:
    """
    负责管理和运行整个Noita法术模拟。
    """
    def __init__(self, spell_scripts_path):
        """
        初始化模拟器。

        :param spell_scripts_path: 存放Lua法术脚本的文件夹路径。
        """
        self.spell_scripts_path = spell_scripts_path
        self.spells = self._load_spells()
        self.wands = []

    def _load_spells(self):
        """从指定路径加载所有Lua法术脚本。"""
        spells = {}
        print("--- 正在加载法术 ---")
        try:
            for filename in os.listdir(self.spell_scripts_path):
                if filename.endswith(".lua"):
                    spell_name = os.path.splitext(filename)[0]
                    script_path = os.path.join(self.spell_scripts_path, filename)
                    spells[spell_name] = Spell(script_path)
                    print(f"  - 已加载: {spells[spell_name].name} ({spell_name})")
            print("--- 法术加载完毕 ---\n")
            return spells
        except FileNotFoundError as e:
            print(f"错误: 找不到法术文件夹 '{self.spell_scripts_path}'。 {e}")
            return {}
        except Exception as e:
            print(f"加载法术时发生未知错误: {e}")
            return {}

    def setup_wands(self):
        """配置用于演示的法杖。"""
        print("--- 正在配置法杖 ---")
        
        # --- 法杖1: 增强魔杖 ---
        wand1 = Wand(name="增强魔杖", capacity=4, recharge_time=0.8, cast_delay=0.4)
        wand1.add_spell(self.spells["damage_plus"])
        wand1.add_spell(self.spells["spark_bolt"])
        self.wands.append(wand1)

        # --- 法杖2: 双发魔杖 ---
        wand2 = Wand(name="双发魔杖", capacity=5, recharge_time=1.0, cast_delay=0.1)
        wand2.add_spell(self.spells["double_spell"])
        wand2.add_spell(self.spells["spark_bolt"])
        wand2.add_spell(self.spells["spark_bolt"])
        self.wands.append(wand2)
        
        # --- 法杖3: 三重施法魔杖 ---
        wand3 = Wand(name="三重施法魔杖", capacity=6, recharge_time=1.0, cast_delay=0.2)
        wand3.add_spell(self.spells["triple_cast"])
        wand3.add_spell(self.spells["spark_bolt"])
        wand3.add_spell(self.spells["spark_bolt"])
        wand3.add_spell(self.spells["spark_bolt"])
        self.wands.append(wand3)

        print("--- 法杖配置完毕 ---\n")


    def run(self):
        """运行模拟的主循环。"""
        if not self.wands:
            print("没有配置法杖，无法开始模拟。")
            return

        print("--- 欢迎来到类Noita法术系统模拟器 (重构版) ---")
        print("程序将自动按顺序演示每个法杖的效果。")

        try:
            # 依次演示每个法杖
            for i, wand in enumerate(self.wands):
                print(f"\n{'='*20}\n--- 模拟法杖 {i+1}: {wand.name} ---\n{'='*20}")
                
                # 重置法杖状态以进行干净的演示
                wand._spell_index = 0
                wand._recharge_timer = 0
                wand._cast_delay_timer = 0
                
                # 施法一次来演示效果
                wand.cast()
                
                # 模拟一小段时间，让冷却效果可见
                time.sleep(max(wand.recharge_time, wand.cast_delay) + 0.5)
            
            print("\n--- 所有法杖演示完毕。程序退出。 ---")

        except KeyboardInterrupt:
            print("\n程序已退出。")
        except Exception as e:
            print(f"\n程序因意外错误而终止: {e}")

