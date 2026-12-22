
class Solution:
    def projectionArea(self, grid):
        n = len(grid)

        top = 0
        front = 0
        side = 0

        for i in range(n):
            for j in range(n):
                if grid[i][j] > 0:
                    top += 1

        for j in range(n):
            max_height = 0

            for i in range(n):
                max_height = max(max_height, grid[i][j])

            front += max_height

        for i in range(n):
            side += max(grid[i])

        return top + front + side
