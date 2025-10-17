# -*- coding: utf-8 -*-

class Item:
    """
    表示背包中的物品。
    """
    def __init__(self, name, width=1, height=1):
        """
        初始化物品。

        :param name: 物品名称。
        :param width: 物品宽度（占据的格子数）。
        :param height: 物品高度（占据的格子数）。
        """
        self.name = name
        self.width = width
        self.height = height
        self.rotated = False  # 默认不旋转

    def rotate(self):
        """
        旋转物品。
        """
        self.width, self.height = self.height, self.width
        self.rotated = not self.rotated

    def __repr__(self):
        return f"Item({self.name}, {self.width}x{self.height})"


class Backpack:
    """
    表示背包系统。
    """
    def __init__(self, rows, cols):
        """
        初始化背包。

        :param rows: 背包的行数。
        :param cols: 背包的列数。
        """
        self.rows = rows
        self.cols = cols
        self.grid = [[None for _ in range(cols)] for _ in range(rows)]  # 使用None表示空格子

    def can_place_item(self, item, row, col):
        """
        检查是否可以将物品放置在指定位置。

        :param item: 要放置的物品。
        :param row: 目标位置的行。
        :param col: 目标位置的列。
        :return: 如果可以放置则返回True，否则返回False。
        """
        # 检查边界
        if not (0 <= row < self.rows and 0 <= col < self.cols):
            return False
        if not (0 <= row + item.height - 1 < self.rows and 0 <= col + item.width - 1 < self.cols):
            return False

        # 检查目标区域是否为空
        for r in range(row, row + item.height):
            for c in range(col, col + item.width):
                if self.grid[r][c] is not None:
                    return False
        return True

    def place_item(self, item, row, col):
        """
        将物品放置在背包的指定位置。

        :param item: 要放置的物品。
        :param row: 目标位置的行。
        :param col: 目标位置的列。
        :return: 如果成功放置则返回True，否则返回False。
        """
        if self.can_place_item(item, row, col):
            for r in range(row, row + item.height):
                for c in range(col, col + item.width):
                    self.grid[r][c] = item
            return True
        return False

    def remove_item(self, row, col):
        """
        从指定位置移除物品。

        :param row: 物品所在的行。
        :param col: 物品所在的列。
        :return: 如果成功移除则返回被移除的物品，否则返回None。
        """
        if 0 <= row < self.rows and 0 <= col < self.cols and self.grid[row][col] is not None:
            item_to_remove = self.grid[row][col]
            for r in range(self.rows):
                for c in range(self.cols):
                    if self.grid[r][c] == item_to_remove:
                        self.grid[r][c] = None
            return item_to_remove
        return None

    def move_item(self, from_row, from_col, to_row, to_col):
        """
        将物品从一个位置移动到另一个位置。

        :param from_row: 物品的起始行。
        :param from_col: 物品的起始列。
        :param to_row: 目标位置的行。
        :param to_col: 目标位置的列。
        :return: 如果成功移动则返回True，否则返回False。
        """
        item = self.remove_item(from_row, from_col)
        if item:
            if self.place_item(item, to_row, to_col):
                return True
            else:
                # 如果移动失败，则将物品放回原位
                self.place_item(item, from_row, from_col)
                return False
        return False

    def __repr__(self):
        """
        返回背包的字符串表示形式，方便调试。
        """
        backpack_str = ""
        for row in self.grid:
            row_str = []
            for cell in row:
                if cell is None:
                    row_str.append("[ ]")
                else:
                    row_str.append(f"[{cell.name[:1]}]") # 只显示物品名称的第一个字母
            backpack_str += " ".join(row_str) + "\n"
        return backpack_str

if __name__ == '__main__':
    # 创建一个5x5的背包
    backpack = Backpack(5, 5)
    print("初始背包:")
    print(backpack)

    # 创建一些物品
    sword = Item("Sword", 1, 3)
    shield = Item("Shield", 2, 2)
    potion = Item("Potion", 1, 1)

    # 放置物品
    backpack.place_item(sword, 0, 0)
    backpack.place_item(shield, 0, 1)
    backpack.place_item(potion, 3, 0)

    print("\n放置物品后的背包:")
    print(backpack)

    # 旋转盾牌并尝试放置
    shield.rotate()
    print(f"\n旋转后的盾牌: {shield}")
    # 之前的位置已经被剑占据，所以这里会失败
    if not backpack.place_item(shield, 0, 1):
        print("无法在(0, 1)处放置旋转后的盾牌，因为该位置已被占用。")

    # 尝试在其他位置放置旋转后的盾牌
    if backpack.place_item(shield, 2, 2):
        print("\n在(2, 2)处放置旋转后的盾牌:")
        print(backpack)

    # 移动物品
    backpack.move_item(0, 0, 1, 3)
    print("\n移动剑到(1, 3)后:")
    print(backpack)

    # 移除物品
    removed_item = backpack.remove_item(3, 0)
    if removed_item:
        print(f"\n移除了物品: {removed_item}")
        print(backpack)

