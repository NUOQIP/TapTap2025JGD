import os
import sys

# 将项目根目录添加到Python路径中，以便可以导入Assets下的模块
sys.path.insert(0, os.path.abspath(os.path.dirname(__file__)))

from Assets.Scripts.Engine.simulation import Simulation

def main():
    # 定义新的法术脚本路径
    spell_scripts_path = os.path.join("Assets", "Data", "Spells")

    # 1. 初始化模拟器
    sim = Simulation(spell_scripts_path)

    # 2. 如果法术加载成功，则配置法杖并运行
    if sim.spells:
        sim.setup_wands()
        sim.run()
    else:
        print("由于法术加载失败，模拟无法启动。")

if __name__ == "__main__":
    main()
